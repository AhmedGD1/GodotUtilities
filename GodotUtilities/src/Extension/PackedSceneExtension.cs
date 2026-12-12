using Godot;

namespace GodotUtilities;

public static class PackedSceneExtension
{
    extension(PackedScene packedScene)
    {
        public T InstantiateOrFree<T>() where T : class
        {
            var node = packedScene.Instantiate();
            if (node is T t)
                return t;
    
            node.QueueFree();
            GD.PushWarning($"Could not instance PackedScene {packedScene} as {typeof(T).Name}");
            return null;
        }
    }
}
