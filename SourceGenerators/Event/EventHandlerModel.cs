namespace GodotUtilities.SourceGenerators;

internal readonly record struct EventHandlerModel(
    string MethodName,
    string EventTypeFullName,
    string EventTypeDisplay,
    bool TakesParameter);

internal sealed record WireableTypeInfo(
    string Key,
    string Name,
    string Namespace,
    EquatableArray<EnclosingTypeInfo> EnclosingChain,
    bool AllEnclosingPartial,
    bool DerivesFromNode,
    bool IsSealed,
    BaseWireKind BaseWire);

internal sealed record HandlerCandidate(
    WireableTypeInfo Type,
    string MethodName,
    LocationInfo? MethodLocation,
    EventHandlerModel? Handler,
    DiagnosticData? Diagnostic);

internal sealed record WireableClassModel(
    WireableTypeInfo Type,
    EquatableArray<EventHandlerModel> Handlers,
    EquatableArray<DiagnosticData> Diagnostics);
