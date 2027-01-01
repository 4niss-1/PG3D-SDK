namespace UnityEngine.Timeline;

internal class ScheduleRuntimeClip : RuntimeClipBase
{
	private TimelineClip m_Clip; //Field offset: 0x18
	private Playable m_Playable; //Field offset: 0x20
	private Playable m_ParentMixer; //Field offset: 0x30
	private double m_StartDelay; //Field offset: 0x40
	private double m_FinishTail; //Field offset: 0x48
	private bool m_Started; //Field offset: 0x50

	public TimelineClip clip
	{
		 get { } //Length: 5
	}

	public override double duration
	{
		 get { } //Length: 74
	}

	public override bool enable
	{
		 set { } //Length: 291
	}

	public Playable mixer
	{
		 get { } //Length: 11
	}

	public Playable playable
	{
		 get { } //Length: 11
	}

	public override double start
	{
		 get { } //Length: 125
	}

	public ScheduleRuntimeClip(TimelineClip clip, Playable clipPlayable, Playable parentMixer, double startDelay = 0.2, double finishTail = 0.1) { }

	private void Create(TimelineClip clip, Playable clipPlayable, Playable parentMixer, double startDelay, double finishTail) { }

	public override void DisableAt(double localTime, double rootDuration, FrameData frameData) { }

	public override void EvaluateAt(double localTime, FrameData frameData) { }

	public TimelineClip get_clip() { }

	public override double get_duration() { }

	public Playable get_mixer() { }

	public Playable get_playable() { }

	public override double get_start() { }

	public override void set_enable(bool value) { }

	public void SetTime(double time) { }

}
