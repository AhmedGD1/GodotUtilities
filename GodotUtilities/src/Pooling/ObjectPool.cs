using Godot;

namespace GodotUtilities.Pooling;

/// <summary>
/// Recycles instances of <typeparamref name="T"/> instead of creating new ones.
/// Instances implementing <see cref="IPoolable"/> are notified on get and release.
/// </summary>
/// <typeparam name="T">The pooled type.</typeparam>
public class ObjectPool<T> where T : class
{
    private readonly Func<T> _factory;
    private readonly Action<T> _onGet;
    private readonly Action<T> _onRelease;
    private readonly Action<T> _onDiscard;

    private readonly HashSet<T> _active = new(ReferenceEqualityComparer.Instance);
    private readonly Stack<T> _free = new();

    /// <param name="factory">Creates a new instance when the pool needs one.</param>
    /// <param name="extensible">If <c>true</c>, an empty pool creates new instances instead of failing.</param>
    /// <param name="onGet">Invoked after an instance is retrieved.</param>
    /// <param name="onRelease">Invoked when an instance is returned.</param>
    /// <param name="onDiscard">Invoked on live instances permanently dropped by <see cref="Clear"/> or <see cref="Trim"/>.</param>
    public ObjectPool(
        Func<T> factory,
        bool extensible = true,
        Action<T> onGet = null,
        Action<T> onRelease = null,
        Action<T> onDiscard = null) : this(extensible, onGet, onRelease, onDiscard)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    /// <summary>For subclasses that override <see cref="Create"/> instead of supplying a factory.</summary>
    protected ObjectPool(bool extensible, Action<T> onGet, Action<T> onRelease, Action<T> onDiscard)
    {
        Extensible = extensible;
        
        _onGet = onGet;
        _onRelease = onRelease;
        _onDiscard = onDiscard;
    }

    /// <summary>If <c>true</c>, <see cref="TryGet"/> creates a new instance when none is free.</summary>
    public bool Extensible { get; set; }

    /// <summary>Instances retrieved and not yet released. May include externally freed instances until they are next touched.</summary>
    public int ActiveCount => _active.Count;

    /// <summary>Instances available for reuse.</summary>
    public int FreeCount => _free.Count;

    /// <summary>Active plus free.</summary>
    public int TotalCount => ActiveCount + FreeCount;

    protected virtual T Create() => _factory != null
        ? _factory()
        : throw new InvalidOperationException($"{GetType().Name} has no factory; override Create().");

    /// <summary>Makes a retrieved instance live. Runs before <see cref="IPoolable.OnGet"/>.</summary>
    protected virtual void Activate(T item) { }

    /// <summary>Makes a returned instance dormant. Runs after <see cref="IPoolable.OnRelease"/>.</summary>
    protected virtual void Deactivate(T item) { }

    /// <summary>Permanently disposes of a live free instance (<see cref="Clear"/>/<see cref="Trim"/>).</summary>
    protected virtual void Discard(T item) { }

    /// <summary>Adds <paramref name="count"/> new instances to the free pool.</summary>
    public void Prewarm(int count)
    {
        for (int i = 0; i < count; i++)
            _free.Push(Create());
    }

    /// <summary>
    /// Retrieves a free instance, or creates one if <see cref="Extensible"/>. Freed
    /// <see cref="GodotObject"/>s at the top of the free stack are dropped first.
    /// </summary>
    /// <returns><c>false</c> if the pool is exhausted and not extensible.</returns>
    public bool TryGet(out T obj)
    {
        while (_free.TryPeek(out var top) && !IsAlive(top))
            _free.Pop();

        if (!_free.TryPop(out obj))
        {
            if (!Extensible)
                return false;

            obj = Create();
        }

        _active.Add(obj);
        Activate(obj);

        if (obj is IPoolable poolable)
            poolable.OnGet();
        _onGet?.Invoke(obj);

        return true;
    }

    /// <summary>Like <see cref="TryGet"/>, but pushes a warning and returns <c>null</c> on exhaustion.</summary>
    public T Get()
    {
        if (!TryGet(out var obj))
        {
            GD.PushWarning($"Pool for {typeof(T).Name} exhausted!");
            return null;
        }

        return obj;
    }

    /// <summary>
    /// Returns <paramref name="obj"/> to the pool.
    /// </summary>
    /// <returns>
    /// <c>false</c> if it wasn't active in this pool (already released, from another pool)
    /// or has been freed externally. In the freed case it is also dropped from tracking.
    /// </returns>
    public bool TryRelease(T obj)
    {
        if (!_active.Remove(obj))
            return false;

        if (!IsAlive(obj))
            return false;

        if (obj is IPoolable poolable)
            poolable.OnRelease();
        _onRelease?.Invoke(obj);

        Deactivate(obj);
        _free.Push(obj);
        return true;
    }

    /// <summary>Like <see cref="TryRelease"/>, but pushes a warning on failure.</summary>
    public void Release(T obj)
    {
        if (!TryRelease(obj))
            GD.PushWarning($"{typeof(T).Name} is not active in this pool (already released, freed, or from another pool).");
    }

    /// <summary>
    /// Releases every instance that was active when called. Safe against callbacks that
    /// touch the pool; instances taken during the call are not released.
    /// </summary>
    public void ReleaseAll()
    {
        var snapshot = new T[_active.Count];
        _active.CopyTo(snapshot);

        foreach (var obj in snapshot)
            TryRelease(obj);
    }

    /// <summary>
    /// Discards free instances down to <paramref name="targetSize"/>, most recently freed
    /// first. Active instances are unaffected.
    /// </summary>
    /// <param name="targetSize"></param>
    /// <param name="onTrim">Optional per-call callback, invoked before <c>onDiscard</c>.</param>
    public void Trim(int targetSize, Action<T> onTrim = null)
    {
        while (_free.Count > targetSize)
        {
            var obj = _free.Pop();

            if (!IsAlive(obj))
                continue;

            onTrim?.Invoke(obj);
            DiscardCore(obj);
        }
    }

    /// <summary>Releases all active instances, then discards the whole free pool.</summary>
    public void Clear()
    {
        ReleaseAll();

        while (_free.TryPop(out var obj))
        {
            if (IsAlive(obj))
                DiscardCore(obj);
        }
    }

    private void DiscardCore(T obj)
    {
        _onDiscard?.Invoke(obj);
        Discard(obj);
    }

    private static bool IsAlive(T obj) => 
        obj is not GodotObject godotObject || (GodotObject.IsInstanceValid(godotObject) && !godotObject.IsQueuedForDeletion());
}
