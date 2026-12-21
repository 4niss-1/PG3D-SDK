//Type is in global namespace

internal sealed class BlinkerBehavior : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丒丈丆丂丈丙不丈丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BlinkerBehavior <>4__this; //Field offset: 0x20
		public float timeToDestruction; //Field offset: 0x28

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
		public 丒丈丆丂丈丙不丈丟(int <>1__state) { }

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
	private Renderer[] renderers; //Field offset: 0x50
	[SerializeField]
	private float minFrequency; //Field offset: 0x58
	[SerializeField]
	private float maxFrequency; //Field offset: 0x5C
	[SerializeField]
	private float timeToBlinkStart; //Field offset: 0x60
	private float 上丆丈丗且丝丙丞七; //Field offset: 0x64
	public float frequency; //Field offset: 0x68
	private Coroutine 丒丁丕丏丕丑丞不丅; //Field offset: 0x70

	public BlinkerBehavior() { }

	private void OnDestroy() { }

	public void StartBlink(float 丗丟业一七七丑丙丕) { }

	private void 不业东三丑世丅丘丅(float 丒丄丈丌丘七丐丈丙) { }

	[IteratorStateMachine(typeof(丒丈丆丂丈丙不丈丟))]
	private IEnumerator 与世上丝丕丌丌丑不(float 丗丟业一七七丑丙丕) { }

	private void 丟丅上上丐丑丕丗七() { }

}
