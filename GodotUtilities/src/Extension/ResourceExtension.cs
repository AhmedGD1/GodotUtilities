using Godot;

namespace GodotUtilities;

public static class ResourceExtension
{
    extension(Resource resource)
    {
        public T Duplicate<T>(bool deep = false) where T : Resource => (T)resource.Duplicate(deep);
        
        public T DuplicateDeep<T>(Resource.DeepDuplicateMode deepSubresourcesMode = Resource.DeepDuplicateMode.Internal) where T : Resource
        {
            return (T)resource.DuplicateDeep(deepSubresourcesMode);
        }   
    }
}
