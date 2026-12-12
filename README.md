# GodotUtilities

A collection of general-purpose C# utilities for Godot 4: extension methods, a type-safe event bus, object pooling, a small state machine, a fluent tween builder, timers, weighted loot tables, and compile-time scene/event wiring, signal shortcuts and singletons powered by Roslyn source generators.

## Requirements

- Godot 4.8 (.NET build). Version 4.0.0 targets `net10.0` and is built against `GodotSharp` 4.8.0, so your game project needs to target `net10.0` as well.
- The .NET 10 SDK.

> **Using .NET 8.0?** Use a version below `4.0.0`, as version 4.0.0 and later target .NET 10.
>
> **Coming from 3.x?** Version 4.0 introduces breaking changes, including renamed and removed members and changed defaults. See [Migrating to 4.0](Docs/migrating-to-4.md).

## Setup

### NuGet

Install the package directly into your Godot C# project:

```bash
dotnet add package Saku.GodotUtilities
```

Or add the package reference manually to your project's `.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="Saku.GodotUtilities" Version="4.0.0" />
</ItemGroup>
```

The package includes the Roslyn source generators, so you don't need to reference the `SourceGenerators` project separately.

Build your project as usual. The library and its source generators will be available automatically.

**Updating:** Run `dotnet add package Saku.GodotUtilities` to install the latest version, or update the package version in your `.csproj`.

[View the package on NuGet.org](https://www.nuget.org/packages/Saku.GodotUtilities).

## Quick example

```csharp
using Godot;
using GodotUtilities;
using GodotUtilities.Events;

public readonly record struct PlayerDiedEvent(int Score);

public partial class Hud : Control
{
    [Node] private Label scoreLabel;

    public override void _Notification(int what)
    {
        if (what == NotificationSceneInstantiated)
            WireNodes();

        if (what == NotificationEnterTree)
            WireEvents();
    }

    [EventHandler]
    private void OnPlayerDied(PlayerDiedEvent evt)
    {
        scoreLabel.Text = $"Score: {evt.Score}";
    }
}

// Anywhere else:
EventBus.Trigger(new PlayerDiedEvent(Score: 1200));
```

## Features

Each feature has its own page under [`Docs/`](Docs/).

| Feature | Namespace | What it does |
| --- | --- | --- |
| [Extension methods](Docs/extensions.md) | `GodotUtilities` | Helpers on `Node`, `SceneTree`, `PackedScene`, `ResourcePreloader`, `Control`, `AnimationPlayer`, `AnimatedSprite2D`, `Tween`/`PropertyTweener` (easing shorthand, property tweens), `CharacterBody2D`/`3D`, `GpuParticles2D`/`3D`, `Camera3D`, `World2D`/`3D` raycasts & shape queries, vectors, `Basis`, `Color`, `bool`, `Resource`, `List`/`IList` (`AddUnique`, `PickRandom`, `Shuffle`) and more. |
| [`EventBus`](Docs/event-bus.md) | `GodotUtilities.Events` | Static, type-safe pub/sub, plus `[EventHandler]`/`WireEvents()` declarative wiring generated at compile time (works with nested classes and inheritance). |
| [`[Node]` / `WireNodes()`](Docs/node-wiring.md) | `GodotUtilities` | Declarative scene-tree wiring: annotate fields/properties and let the generated `WireNodes()` resolve them — no `GetNode<T>()` boilerplate. |
| [`[Signal]` shortcuts](Docs/signal-shortcuts.md) | generated on your class | `ConnectToX` / `DisconnectFromX` / `IsConnectedToX` / `ToSignalX` for every `[Signal]` delegate: `Action` handlers, connect flags, and `await`-able signals. No `using` needed. |
| [`[Singleton]`](Docs/singleton.md) | `GodotUtilities` | Generates `Instance` / `HasInstance` / `TryGetInstance` for a node: placed in a scene (`Scene`), registered as an autoload (`Autoload`), or created on first access (`Lazy`). |
| [`ObjectPool<T>` / `NodePool<T>`](Docs/pooling.md) | `GodotUtilities.Pooling` | Generic object pooling, and scene-tree-aware node pooling from a `PackedScene`. |
| [`SimpleStateMachine<T>`](Docs/simple-state-machine.md) | `GodotUtilities.Logic` | Enum-keyed state machine with enter/update/exit callbacks, minimum durations and cooldowns, and condition-based (including global and timeout) transitions. |
| [`TweenBuilder`](Docs/tween-builder.md) | `GodotUtilities` | Fluent, thin arrangement layer over Godot's native `Tween` for long sequences with parallel groups, per-step easing and callbacks. |
| [`WeightedLootTable<T>`](Docs/weighted-loot-table.md) | `GodotUtilities.Logic` | Weighted random picks: single, conditional, and multi-pick with or without duplicates. |
| [`Countdown`](Docs/countdown.md) | `GodotUtilities` | Lightweight, manually-updated countdown struct for cooldowns. |
| [`InputBuffer`](Docs/input-buffer.md) | `GodotUtilities` | Jump-buffer-style input windows. |
| [`MathUtil`](Docs/math-util.md) | `GodotUtilities` | Framerate-independent exponential lerp, clamping, and seedable RNG helpers (random directions, points in a circle/sphere, coin flips, chances, picks). |
| [`FileSystem`](Docs/file-system.md) | `GodotUtilities` | Bulk-load resources from a `res://` directory and build snake_case id → path maps. |

## Repository layout

```text
GodotUtilities/
├── GodotUtilities/        # the library (assembly: Saku.GodotUtilities, net10.0)
│   └── src/
│       ├── Events/        # EventBus, [EventHandler]
│       ├── Extension/     # extension methods (+ 2D/ and 3D/)
│       ├── Logic/         # SimpleStateMachine, WeightedLootTable
│       ├── NodeWiring/    # [Node]
│       ├── Pooling/       # ObjectPool, NodePool, IPoolable
│       ├── Singleton/     # [Singleton], SingletonMode
│       └── Util/          # Countdown, InputBuffer, MathUtil, FileSystem, TweenBuilder
├── SourceGenerators/      # Roslyn generators (netstandard2.0)
│   ├── Common/            # shared helpers (partial-type chains, base-class wiring, symbols)
│   ├── Event/             # [EventHandler] → WireEvents()
│   ├── NodeWiring/        # [Node] → WireNodes()
│   ├── Signal/            # [Signal] → ConnectTo/DisconnectFrom/IsConnectedTo/ToSignal
│   └── Singleton/         # [Singleton] → Instance/HasInstance/TryGetInstance
├── Docs/                  # per-feature documentation
└── .github/workflows/     # CI build and NuGet publish
```

## License

MIT — see [LICENSE](LICENSE).
