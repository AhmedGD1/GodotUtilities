using Godot;

namespace GodotUtilities;

public static class TweenExtension
{
    #region Properties

    internal static readonly NodePath PropertyColor = "color";
    internal static readonly NodePath PropertyScale = "scale";
    internal static readonly NodePath PropertyModulate = "modulate";
    internal static readonly NodePath PropertyPosition = "position";
    internal static readonly NodePath PropertyRotation = "rotation";
    internal static readonly NodePath PropertySelfModulate = "self_modulate";
    internal static readonly NodePath PropertyGlobalPosition = "global_position";
    internal static readonly NodePath PropertyRotationDegrees = "rotation_degrees";

    internal static readonly NodePath PropertyOffsetTransformPos = "offset_transform_position";
    internal static readonly NodePath PropertyOffsetTransformRotation = "offset_transform_rotation";
    internal static readonly NodePath PropertyOffsetTransformScale = "offset_transform_scale";
    internal static readonly NodePath PropertyOffsetTransformPosRatio = "offset_transform_position_ratio";

    internal static readonly NodePath PropertyModulateAlpha = "modulate:a";
    internal static readonly NodePath PropertySelfModulateAlpha = "self_modulate:a";

    #endregion

    extension(Tween tween)
    {
        #region Helpers

        public Tween Sine() => tween.SetTrans(Tween.TransitionType.Sine);
        public Tween Back() => tween.SetTrans(Tween.TransitionType.Back);
        public Tween Circ() => tween.SetTrans(Tween.TransitionType.Circ);
        public Tween Quad() => tween.SetTrans(Tween.TransitionType.Quad);
        public Tween Expo() => tween.SetTrans(Tween.TransitionType.Expo);
        public Tween Cubic() => tween.SetTrans(Tween.TransitionType.Cubic);
        public Tween Quint() => tween.SetTrans(Tween.TransitionType.Quint);
        public Tween Quart() => tween.SetTrans(Tween.TransitionType.Quart);
        public Tween Bounce() => tween.SetTrans(Tween.TransitionType.Bounce);
        public Tween Linear() => tween.SetTrans(Tween.TransitionType.Linear);
        public Tween Spring() => tween.SetTrans(Tween.TransitionType.Spring);
        public Tween Elastic() => tween.SetTrans(Tween.TransitionType.Elastic);

        public Tween EaseIn() => tween.SetEase(Tween.EaseType.In);
        public Tween EaseOut() => tween.SetEase(Tween.EaseType.Out);
        public Tween EaseOutIn() => tween.SetEase(Tween.EaseType.OutIn);
        public Tween EaseInOut() => tween.SetEase(Tween.EaseType.InOut);

        public SignalAwaiter WaitToFinish() => tween.ToSignal(tween, Tween.SignalName.Finished);

        public void KillIfValid()
        {
            if (!tween.IsNullOrInvalid())
                tween.Kill();
        }

        #endregion

        #region Additional

        public CallbackTweener TweenAction(Action action) => tween.TweenCallback(Callable.From(action));

        public MethodTweener TweenMethod<[MustBeVariant] T>(Action<T> action, T from, T to, double duration) =>
            tween.TweenMethod(Callable.From(action), Variant.From(from), Variant.From(to), duration);

        public PropertyTweener TweenShader(ShaderMaterial material, string paramName, Variant value, double duration) =>
            tween.TweenProperty(material, $"shader_parameter/{paramName}", value, duration);

        public AwaitTweener TweenAwait(GodotObject owner, StringName name) =>
            tween.TweenAwait(new Signal(owner, name));

        #endregion

        #region Transform

        public PropertyTweener TweenPosition(GodotObject target, Variant to, double duration) =>
            tween.TweenProperty(target, PropertyPosition, to, duration);

        public PropertyTweener TweenGlobalPosition(GodotObject target, Variant to, double duration) =>
            tween.TweenProperty(target, PropertyGlobalPosition, to, duration);

        public PropertyTweener TweenScale(GodotObject target, Variant value, double duration) =>
            tween.TweenProperty(target, PropertyScale, value, duration);

        public PropertyTweener TweenRotation(GodotObject target, Variant value, double duration) =>
            tween.TweenProperty(target, PropertyRotation, value, duration);

        public PropertyTweener TweenRotationDegrees(GodotObject target, Variant value, double duration) =>
            tween.TweenProperty(target, PropertyRotationDegrees, value, duration);

        #endregion

        #region Offset Transform

        public PropertyTweener TweenOffsetPosition(Control control, Vector2 value, double duration) =>
            tween.TweenProperty(control, PropertyOffsetTransformPos, value, duration);

        public PropertyTweener TweenOffsetPositionRatio(Control control, Vector2 value, double duration) =>
            tween.TweenProperty(control, PropertyOffsetTransformPosRatio, value, duration);

        public PropertyTweener TweenOffsetScale(Control control, Vector2 value, double duration) =>
            tween.TweenProperty(control, PropertyOffsetTransformScale, value, duration);

        public PropertyTweener TweenOffsetRotation(Control control, float value, double duration) =>
            tween.TweenProperty(control, PropertyOffsetTransformRotation, value, duration);

        #endregion

        #region Colors

        public PropertyTweener TweenColor(GodotObject target, Color value, double duration) =>
            tween.TweenProperty(target, PropertyColor, value, duration);

        public PropertyTweener TweenModulate(CanvasItem item, Color color, double duration) =>
            tween.TweenProperty(item, PropertyModulate, color, duration);

        public PropertyTweener TweenSelfModulate(CanvasItem item, Color color, double duration) =>
            tween.TweenProperty(item, PropertySelfModulate, color, duration);

        public PropertyTweener TweenModulateAlpha(CanvasItem item, float alpha, double duration) =>
            tween.TweenProperty(item, PropertyModulateAlpha, alpha, duration);

        public PropertyTweener TweenSelfModulateAlpha(CanvasItem item, float alpha, double duration) =>
            tween.TweenProperty(item, PropertySelfModulateAlpha, alpha, duration);

        #endregion
    }

    extension(Tweener tween)
    {
        public SignalAwaiter WaitToFinish() => tween.ToSignal(tween, Tweener.SignalName.Finished);
    }
}
