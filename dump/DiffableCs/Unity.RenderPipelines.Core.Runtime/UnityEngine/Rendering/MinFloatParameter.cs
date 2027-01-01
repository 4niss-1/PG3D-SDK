namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class MinFloatParameter : FloatParameter
{
	public float min; //Field offset: 0x20

	public override float value
	{
		 get { } //Length: 6
		 set { } //Length: 13
	}

	public MinFloatParameter(float value, float min, bool overrideState = false) { }

	public override float get_value() { }

	public override void set_value(float value) { }

}
