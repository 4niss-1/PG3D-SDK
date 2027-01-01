namespace Holoville.HOTween.Plugins.Core;

public class PlugVector4 : ABSTweenPlugin
{
	internal static Type[] validPropTypes; //Field offset: 0x0
	internal static Type[] validValueTypes; //Field offset: 0x8
	private Vector4 typedStartVal; //Field offset: 0xA8
	private Vector4 typedEndVal; //Field offset: 0xB8
	private Vector4 changeVal; //Field offset: 0xC8

	protected override object endVal
	{
		 set { } //Length: 150
	}

	protected override object startVal
	{
		 get { } //Length: 5
		 set { } //Length: 409
	}

	private static PlugVector4() { }

	public PlugVector4(Vector4 p_endVal, bool p_isRelative) { }

	protected override void DoUpdate(float p_totElapsed) { }

	protected override object get_startVal() { }

	protected override float GetSpeedBasedDuration(float p_speed) { }

	protected override void set_endVal(object value) { }

	protected override void set_startVal(object value) { }

	protected override void SetChangeVal() { }

	protected override void SetIncremental(int p_diffIncr) { }

}
