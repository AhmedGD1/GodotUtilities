[← back to README](../README.md)

# ObjectPool&lt;T&gt; / NodePool&lt;T&gt;

`GodotUtilities.Pooling`

Two generic object pools for reusing instances instead of repeatedly allocating/instantiating and freeing them — useful for bullets, particles, enemies, or any object you create and destroy frequently.

- **`ObjectPool<T>`** pools *any reference type* via a factory function. Good for plain C# objects or Godot objects that don't need to live in the scene tree.
- **`NodePool<T>`** specifically pools `Node`-derived instances created from a `PackedScene`, parented under a shared root. It is an `ObjectPool<T>` that additionally manages scene-tree concerns for you: toggling `ProcessMode` and `Visible` when a node is checked out/returned, keeping nodes parented under the root, and deferred-freeing nodes when the pool is cleared or trimmed.

```csharp
// ObjectPool: pools plain objects via a factory
var bulletDataPool = new ObjectPool<BulletData>(factory: () => new BulletData());
bulletDataPool.Prewarm(50);
var data = bulletDataPool.Get();
// ... use it ...
bulletDataPool.Release(data);

// NodePool: pools scene instances parented under `bulletContainer`
var bulletPool = new NodePool<Bullet>(bulletScene, bulletContainer);
bulletPool.Prewarm(20);

Bullet bullet = bulletPool.Get(); // enabled + visible, ready to use
// ... later ...
bulletPool.Release(bullet); // disabled + hidden, returned to the pool
```

## Constructors

```csharp
new ObjectPool<T>(Func<T> factory, bool extensible = true,
                  Action<T> onGet = null, Action<T> onRelease = null,
                  Action<T> onDiscard = null)                      // T : class

new NodePool<T>(PackedScene packedScene, Node root, bool extensible = true,
                Action<T> onGet = null, Action<T> onRelease = null,
                Action<T> onDiscard = null)                        // T : Node
```

The optional callbacks are an alternative to implementing `IPoolable` when you don't own the type:

| Callback | Invoked |
| --- | --- |
| `onGet` | After an instance is retrieved. |
| `onRelease` | When an instance is returned. |
| `onDiscard` | On live instances permanently dropped by `Clear()` or `Trim()`. |

## Members

Both pools share the same shape:

- `Get()` / `TryGet(out value)` — retrieve an instance; `TryGet` returns `false` on exhaustion instead of pushing a warning. `Get()` pushes a warning and returns `null` when the pool is exhausted and not extensible.
- `Release(obj)` / `TryRelease(obj)` — return an instance; `TryRelease` returns `false` if it wasn't tracked as active (already released, or from another pool) or if it was freed elsewhere, while `Release` pushes a warning in those cases.
- `Prewarm(count)` — eagerly create instances up front to avoid allocation spikes mid-game.
- `ReleaseAll()` — return every active instance to the pool at once (e.g. on wave clear). Instances taken during the call (from a callback, say) aren't released.
- `Trim(targetSize, onTrim?)` — shrink the free (unused) pool down to `targetSize`, discarding the most recently freed first. Active instances are untouched. `onTrim` runs before `onDiscard`.
- `Clear()` — releases every active instance, then discards the whole free pool.
- `Extensible` — if `true` (default), the pool creates a new instance when exhausted instead of failing. Settable at any time.
- `ActiveCount` / `FreeCount` / `TotalCount` — introspection. `ActiveCount` can still include an instance that was freed elsewhere until the pool next touches it.

Free instances are reused most-recently-released first (a stack).

`NodePool<T>` also has a settable `Root` — the node instances are parented under. If you replace it (after a scene change, for example), call `Clear()` first: nodes created earlier stay under the old root until released.

## IPoolable

If your pooled type implements `IPoolable` (`OnGet()` / `OnRelease()`), both pools call it automatically on checkout/return — put your "reset state" logic there instead of scattering it at call sites.

Order of events:

- **Get:** `Activate` → `IPoolable.OnGet()` → `onGet`.
- **Release:** `IPoolable.OnRelease()` → `onRelease` → `Deactivate`.
- **Trim / Clear:** `onTrim` (Trim only) → `onDiscard` → `Discard`.

## Details worth knowing

- **Invalid instances are skipped.** For `GodotObject`s (so always for `NodePool<T>`), freed or queued-for-deletion instances found at the top of the free stack are dropped instead of being handed out, and `ReleaseAll()`/`Clear()`/`Trim()` skip instances that were freed elsewhere (e.g. via `QueueFree` outside the pool).
- **What "inactive" means for nodes.** Releasing sets `ProcessMode` to `Disabled` and hides the node (`CanvasItem` or `Node3D`); getting it restores the `ProcessMode` the scene root had when the pool first instantiated it (so a custom value such as `Always` survives) and shows it again. A released node that was reparented elsewhere is moved back under `Root`. Pooled nodes stay in the tree, so anything not covered by those two switches — collision shapes, audio players, particles — should be reset in `OnRelease()`/`OnGet()`.
- **`Trim` and `Clear` on `NodePool<T>`** deferred-free each discarded node with `QueueFree()`. They don't call `IPoolable.OnRelease()` for free nodes (already released); `Clear()` does release the active ones first.
- **Pool root.** `NodePool<T>` throws `InvalidOperationException` if it needs to create an instance after `Root` has been freed.
- **Active tracking uses reference equality.** Both pools track active instances by reference, so two live objects that compare equal (value-equal `record`s, say) are still tracked separately. Pooling value types isn't supported (`T : class`).
- **Main thread only.** The pools aren't thread-safe.

## Custom pools

`ObjectPool<T>` exposes the hooks `NodePool<T>` is built on, so you can write your own specialized pool by subclassing it and using the protected constructor `ObjectPool(extensible, onGet, onRelease, onDiscard)`:

| Override | Purpose |
| --- | --- |
| `Create()` | Produce a new instance (the default calls the factory and throws if there is none). |
| `Activate(item)` | Make a retrieved instance live. Runs before `IPoolable.OnGet()`. |
| `Deactivate(item)` | Make a returned instance dormant. Runs after `IPoolable.OnRelease()` and `onRelease`. |
| `Discard(item)` | Permanently dispose of a live free instance, from `Clear()`/`Trim()`. |

[← back to README](../README.md)
