[← back to README](../README.md)

# Migrating to 4.0

Version 4.0 moves the library to Godot 4.8 and .NET 10, converts the extension methods to C# 14 extension members, and cleans up a handful of names. Most call sites keep compiling unchanged, because extension methods are still called the same way. The items below are the ones that need your attention.

## Platform

| | 3.x | 4.0 |
| --- | --- | --- |
| Target framework | `net8.0` | `net10.0` |
| `GodotSharp` | 4.7.2 | 4.8.0 |

Your game project has to target `net10.0` and reference a matching `GodotSharp`. If you use the source dependency, you also need the .NET 10 SDK.

## Renamed or removed

| 3.x | 4.0 |
| --- | --- |
| `Countdown.Tick(dt)` (returned `true` on expiry) | `Countdown.Update(delta)` — returns nothing. Check `IsFinished` instead. |
| `InputBuffer.Tick(dt)` | `InputBuffer.Update(delta)` |
| `InputBuffer.ConsumeAll()` | `InputBuffer.Clear()` |
| `MathUtil.RandomPointInSphere(r)` | `MathUtil.GetRandomPointInSphere(r)` |
| `body.GetHorizontalSpeed()` / `GetVerticalSpeed()` (`CharacterBody2D`/`3D`) | Properties `body.HorizontalSpeed` / `body.VerticalSpeed` |
| `basis.Forward()`, `Back()`, `Left()`, `Right()`, `Up()`, `Down()` | Properties `basis.Forward`, `Back`, `Left`, `Right`, `Up`, `Down` |
| `node.GetDescendants(recursive, owned)` returning `Node[]` | `node.GetDescendants()` returning `List<Node>` |
| `packedScene.Instantiate<T>(parent, globalPos)` | Removed. Use `InstantiateOrFree<T>()` (or `Instantiate`), then add the node and set its position yourself. |
| `new WeightedLootTable<T>(rng)` | `new WeightedLootTable<T>()` followed by `SetRandom(rng)` |
| `NodePool<T>.CreateNew()` | Removed. Use `Get()`/`TryGet()`, or `Prewarm(count)`. |
| `GUEVT008` (`[EventHandler]` in a nested class) | Removed. Nested classes are supported when every enclosing type is `partial`. |

## Physics queries

`World2D`/`World3D` raycasts and shape queries changed shape:

- `collideWithBodies` / `collideWithAreas` became one `QueryTargets targets` parameter (`Bodies`, `Areas`, `All`).
- `RaycastHit2D` / `RaycastHit3D` are now `readonly record struct`s with `Position`, `Normal` and `Collider`. `ColliderId`, `ColliderRid` and `Shape` are gone; use the new overloads that fill a `PhysicsIntersectRayResult2D`/`3D` you own if you need more than those three.
- `Collider`, the `out collider` of `CheckShape`, and the elements returned by `OverlapShape` are now `GodotObject` instead of `CollisionObject2D`/`3D`. Cast as needed.
- `OverlapShape`'s default `maxResults` went from `8` to `32`.

See [Physics queries](extensions.md#physics-queries).

## Behavior changes (these compile, but act differently)

- **`CharacterBody2D.ApplyGravity` default `gravity` is now `9.8f`, was `980f`.** 3D already used `9.8f`. If you relied on the 2D default, pass your gravity explicitly.
- **`GetDescendants()` no longer filters by owner.** The old default (`owned: true`) skipped nodes added from code; the new one returns every descendant.
- **`Control.CenterPivotOffset()`** now sets `PivotOffsetRatio` to `(0.5, 0.5)` and zeroes `PivotOffset`, instead of copying half the current `Size`, so the pivot follows later resizes.
- **Pools** track active instances by reference equality (`T : class` is now required for `ObjectPool<T>`), and `NodePool<T>` restores the scene root's original `ProcessMode` on checkout instead of always `Inherit`. See [Pooling](pooling.md).
- **`WireEvents()` and `WireNodes()` are now virtual** (except on `sealed` classes). `WireEvents()` stays `public`; `WireNodes()` stays `protected` (and is `private` on sealed classes). A derived class with its own `[EventHandler]`/`[Node]` members chains to its base class's method automatically — call it once, on the most derived class.

[← back to README](../README.md)
