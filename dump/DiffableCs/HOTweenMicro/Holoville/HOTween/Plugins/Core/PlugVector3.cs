namespace Holoville.HOTween.Plugins.Core;

public class PlugVector3 : ABSTweenPlugin
{
	internal static Type[] validPropTypes; //Field offset: 0x0
	internal static Type[] validValueTypes; //Field offset: 0x8
	private Vector3 typedStartVal; //Field offset: 0xA8
	private Vector3 typedEndVal; //Field offset: 0xB4
	private Vector3 changeVal; //Field offset: 0xC0

	protected override object endVal
	{
		 set { } //Length: 166
	}

	protected override object startVal
	{
		 get { } //Length: 5
		 set { } //Length: 409
	}

	private static PlugVector3() { }

	public PlugVector3(Vector3 p_endVal, bool p_isRelative) { }

	protected override void DoUpdate(float p_totElapsed) { }

	protected override object get_startVal() { }

	protected override float GetSpeedBasedDuration(float p_speed) { }

	protected override void set_endVal(object value) { }

	protected override void set_startVal(object value) { }

	protected override void SetChangeVal() { }

	protected override void SetIncremental(int p_diffIncr) { }

}
