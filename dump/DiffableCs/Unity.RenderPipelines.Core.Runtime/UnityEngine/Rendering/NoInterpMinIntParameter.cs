namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class NoInterpMinIntParameter
{
	public int min; //Field offset: 0x20

	public override int value
	{
		 get { } //Length: 4
		 set { } //Length: 12
	}

	public NoInterpMinIntParameter(int value, int min, bool overrideState = false) { }

	public override int get_value() { }

	public override void set_value(int value) { }

}
