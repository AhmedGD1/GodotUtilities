using Microsoft.CodeAnalysis;

namespace GodotUtilities.SourceGenerators;

internal enum BaseWireKind
{
    None = 0,
    Override = 1,
    Hide = 2,
}

internal static class BaseWiring
{
    public static BaseWireKind Find(
        INamedTypeSymbol type,
        string methodName,
        string markerAttributeFullName,
        Accessibility generatedAccessibility)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.SpecialType == SpecialType.System_Object || current.ContainingAssembly?.Name == "GodotSharp")
                break;

            foreach (var method in current.GetMembers(methodName).OfType<IMethodSymbol>())
            {
                if (method.MethodKind != MethodKind.Ordinary
                    || method.IsStatic
                    || !method.ReturnsVoid
                    || method.Parameters.Length != 0
                    || method.TypeParameters.Length != 0
                    || !IsVisibleToDerived(method, type))
                {
                    continue;
                }

                var overridable = (method.IsVirtual || method.IsOverride)
                                  && !method.IsSealed
                                  && method.DeclaredAccessibility == generatedAccessibility;

                return overridable ? BaseWireKind.Override : BaseWireKind.Hide;
            }

            if (current.DeclaringSyntaxReferences.Length > 0 && HasMarkedMember(current, markerAttributeFullName))
                return BaseWireKind.Override;
        }

        return BaseWireKind.None;
    }

    private static bool HasMarkedMember(INamedTypeSymbol type, string attributeFullName)
    {
        foreach (var member in type.GetMembers())
        {
            foreach (var attribute in member.GetAttributes())
            {
                if (attribute.AttributeClass?.ToDisplayString() == attributeFullName)
                    return true;
            }
        }

        return false;
    }

    private static bool IsVisibleToDerived(IMethodSymbol method, INamedTypeSymbol derived) => method.DeclaredAccessibility switch
    {
        Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal => true,
        Accessibility.Internal or Accessibility.ProtectedAndInternal
            => SymbolEqualityComparer.Default.Equals(method.ContainingAssembly, derived.ContainingAssembly),
        _ => false,
    };
}
