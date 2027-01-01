namespace Holoville.HOTween.Plugins;

public class PlugString : ABSTweenPlugin
{
	internal static Type[] validPropTypes; //Field offset: 0x0
	internal static Type[] validValueTypes; //Field offset: 0x8
	private string typedStartVal; //Field offset: 0xA8
	private string typedEndVal; //Field offset: 0xB0
	private float changeVal; //Field offset: 0xB8

	protected override object endVal
	{
		 set { } //Length: 141
	}

	protected override object startVal
	{
		 get { } //Length: 5
		 set { } //Length: 285
	}

	private static PlugString() { }

	public PlugString(string p_endVal, bool p_isRelative) { }

	protected override void DoUpdate(float p_totElapsed) { }

	protected override object get_startVal() { }

	protected override float GetSpeedBasedDuration(float p_speed) { }

	protected override void set_endVal(object value) { }

	protected override void set_startVal(object value) { }

	protected override void SetChangeVal() { }

	protected override void SetIncremental(int p_diffIncr) { }

}
