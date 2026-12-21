//Type is in global namespace

internal sealed class WheelSpinnerGacha : WheelSpinnerBase
{
	[CompilerGenerated]
	private sealed class 丑丙丙丐丑丁丟丘且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelSpinnerGacha <>4__this; //Field offset: 0x20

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
		public 丑丙丙丐丑丁丟丘且(int <>1__state) { }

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

	[SerializeField]
	private float duration; //Field offset: 0x60
	[SerializeField]
	private float startSpinDelay; //Field offset: 0x64
	[SerializeField]
	private Animation animationPlayer; //Field offset: 0x68
	[SerializeField]
	private string spinAnimationName; //Field offset: 0x70
	[SerializeField]
	private AudioSource audioPlayer; //Field offset: 0x78
	[SerializeField]
	private AudioClip spinSound; //Field offset: 0x80
	[SerializeField]
	private GameObject rewardAnimation; //Field offset: 0x88
	[SerializeField]
	private List<GameObject> disableIfSpin; //Field offset: 0x90
	[SerializeField]
	private List<GameObject> enableIfSpin; //Field offset: 0x98
	private Coroutine 丏丆丞业丆丂丐万东; //Field offset: 0xA0

	public WheelSpinnerGacha() { }

	internal virtual void 且业丒丕丅丑丑丁万() { }

	internal virtual void 丕丕丝丌业丞万且业() { }

	private void 业丒丟丛下丛丛七丂() { }

	internal virtual void 业丞专丌丛上丏上丗(WheelProgressCellView 世上丑丅丛七丏七丂) { }

	[IteratorStateMachine(typeof(丑丙丙丐丑丁丟丘且))]
	private IEnumerator 丝一世七丆与丝丂东() { }

}
