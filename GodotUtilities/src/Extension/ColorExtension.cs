using Godot;

namespace GodotUtilities;

public static class ColorExtension
{
    extension(Color color)
    {
        public Vector4 ToVector4() => new(color.R, color.G, color.B, color.A);
    }
}
