using Godot;

namespace GodotUtilities;

public static class Node2DExtension
{
    extension(Node2D node)
    {
        public Vector2 GetMouseDirection() => node.GlobalPosition.DirectionTo(node.GetGlobalMousePosition());
    }
}
