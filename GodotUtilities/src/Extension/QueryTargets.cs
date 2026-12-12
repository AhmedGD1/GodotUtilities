namespace GodotUtilities;

[Flags]
public enum QueryTargets
{
    Bodies = 1,
    Areas = 2,
    All = Bodies | Areas
}
