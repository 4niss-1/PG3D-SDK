namespace Holoville.HOTween.Plugins;

public class PlugQuaternion : ABSTweenPlugin
{
	internal static Type[] validPropTypes; //Field offset: 0x0
	internal static Type[] validValueTypes; //Field offset: 0x8
	private Vector3 typedStartVal; //Field offset: 0xA8
	private Vector3 typedEndVal; //Field offset: 0xB4
	private Vector3 changeVal; //Field offset: 0xC0
	private bool beyond360; //Field offset: 0xCC

	protected override object endVal
	{
		 set { } //Length: 520
	}

	protected override object startVal
	{
		 get { } //Length: 5
		 set { } //Length: 997
	}

	private static PlugQuaternion() { }

	public PlugQuaternion(Quaternion p_endVal) { }

	public PlugQuaternion(Quaternion p_endVal, bool p_isRelative) { }

	public PlugQuaternion(Vector3 p_endVal) { }

	public PlugQuaternion(Vector3 p_endVal, bool p_isRelative) { }

	protected override void DoUpdate(float p_totElapsed) { }

	protected override object get_startVal() { }

	protected override float GetSpeedBasedDuration(float p_speed) { }

	protected override void set_endVal(object value) { }

	protected override void set_startVal(object value) { }

	protected override void SetChangeVal() { }

	protected override void SetIncremental(int p_diffIncr) { }

}
