//Type is in global namespace

public class PlaySoundRepeatedly : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丗丆丁丞丟下丆丄丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlaySoundRepeatedly <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public 丗丆丁丞丟下丆丄丞(int <>1__state) { }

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

	public float Between; //Field offset: 0x20
	public float Delay; //Field offset: 0x24
	public float Interval; //Field offset: 0x28
	public int Repeats; //Field offset: 0x2C
	private AudioSource 丅且丁一丗下丟丈丏; //Field offset: 0x30

	public PlaySoundRepeatedly() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丗丆丁丞丟下丆丄丞))]
	private IEnumerator 业七丕丑且丝丌不专() { }

}
