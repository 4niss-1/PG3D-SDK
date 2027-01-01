namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class MaxFloatParameter : FloatParameter
{
	public float max; //Field offset: 0x20

	public override float value
	{
		 get { } //Length: 6
		 set { } //Length: 13
	}

	public MaxFloatParameter(float value, float max, bool overrideState = false) { }

	public override float get_value() { }

	public override void set_value(float value) { }

}
