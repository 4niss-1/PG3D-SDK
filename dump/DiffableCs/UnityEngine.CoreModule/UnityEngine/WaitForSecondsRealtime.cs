namespace UnityEngine;

public class WaitForSecondsRealtime : CustomYieldInstruction
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <waitTime>k__BackingField; //Field offset: 0x10
	private float m_WaitUntilTime; //Field offset: 0x14

	public override bool keepWaiting
	{
		 get { } //Length: 153
	}

	public float waitTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public WaitForSecondsRealtime(float time) { }

	public override bool get_keepWaiting() { }

	[CompilerGenerated]
	public float get_waitTime() { }

	public override void Reset() { }

	[CompilerGenerated]
	public void set_waitTime(float value) { }

}
