//Type is in global namespace

[RequireComponent(typeof(TextMesh))]
internal sealed class TextMeshCountdown : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 与七丗万七丁丈上丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TextMeshCountdown <>4__this; //Field offset: 0x20
		public float time; //Field offset: 0x28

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
		public 与七丗万七丁丈上丆(int <>1__state) { }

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
	private float TimeInSeconds; //Field offset: 0x50
	[SerializeField]
	private bool isStartOnEnable; //Field offset: 0x54
	private TextMesh 上丛丒丄丏丌丒七丆; //Field offset: 0x58
	private Coroutine 丙丂丈丐丐丑与且世; //Field offset: 0x60

	public TextMeshCountdown() { }

	private void Awake() { }

	public void SetCountdown(float 丄且丙丐上丞丅且丅) { }

	[IteratorStateMachine(typeof(与七丗万七丁丈上丆))]
	private IEnumerator 东且丒丌上万下丐与(float 丄且丙丐上丞丅且丅) { }

}
