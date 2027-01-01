namespace UnityEngine.Timeline;

public class AudioPlayableAsset : PlayableAsset, ITimelineClipAsset
{
	[CompilerGenerated]
	private sealed class <get_outputs>d__16 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private PlayableBinding <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x38
		public AudioPlayableAsset <>4__this; //Field offset: 0x40

		private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 19
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 78
		}

		[DebuggerHidden]
		public <get_outputs>d__16(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

		[DebuggerHidden]
		private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private AudioClip m_Clip; //Field offset: 0x18
	[SerializeField]
	private bool m_Loop; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private float m_bufferingTime; //Field offset: 0x24
	[SerializeField]
	private AudioClipProperties m_ClipProperties; //Field offset: 0x28

	internal float bufferingTime
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public AudioClip clip
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public ClipCaps clipCaps
	{
		 get { } //Length: 14
	}

	public override double duration
	{
		 get { } //Length: 180
	}

	public bool loop
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public override IEnumerable<PlayableBinding> outputs
	{
		[IteratorStateMachine(typeof(<get_outputs>d__16))]
		 get { } //Length: 113
	}

	public AudioPlayableAsset() { }

	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	internal float get_bufferingTime() { }

	public AudioClip get_clip() { }

	public ClipCaps get_clipCaps() { }

	public override double get_duration() { }

	public bool get_loop() { }

	[IteratorStateMachine(typeof(<get_outputs>d__16))]
	public override IEnumerable<PlayableBinding> get_outputs() { }

	internal void set_bufferingTime(float value) { }

	public void set_clip(AudioClip value) { }

	public void set_loop(bool value) { }

}
