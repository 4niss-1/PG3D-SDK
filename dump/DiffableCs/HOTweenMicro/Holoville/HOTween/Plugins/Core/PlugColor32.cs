namespace Holoville.HOTween.Plugins.Core;

public class PlugColor32 : ABSTweenPlugin
{
	internal static Type[] validPropTypes; //Field offset: 0x0
	internal static Type[] validValueTypes; //Field offset: 0x8
	private Color typedStartVal; //Field offset: 0xA8
	private Color typedEndVal; //Field offset: 0xB8
	private Color diffChangeVal; //Field offset: 0xC8

	protected override object endVal
	{
		 set { } //Length: 273
	}

	protected override object startVal
	{
		 get { } //Length: 5
		 set { } //Length: 535
	}

	private static PlugColor32() { }

	public PlugColor32(Color32 p_endVal, bool p_isRelative) { }

	protected override void DoUpdate(float p_totElapsed) { }

	protected override object get_startVal() { }

	protected override float GetSpeedBasedDuration(float p_speed) { }

	protected override void set_endVal(object value) { }

	protected override void set_startVal(object value) { }

	protected override void SetChangeVal() { }

	protected override void SetIncremental(int p_diffIncr) { }

}
