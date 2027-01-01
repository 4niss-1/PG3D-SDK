namespace UnityEngine.Rendering;

public class AnimationCurveParameter
{

	public AnimationCurveParameter(AnimationCurve value, bool overrideState = false) { }

	public override object Clone() { }

	public override int GetHashCode() { }

	public override void Interp(AnimationCurve lhsCurve, AnimationCurve rhsCurve, float t) { }

	public override void SetValue(VolumeParameter parameter) { }

}
