namespace GodotUtilities.Events;

[AttributeUsage(AttributeTargets.Method)]
public class EventHandlerAttribute : Attribute
{
    public Type EventType { get; }

    public EventHandlerAttribute() { }

    public EventHandlerAttribute(Type eventType) => EventType = eventType;
}
