using Godot;

namespace GodotUtilities;

public static class CharacterBody2DExtension
{
    extension(CharacterBody2D body)
    {
        public Vector2 DownDirection => -body.UpDirection;

        public float VerticalSpeed => body.Velocity.Dot(body.UpDirection);
        public float HorizontalSpeed => body.Velocity.Slide(body.UpDirection).Length();

        /// <summary>Returns the fall speed (negative while rising), or 0 on the floor.</summary>
        public float ApplyGravity(double delta, float gravity = 9.8f, float maxFallSpeed = float.PositiveInfinity)
        {
            if (body.IsOnFloor())
                return 0f;

            Vector2 down = body.DownDirection;
            body.Velocity += down * gravity * (float)delta;

            float fallSpeed = -body.VerticalSpeed;
            if (fallSpeed <= maxFallSpeed)
                return fallSpeed;

            body.Velocity -= down * (fallSpeed - maxFallSpeed);
            return maxFallSpeed;
        }
    }
}
