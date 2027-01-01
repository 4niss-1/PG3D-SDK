namespace Holoville.HOTween.Plugins.Core;

public class PlugFloat : ABSTweenPlugin
{
	internal static Type[] validPropTypes; //Field offset: 0x0
	internal static Type[] validValueTypes; //Field offset: 0x8
	private float typedStartVal; //Field offset: 0xA8
	private float typedEndVal; //Field offset: 0xAC
	private float changeVal; //Field offset: 0xB0

	protected override object endVal
	{
		 set { } //Length: 133
	}

	protected override object startVal
	{
		 get { } //Length: 5
		 set { } //Length: 280
	}

	private static PlugFloat() { }

	public PlugFloat(float p_endVal, bool p_isRelative) { }

	protected override void DoUpdate(float p_totElapsed) { }

	protected override object get_startVal() { }

	protected override float GetSpeedBasedDuration(float p_speed) { }

	protected override void set_endVal(object value) { }

	protected override void set_startVal(object value) { }

	protected override void SetChangeVal() { }

	protected override void SetIncremental(int p_diffIncr) { }

}
