using Godot;

namespace GodotUtilities;

public static class AnimatedSprite2DExtension
{
    extension(AnimatedSprite2D sprite)
    {
        public SignalAwaiter WaitToFinish() => sprite.ToSignal(sprite, AnimatedSprite2D.SignalName.AnimationFinished);
        
        public bool PlayIfExist(StringName animName, float customSpeed = 1, bool fromEnd = false)
        {
            if (!sprite.SpriteFrames.HasAnimation(animName))
                return false;
    
            sprite.Play(animName, customSpeed, fromEnd);
            return true;
        }
    
        /// <summary>
        /// Pass frames resource and play the animation with key name.
        /// </summary>
        /// <param name="animName"></param>
        /// <param name="frames"></param>
        /// <param name="customSpeed"></param>
        /// <param name="fromEnd"></param>
        public void PlayFrames(StringName animName, SpriteFrames frames, float customSpeed = 1, bool fromEnd = false)
        {
            if (sprite.SpriteFrames != frames)
                sprite.SpriteFrames = frames;
    
            sprite.Play(animName, customSpeed, fromEnd);
        }
    }
}
