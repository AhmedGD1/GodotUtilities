namespace GodotUtilities;

public static class BooleanExtension
{
    extension(bool value)
    {
        public float ToSingle() => value ? 1f : 0f;
    
        public int ToInt() => value ? 1 : 0;
        
        public int ToSign() => value ? 1 : -1;
    }
}
