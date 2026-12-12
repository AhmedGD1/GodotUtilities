using Godot;

namespace GodotUtilities;

public static class Vector3Extension
{
    extension(Vector3 value)
    {
        public Vector2 ToVector2() => new(value.X, value.Y);
    
        public Vector3 RotatedDegrees(Vector3 axis, float degrees) => value.Rotated(axis, Mathf.DegToRad(degrees));
    
        public bool IsWithinDistanceSquared(Vector3 to, float distance) => value.DistanceSquaredTo(to) <= distance * distance;
    }
}
