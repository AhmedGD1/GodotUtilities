using Godot;

namespace GodotUtilities;

public static class SceneTreeExtension
{
    extension(SceneTree tree)
    {
        public T GetFirstNodeInGroup<T>(StringName group) where T : Node => tree.GetFirstNodeInGroup(group) as T;

        public T GetFirstNodeInGroup<T>() where T : Node => (T)tree.GetFirstNodeInGroup(typeof(T).Name);

        public IEnumerable<T> GetNodesInGroup<T>(StringName group) where T : Node => tree.GetNodesInGroup(group).OfType<T>();

        public IEnumerable<T> GetNodesInGroup<T>() where T : Node => tree.GetNodesInGroup(typeof(T).Name).OfType<T>();

        public async Task Wait(double duration, bool ignoreTimeScale = false, bool processAlways = true)
        {
            var timer = tree.CreateTimer(duration, processAlways, ignoreTimeScale: ignoreTimeScale);
            await tree.ToSignal(timer, SceneTreeTimer.SignalName.Timeout);
        }

        public async Task NextIdle() => await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
    }
}
