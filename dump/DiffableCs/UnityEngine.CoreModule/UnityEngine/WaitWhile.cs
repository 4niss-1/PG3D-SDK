namespace UnityEngine;

public sealed class WaitWhile : CustomYieldInstruction
{
	private readonly Func<bool> m_Predicate; //Field offset: 0x10
	private readonly Action m_TimeoutCallback; //Field offset: 0x18
	private readonly WaitTimeoutMode m_TimeoutMode; //Field offset: 0x20
	private readonly double m_MaxExecutionTime; //Field offset: 0x28

	public override bool keepWaiting
	{
		 get { } //Length: 176
	}

	public WaitWhile(Func<bool> predicate) { }

	public override bool get_keepWaiting() { }

	private double GetTime() { }

}
