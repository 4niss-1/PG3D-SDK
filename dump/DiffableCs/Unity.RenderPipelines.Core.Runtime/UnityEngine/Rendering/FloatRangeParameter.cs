namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class FloatRangeParameter
{
	public float min; //Field offset: 0x20
	public float max; //Field offset: 0x24

	public override Vector2 value
	{
		 get { } //Length: 19
		 set { } //Length: 38
	}

	public FloatRangeParameter(Vector2 value, float min, float max, bool overrideState = false) { }

	public override Vector2 get_value() { }

	public override void Interp(Vector2 from, Vector2 to, float t) { }

	public override void set_value(Vector2 value) { }

}
