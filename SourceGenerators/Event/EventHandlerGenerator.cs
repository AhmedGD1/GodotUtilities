using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GodotUtilities.SourceGenerators;

[Generator(LanguageNames.CSharp)]
public sealed class EventHandlerGenerator : IIncrementalGenerator
{
    private const string EventHandlerAttributeFullName = "GodotUtilities.Events.EventHandlerAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var candidates = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                EventHandlerAttributeFullName,
                predicate: static (node, _) => node is MethodDeclarationSyntax,
                transform: static (ctx, ct) => Transform(ctx, ct))
            .Where(static c => c is not null)
            .Select(static (c, _) => c!);

        var models = candidates
            .Collect()
            .Select(static (all, ct) => BuildModels(all, ct));

        // One item per class (not one array for the whole project), so Roslyn caches and re-emits each class on its own.
        var perClass = models.SelectMany<EquatableArray<WireableClassModel>, WireableClassModel>(
            static (classes, _) => classes);

        context.RegisterSourceOutput(perClass, static (spc, model) => Emit(spc, model));
    }

    private static HandlerCandidate? Transform(GeneratorAttributeSyntaxContext ctx, CancellationToken ct)
    {
        if (ctx.TargetSymbol is not IMethodSymbol method) return null;

        var classSymbol = method.ContainingType;
        if (classSymbol is null || classSymbol.TypeKind != TypeKind.Class) return null;

        var attribute = ctx.Attributes.FirstOrDefault();
        if (attribute is null) return null;

        ct.ThrowIfCancellationRequested();

        var chain = EnclosingTypes.Build(classSymbol, out var allPartial);

        var type = new WireableTypeInfo(
            Key: classSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            Name: classSymbol.Name,
            Namespace: classSymbol.ContainingNamespace is { IsGlobalNamespace: false } ns
                ? ns.ToDisplayString()
                : string.Empty,
            EnclosingChain: chain,
            AllEnclosingPartial: allPartial,
            DerivesFromNode: GodotSymbols.InheritsFromGodotNode(classSymbol),
            IsSealed: classSymbol.IsSealed,
            BaseWire: BaseWiring.Find(classSymbol, "WireEvents", EventHandlerAttributeFullName, Accessibility.Public));

        var location = LocationInfo.From(((MethodDeclarationSyntax)ctx.TargetNode).Identifier.GetLocation());

        HandlerCandidate Fail(DiagnosticDescriptor descriptor, params string[] args)
            => new(type, method.Name, location, null, DiagnosticData.Create(descriptor, location, args));

        if (method.IsStatic)
            return Fail(EventHandlerDiagnostics.StaticMethodNotSupported, method.Name);

        var parameters = method.Parameters;
        if (parameters.Length > 1)
            return Fail(EventHandlerDiagnostics.TooManyParameters, method.Name, parameters.Length.ToString());

        ITypeSymbol? explicitType = null;
        if (attribute.ConstructorArguments.Length > 0 &&
            attribute.ConstructorArguments[0].Value is ITypeSymbol typeArg)
        {
            explicitType = typeArg;
        }

        var parameterType = parameters.Length > 0 ? parameters[0].Type : null;
        var eventType = explicitType ?? parameterType;

        if (eventType is null)
            return Fail(EventHandlerDiagnostics.MissingEventType, method.Name);

        if (explicitType is not null && parameterType is not null &&
            !SymbolEqualityComparer.Default.Equals(explicitType, parameterType))
        {
            return Fail(
                EventHandlerDiagnostics.ParameterTypeMismatch,
                method.Name,
                explicitType.ToDisplayString(),
                parameterType.ToDisplayString());
        }

        var handler = new EventHandlerModel(
            method.Name,
            eventType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            eventType.ToDisplayString(),
            parameters.Length > 0);

        return new HandlerCandidate(type, method.Name, location, handler, null);
    }

    private static EquatableArray<WireableClassModel> BuildModels(
        ImmutableArray<HandlerCandidate> all, CancellationToken ct)
    {
        var groups = new Dictionary<string, List<HandlerCandidate>>(StringComparer.Ordinal);

        foreach (var candidate in all)
        {
            ct.ThrowIfCancellationRequested();

            if (!groups.TryGetValue(candidate.Type.Key, out var list))
                groups[candidate.Type.Key] = list = [];
            list.Add(candidate);
        }

        var keys = groups.Keys.ToList();
        keys.Sort(StringComparer.Ordinal);

        var result = new List<WireableClassModel>(keys.Count);

        foreach (var key in keys)
        {
            var list = groups[key];
            list.Sort(static (a, b) => LocationInfo.Compare(a.MethodLocation, b.MethodLocation));

            var type = list[0].Type;
            var firstLocation = list[0].MethodLocation;
            var diagnostics = new List<DiagnosticData>();

            if (!type.AllEnclosingPartial)
            {
                var notPartial = type.EnclosingChain.FirstOrDefault(static e => !e.IsPartial)?.Name ?? type.Name;
                diagnostics.Add(DiagnosticData.Create(
                    EventHandlerDiagnostics.ContainingClassNotPartial, firstLocation, type.Name, notPartial));
            }
            if (!type.DerivesFromNode)
                diagnostics.Add(DiagnosticData.Create(EventHandlerDiagnostics.ContainingClassNotNode, firstLocation, type.Name));

            var handlers = new List<EventHandlerModel>();
            var seenEventTypes = new Dictionary<string, string>(StringComparer.Ordinal);

            foreach (var candidate in list)
            {
                if (candidate.Diagnostic is not null)
                    diagnostics.Add(candidate.Diagnostic);

                if (candidate.Handler is not { } handler)
                    continue;

                if (seenEventTypes.TryGetValue(handler.EventTypeFullName, out var firstMethodName))
                {
                    diagnostics.Add(DiagnosticData.Create(
                        EventHandlerDiagnostics.DuplicateHandlerForType,
                        candidate.MethodLocation,
                        type.Name,
                        handler.EventTypeDisplay,
                        firstMethodName,
                        handler.MethodName));
                    continue;
                }

                seenEventTypes[handler.EventTypeFullName] = handler.MethodName;
                handlers.Add(handler);
            }

            result.Add(new WireableClassModel(
                type,
                new EquatableArray<EventHandlerModel>(handlers),
                new EquatableArray<DiagnosticData>(diagnostics)));
        }

        return new EquatableArray<WireableClassModel>(result);
    }

    private static void Emit(SourceProductionContext spc, WireableClassModel model)
    {
        foreach (var diagnostic in model.Diagnostics)
            spc.ReportDiagnostic(diagnostic.ToDiagnostic());

        var type = model.Type;

        if (model.Handlers.Count == 0) return;
        if (!type.AllEnclosingPartial || !type.DerivesFromNode) return;

        spc.AddSource(
            EnclosingTypes.GetHintName(type.Namespace, type.EnclosingChain, "EventHandlers.g.cs"),
            GenerateSource(model));
    }

    private static string GenerateSource(WireableClassModel model)
    {
        var type = model.Type;
        var sb = new StringBuilder();
        sb.AppendLine("// <auto-generated/>");
        sb.AppendLine("// Generated by GodotUtilities.SourceGenerators.EventHandlerGenerator");
        sb.AppendLine("#nullable enable");
        sb.AppendLine();

        var hasNamespace = !string.IsNullOrEmpty(type.Namespace);
        if (hasNamespace)
        {
            sb.Append("namespace ").Append(type.Namespace).AppendLine();
            sb.AppendLine("{");
        }

        var baseIndent = hasNamespace ? "    " : "";
        var indent = EnclosingTypes.AppendOpen(sb, baseIndent, type.EnclosingChain);

        // typeof(...) of the class being generated: lets EventBus tell this class's wiring apart from a base class's.
        var self = type.EnclosingChain[type.EnclosingChain.Count - 1].DeclarationName;

        // Overridable, so a derived class's WireEvents() can chain to this one (and a call through a base-typed reference still wires everything).
        var signature = type.BaseWire switch
        {
            BaseWireKind.Override => "public override void WireEvents()",
            BaseWireKind.Hide => type.IsSealed ? "public new void WireEvents()" : "public new virtual void WireEvents()",
            _ => type.IsSealed ? "public void WireEvents()" : "public virtual void WireEvents()",
        };

        sb.Append(indent).AppendLine("/// <summary>");
        sb.Append(indent).AppendLine("/// Subscribes every [EventHandler] method on this class to the EventBus.");
        sb.Append(indent).AppendLine("/// Generated at compile time - no reflection involved. Call from _EnterTree()");
        sb.Append(indent).AppendLine("/// (or NotificationEnterTree) so subscriptions are restored if the node is reparented;");
        sb.Append(indent).AppendLine("/// calling it from _Ready() works too but won't re-subscribe after a reparent.");
        sb.Append(indent).AppendLine("/// Subscriptions are removed automatically when the node leaves the tree.");
        if (type.BaseWire != BaseWireKind.None)
            sb.Append(indent).AppendLine("/// The base class's [EventHandler] methods are wired first, so call this once, on the most derived class.");
        sb.Append(indent).AppendLine("/// </summary>");
        sb.Append(indent).Append(signature).AppendLine();
        sb.Append(indent).AppendLine("{");
        sb.Append(indent).Append("    if (!global::GodotUtilities.Events.EventBus.TryBeginWiring(this, typeof(").Append(self).AppendLine(")))");
        sb.Append(indent).AppendLine("        return;");
        sb.AppendLine();

        if (type.BaseWire != BaseWireKind.None)
        {
            sb.Append(indent).AppendLine("    base.WireEvents();");
            sb.AppendLine();
        }

        foreach (var handler in model.Handlers)
        {
            var lambda = handler.TakesParameter
                ? $"({handler.EventTypeFullName} evt) => {handler.MethodName}(evt)"
                : $"({handler.EventTypeFullName} _) => {handler.MethodName}()";

            sb.Append(indent).Append("    global::GodotUtilities.Events.EventBus.AddListener<")
              .Append(handler.EventTypeFullName).Append(">(").Append(lambda).Append(", this);")
              .AppendLine();
        }

        sb.Append(indent).AppendLine("}");

        EnclosingTypes.AppendClose(sb, baseIndent, type.EnclosingChain);

        if (hasNamespace)
            sb.AppendLine("}");

        return sb.ToString();
    }
}
