using Godot;

namespace GodotUtilities;

public static class Camera3DExtension
{
    extension(Camera3D camera)
    {
        private Vector2 ViewportMousePosition => camera.GetViewport().GetMousePosition();
        
        public Vector3 GetMouseRayOrigin() => camera.ProjectRayOrigin(camera.ViewportMousePosition);
    
        public Vector3 GetMouseRayDirection() => camera.ProjectRayNormal(camera.ViewportMousePosition);
    }
}
