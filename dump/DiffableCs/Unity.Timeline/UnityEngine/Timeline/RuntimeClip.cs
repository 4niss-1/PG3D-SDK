namespace UnityEngine.Timeline;

internal class RuntimeClip : RuntimeClipBase
{
	private TimelineClip m_Clip; //Field offset: 0x18
	private Playable m_Playable; //Field offset: 0x20
	private Playable m_ParentMixer; //Field offset: 0x30

	public TimelineClip clip
	{
		 get { } //Length: 5
	}

	public override double duration
	{
		 get { } //Length: 29
	}

	public override bool enable
	{
		 set { } //Length: 396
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
		 get { } //Length: 45
	}

	public RuntimeClip(TimelineClip clip, Playable clipPlayable, Playable parentMixer) { }

	private void Create(TimelineClip clip, Playable clipPlayable, Playable parentMixer) { }

	public override void DisableAt(double localTime, double rootDuration, FrameData frameData) { }

	public override void EvaluateAt(double localTime, FrameData frameData) { }

	public TimelineClip get_clip() { }

	public override double get_duration() { }

	public Playable get_mixer() { }

	public Playable get_playable() { }

	public override double get_start() { }

	public override void set_enable(bool value) { }

	public void SetDuration(double duration) { }

	public void SetTime(double time) { }

}
