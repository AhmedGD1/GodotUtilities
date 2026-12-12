using Godot;

namespace GodotUtilities;

public static class GPUParticles2DExtension
{
    extension(GpuParticles2D particles)
    {
        public void SetDirection(Vector2 direction)
        {
            if (particles.ProcessMaterial is not ParticleProcessMaterial material)
            {
                GD.PushWarning("[GPUParticles2D Extensions] particles doesn't have a process material.");
                return;
            }
    
            material.Direction = new Vector3(direction.X, direction.Y, 0f);
        }
    
        public async Task EmitTimeout(double duration)
        {
            if (particles.OneShot)
            {
                GD.PushWarning("Can't use timed emission with one shot particles");
                return;
            }
    
            particles.EmitFresh();
            await particles.GetTree().Wait(duration);
    
            if (GodotObject.IsInstanceValid(particles))
                particles.Emitting = false;
        }
    
        public void EmitFresh()
        {
            particles.Emitting = true;
            particles.Restart();
        }
    }
}
