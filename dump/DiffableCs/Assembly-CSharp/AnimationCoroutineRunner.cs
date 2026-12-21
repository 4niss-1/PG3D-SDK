//Type is in global namespace

public class AnimationCoroutineRunner : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 且丁且丈业专业与丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public bool useTimeScale; //Field offset: 0x20
		public Animation animation; //Field offset: 0x28
		public string clipName; //Field offset: 0x30
		public AnimationCoroutineRunner <>4__this; //Field offset: 0x38
		public Action onComplete; //Field offset: 0x40
		private AnimationState <_currState>5__2; //Field offset: 0x48
		private bool <isPlaying>5__3; //Field offset: 0x50
		private float <_progressTime>5__4; //Field offset: 0x54
		private float <_timeAtLastFrame>5__5; //Field offset: 0x58

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 且丁且丈业专业与丝(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	public AnimationCoroutineRunner() { }

	[IteratorStateMachine(typeof(且丁且丈业专业与丝))]
	public IEnumerator Play(Animation 丝上上丑丝丏业丆与, string 丌丕丁丒不丁一丕上, bool 丕下七丈丝下丘丙七, Action 七且丏丁专世三丕丕) { }

	public void StartPlay(Animation 丝上上丑丝丏业丆与, string 丌丕丁丒不丁一丕上, bool 丕下七丈丝下丘丙七, Action 七且丏丁专世三丕丕) { }

}
