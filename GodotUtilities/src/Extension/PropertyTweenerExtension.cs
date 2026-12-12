using Godot;

namespace GodotUtilities;

public static class PropertyTweenerExtension
{
    extension(PropertyTweener tweener)
    {
        public PropertyTweener Linear() => tweener.SetTrans(Tween.TransitionType.Linear);
        public PropertyTweener Sine() => tweener.SetTrans(Tween.TransitionType.Sine);
        public PropertyTweener Back() => tweener.SetTrans(Tween.TransitionType.Back);
        public PropertyTweener Bounce() => tweener.SetTrans(Tween.TransitionType.Bounce);
        public PropertyTweener Circ() => tweener.SetTrans(Tween.TransitionType.Circ);
        public PropertyTweener Spring() => tweener.SetTrans(Tween.TransitionType.Spring);
        public PropertyTweener Quad() => tweener.SetTrans(Tween.TransitionType.Quad);
        public PropertyTweener Quart() => tweener.SetTrans(Tween.TransitionType.Quart);
        public PropertyTweener Expo() => tweener.SetTrans(Tween.TransitionType.Expo);
        public PropertyTweener Quint() => tweener.SetTrans(Tween.TransitionType.Quint);
        public PropertyTweener Elastic() => tweener.SetTrans(Tween.TransitionType.Elastic);
        public PropertyTweener Cubic() => tweener.SetTrans(Tween.TransitionType.Cubic);
    
        public PropertyTweener EaseIn() => tweener.SetEase(Tween.EaseType.In);
        public PropertyTweener EaseOut() => tweener.SetEase(Tween.EaseType.Out);
        public PropertyTweener EaseOutIn() => tweener.SetEase(Tween.EaseType.OutIn);
        public PropertyTweener EaseInOut() => tweener.SetEase(Tween.EaseType.InOut);
    
        public PropertyTweener SetCurveInterpolator(Curve curve) =>
            tweener.SetCustomInterpolator(Callable.From<float, float>(curve.SampleBaked));
    }
}
