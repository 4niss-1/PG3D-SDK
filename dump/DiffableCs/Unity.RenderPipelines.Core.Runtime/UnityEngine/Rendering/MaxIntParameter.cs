namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class MaxIntParameter : IntParameter
{
	public int max; //Field offset: 0x20

	public override int value
	{
		 get { } //Length: 4
		 set { } //Length: 12
	}

	public MaxIntParameter(int value, int max, bool overrideState = false) { }

	public override int get_value() { }

	public override void set_value(int value) { }

}
