using Godot;

namespace GodotUtilities.Pooling;

/// <summary>
/// An <see cref="ObjectPool{T}"/> of scene instances kept under <see cref="Root"/>.
/// Free nodes are hidden and disabled; active nodes are visible and processing.
/// </summary>
/// <typeparam name="T">The pooled node type.</typeparam>
/// <param name="packedScene">The scene to instantiate for new pool members.</param>
/// <param name="root">The node new instances are parented under.</param>
/// <param name="extensible"></param>
/// <param name="onGet"></param>
/// <param name="onRelease"></param>
/// <param name="onDiscard"></param>
public class NodePool<T>(
    PackedScene packedScene,
    Node root,
    bool extensible = true,
    Action<T> onGet = null,
    Action<T> onRelease = null,
    Action<T> onDiscard = null) : ObjectPool<T>(extensible, onGet, onRelease, onDiscard) where T : Node
{
    /// <summary>
    /// The node instances live under. If it is replaced (e.g. after a scene change), call
    /// <c>Clear()</c> first; nodes created earlier stay under the old root until released.
    /// </summary>
    public Node Root { get; set; } = root;

    private Node.ProcessModeEnum? _activeProcessMode;

    protected override T Create()
    {
        if (!GodotObject.IsInstanceValid(Root))
            throw new InvalidOperationException("Pool root has been freed and can't parent new instances.");

        var instance = packedScene.Instantiate<T>();
        _activeProcessMode ??= instance.ProcessMode;

        SetActive(instance, false);
        Root.AddChild(instance);
        return instance;
    }

    protected override void Activate(T node) => SetActive(node, true);

    protected override void Deactivate(T node)
    {
        SetActive(node, false);

        if (!GodotObject.IsInstanceValid(Root))
            return;

        var parent = node.GetParent();

        if (parent == Root)
            return;

        if (parent == null) Root.AddChild(node);
        else node.Reparent(Root, keepGlobalTransform: false);
    }

    protected override void Discard(T node) => node.QueueFree();

    private void SetActive(T node, bool value)
    {
        node.ProcessMode = value
            ? (_activeProcessMode ?? Node.ProcessModeEnum.Inherit)
            : Node.ProcessModeEnum.Disabled;

        switch (node)
        {
            case CanvasItem ci: ci.Visible = value; break;
            case Node3D n3d: n3d.Visible = value; break;
        }
    }
}
