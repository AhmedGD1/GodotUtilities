using Godot;

namespace GodotUtilities.Events;

public static class EventBus
{
    private static readonly Dictionary<Type, object> _buckets = [];
    // Which classes of each node have been wired. Keyed per class so a base class and its derived class can both wire.
    private static readonly Dictionary<Node, HashSet<Type>> _wired = [];

    private static TypedBucket<T> GetOrCreate<T>()
    {
        if (!_buckets.TryGetValue(typeof(T), out var raw))
            _buckets[typeof(T)] = raw = new TypedBucket<T>();
            
        return (TypedBucket<T>)raw;
    }

    #region Register
    
    /// <summary>
    /// Subscribes <paramref name="listener"/> to events of type <typeparamref name="T"/>.
    /// Pass <paramref name="owner"/> to auto-remove when the node leaves the scene tree.
    /// </summary>
    public static void AddListener<T>(Action<T> listener, Node owner = null)
    {
        GetOrCreate<T>().Add(listener);
        owner?.TreeExiting += () => RemoveListener(listener);
    }

    /// <summary>Unsubscribes a previously registered listener.</summary>
    public static bool RemoveListener<T>(Action<T> listener)
    {
        return _buckets.TryGetValue(typeof(T), out var raw) && ((TypedBucket<T>)raw).Remove(listener);
    }
    
    #endregion

    #region Trigger
    
    /// <summary>Fires all listeners registered for <typeparamref name="T"/>.</summary>
    public static void Trigger<T>(T evt)
    {
        if (evt is null)
        {
            GD.PushError($"[EventBus] Null event passed to Trigger<{typeof(T).Name}>.");
            return;
        }
        
        if (_buckets.TryGetValue(typeof(T), out var raw))
            ((TypedBucket<T>)raw).Fire(evt);
    }

    /// <summary>Fires using a default instance. <typeparamref name="T"/> needs a parameterless constructor.</summary>
    public static void Trigger<T>() where T : new() => Trigger(new T());

    #endregion

    #region Queries
    
    /// <summary>Clears all listeners across every event type.</summary>
    public static void Clear()
    {
        foreach (var b in _buckets.Values)
            ((IClearable)b).Clear();

        _buckets.Clear();
        _wired.Clear();
    }

    /// <summary>Clears all listeners for <typeparamref name="T"/> only.</summary>
    public static void Clear<T>()
    {
        if (_buckets.TryGetValue(typeof(T), out var raw))
            ((TypedBucket<T>)raw).Clear();
    }

    #endregion

    #region For Source Generator

    /// <summary>Guards <c>WireEvents()</c> against running twice on the same node (for the node's own class).</summary>
    public static bool TryBeginWiring(Node node) => TryBeginWiring(node, node.GetType());

    /// <summary>
    /// Guards the generated <c>WireEvents()</c> of <paramref name="declaringType"/> against running twice on
    /// <paramref name="node"/>. Each class in an inheritance chain is tracked separately, so a derived
    /// class's <c>WireEvents()</c> can call its base class's. The guard resets when the node exits the tree.
    /// </summary>
    public static bool TryBeginWiring(Node node, Type declaringType)
    {
        if (!_wired.TryGetValue(node, out var types))
        {
            _wired[node] = types = [];

            // Removes itself when it fires, so re-entering the tree doesn't stack up handlers.
            Action onExit = null;
            onExit = () =>
            {
                node.TreeExiting -= onExit;
                _wired.Remove(node);
            };
            node.TreeExiting += onExit;
        }

        if (!types.Add(declaringType))
        {
            GD.PushError($"[EventBus] WireEvents called twice on '{node.Name}' ({declaringType.Name}). Ignoring duplicate.");
            return false;
        }

        return true;
    }

    #endregion
}
