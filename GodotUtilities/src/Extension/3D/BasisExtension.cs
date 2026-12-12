using Godot;

namespace GodotUtilities;

public static class BasisExtension
{
    extension(Basis basis)
    {
        public Vector3 Back => basis.Z;
        public Vector3 Forward => -basis.Z;
        
        public Vector3 Left => -basis.X;
        public Vector3 Right => basis.X;
        
        public Vector3 Up => basis.Y;
        public Vector3 Down => -basis.Y;
    }
}
