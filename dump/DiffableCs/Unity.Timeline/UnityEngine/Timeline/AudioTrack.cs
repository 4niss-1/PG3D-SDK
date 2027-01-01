namespace UnityEngine.Timeline;

[ExcludeFromPreset]
[TrackBindingType(typeof(AudioSource))]
[TrackClipType(typeof(AudioPlayableAsset), False)]
public class AudioTrack : TrackAsset
{
	[CompilerGenerated]
	private sealed class <get_outputs>d__4 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private PlayableBinding <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x38
		public AudioTrack <>4__this; //Field offset: 0x40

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
		public <get_outputs>d__4(int <>1__state) { }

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
	private AudioMixerProperties m_TrackProperties; //Field offset: 0xA0

	public override IEnumerable<PlayableBinding> outputs
	{
		[IteratorStateMachine(typeof(<get_outputs>d__4))]
		 get { } //Length: 113
	}

	public AudioTrack() { }

	internal override Playable CompileClips(PlayableGraph graph, GameObject go, IList<TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree) { }

	public TimelineClip CreateClip(AudioClip clip) { }

	[IteratorStateMachine(typeof(<get_outputs>d__4))]
	public override IEnumerable<PlayableBinding> get_outputs() { }

	private void OnValidate() { }

}
