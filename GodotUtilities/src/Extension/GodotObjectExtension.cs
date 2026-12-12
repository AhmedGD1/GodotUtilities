using Godot;

namespace GodotUtilities;

public static class GodotObjectExtension
{
    extension(GodotObject obj)
    {
        public bool IsNullOrInvalid() => obj is null || !GodotObject.IsInstanceValid(obj);
    }
}
