using Godot;

namespace GodotUtilities;

public static class GPUParticles3DExtension
{
    extension(GpuParticles3D particles)
    {
        public async Task EmitTimeout(double duration)
        {
            if (particles.OneShot)
            {
                GD.PushWarning("Can't use timed emission with one shot particles");
                return;
            }
    
            EmitFresh(particles);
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
