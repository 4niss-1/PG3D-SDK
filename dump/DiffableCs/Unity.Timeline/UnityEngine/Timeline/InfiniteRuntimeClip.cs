namespace UnityEngine.Timeline;

internal class InfiniteRuntimeClip : RuntimeElement
{
	private static readonly long kIntervalEnd; //Field offset: 0x0
	private Playable m_Playable; //Field offset: 0x18

	public override bool enable
	{
		 set { } //Length: 121
	}

	public override long intervalEnd
	{
		 get { } //Length: 78
	}

	public override long intervalStart
	{
		 get { } //Length: 3
	}

	private static InfiniteRuntimeClip() { }

	public InfiniteRuntimeClip(Playable playable) { }

	public override void DisableAt(double localTime, double rootDuration, FrameData frameData) { }

	public override void EvaluateAt(double localTime, FrameData frameData) { }

	public override long get_intervalEnd() { }

	public override long get_intervalStart() { }

	public override void set_enable(bool value) { }

}
