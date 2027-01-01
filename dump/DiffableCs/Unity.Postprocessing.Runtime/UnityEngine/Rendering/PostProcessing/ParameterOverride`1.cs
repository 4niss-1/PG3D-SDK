namespace UnityEngine.Rendering.PostProcessing;

public class ParameterOverride`1 : ParameterOverride
{
	public T value; //Field offset: 0x0

	public ParameterOverride`1() { }

	public ParameterOverride`1(T value) { }

	public ParameterOverride`1(T value, bool overrideState) { }

	public override int GetHash() { }

	internal override void Interp(ParameterOverride from, ParameterOverride to, float t) { }

	public virtual void Interp(T from, T to, float t) { }

	public static T op_Implicit(ParameterOverride<T> prop) { }

	public void Override(T x) { }

	internal override void SetValue(ParameterOverride parameter) { }

}
