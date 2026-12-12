using Godot;

namespace GodotUtilities;

public static class ControlExtension
{
    extension(Control control)
    {
        public Vector2 GlobalCenter => control.GetGlobalTransform() * (control.Size / 2f);
    
        public void CenterPivotOffset()
        {
            control.PivotOffset = Vector2.Zero;
            control.PivotOffsetRatio = new(0.5f, 0.5f);
        }
    
        public Vector2 GetMouseDirection(bool fromCenter = true)
        {
            var origin = fromCenter ? control.GlobalCenter : control.GlobalPosition;
            return origin.DirectionTo(control.GetGlobalMousePosition());
        }
    }
}
