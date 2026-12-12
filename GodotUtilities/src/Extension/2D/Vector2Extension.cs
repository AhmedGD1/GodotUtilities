using Godot;

namespace GodotUtilities;

public static class Vector2Extension
{
    extension(Vector2 value)
    {
        public bool IsWithinDistanceSquared(Vector2 v2, float distance) => value.DistanceSquaredTo(v2) <= (distance * distance);
    
        public float AngleDegrees() => Mathf.RadToDeg(value.Angle());
    
        public Vector2 RotatedDegrees(float deg) => value.Rotated(Mathf.DegToRad(deg));

        public Vector3 ToVector3() => new(value.X, value.Y, 0f);
        public Vector3 ToVector3XZ() => new(value.X, 0f, value.Y);
        public Vector3 ToVector3YZ() => new(0f, value.X, value.Y);
    
        public Vector2I ToVector2I() => new(Mathf.RoundToInt(value.X), Mathf.RoundToInt(value.Y));
    }
}
