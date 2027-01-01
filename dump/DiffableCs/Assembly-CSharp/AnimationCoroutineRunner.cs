//Type is in global namespace

public class AnimationCoroutineRunner : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 且丘丐世丂丑丌丂丘 : IEnumerator<object>, IEnumerator, IDisposable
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

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 且丘丐世丂丑丌丂丘(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}


	public AnimationCoroutineRunner() { }

	[IteratorStateMachine(typeof(且丘丐世丂丑丌丂丘))]
	public IEnumerator Play(Animation 万丅丙一下丁丌丑丆, string 下丅丑丛丝下专且丟, bool 丛丐三世丞丄下且丂, Action 丁丈丆下丂丄丕丄一) { }

	public void StartPlay(Animation 万丅丙一下丁丌丑丆, string 下丅丑丛丝下专且丟, bool 丛丐三世丞丄下且丂, Action 丁丈丆下丂丄丕丄一) { }

}
