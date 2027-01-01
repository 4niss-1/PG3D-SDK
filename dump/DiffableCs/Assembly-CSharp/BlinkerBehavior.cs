//Type is in global namespace

internal sealed class BlinkerBehavior : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 不业万上丐三与专专 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BlinkerBehavior <>4__this; //Field offset: 0x20
		public float timeToDestruction; //Field offset: 0x28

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
		public 不业万上丐三与专专(int <>1__state) { }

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

	[SerializeField]
	private Renderer[] renderers; //Field offset: 0x50
	[SerializeField]
	private float minFrequency; //Field offset: 0x58
	[SerializeField]
	private float maxFrequency; //Field offset: 0x5C
	[SerializeField]
	private float timeToBlinkStart; //Field offset: 0x60
	private float 不丅七丞与丕丘丙丐; //Field offset: 0x64
	public float frequency; //Field offset: 0x68
	private Coroutine 丁丌丙丄丑不丗丗下; //Field offset: 0x70

	public BlinkerBehavior() { }

	private void OnDestroy() { }

	public void StartBlink(float 丄七一东七丘丒丗业) { }

	private void 下世丞下且上丟上下(float 东丞丗下不丒丘丏不) { }

	[IteratorStateMachine(typeof(不业万上丐三与专专))]
	private IEnumerator 丐丒丛丞丞丄丆世丄(float 丄七一东七丘丒丗业) { }

	private void 世丞丁七丛丞专万且() { }

}
