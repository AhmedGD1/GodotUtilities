using Godot;

namespace GodotUtilities;

public static class AnimationPlayerExtension
{
    private static readonly StringName ANIM_RESET = "RESET";

    extension(AnimationPlayer player)
    {    
        public void ResetAndPlay(StringName animation, double customBlend = -1, float customSpeed = 1f, bool fromEnd = false)
        {
            player.PlayReset();
            player.Play(animation, customBlend, customSpeed, fromEnd);
        }
    
        public bool PlayIfExist(StringName animation, double customBlend = -1, float customSpeed = 1f, bool fromEnd = false)
        {
            if (!player.HasAnimation(animation))
                return false;
                
            player.Play(animation, customBlend, customSpeed, fromEnd);
            return true;
        }
    
        public void PlayReset(double customBlend = -1, float customSpeed = 1f, bool fromEnd = false)
        {
            if (!player.HasAnimation(ANIM_RESET))
            {
                GD.PushWarning($"AnimationPlayer '{player.Name}': doesn't have a 'RESET' animation.");
                return;
            }
            
            player.Play(ANIM_RESET, customBlend, customSpeed, fromEnd);
            player.Seek(0, true);
        }
    
        public SignalAwaiter WaitToFinish() => player.ToSignal(player, AnimationMixer.SignalName.AnimationFinished);
    }
}
