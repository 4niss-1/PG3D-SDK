namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class NoInterpClampedIntParameter
{
	public int min; //Field offset: 0x20
	public int max; //Field offset: 0x24

	public override int value
	{
		 get { } //Length: 4
		 set { } //Length: 22
	}

	public NoInterpClampedIntParameter(int value, int min, int max, bool overrideState = false) { }

	public override int get_value() { }

	public override void set_value(int value) { }

}
