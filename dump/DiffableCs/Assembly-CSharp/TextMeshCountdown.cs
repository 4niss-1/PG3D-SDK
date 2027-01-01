//Type is in global namespace

[RequireComponent(typeof(TextMesh))]
internal sealed class TextMeshCountdown : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丐丁一丆丈丏七与丘 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TextMeshCountdown <>4__this; //Field offset: 0x20
		public float time; //Field offset: 0x28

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
		public 丐丁一丆丈丏七与丘(int <>1__state) { }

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
	private float TimeInSeconds; //Field offset: 0x50
	[SerializeField]
	private bool isStartOnEnable; //Field offset: 0x54
	private TextMesh 且一丒丄丛丆业专丁; //Field offset: 0x58
	private Coroutine 专丗丘一丟且丕丆丆; //Field offset: 0x60

	public TextMeshCountdown() { }

	private void Awake() { }

	public void SetCountdown(float 丐业丁丞不丕且与七) { }

	[IteratorStateMachine(typeof(丐丁一丆丈丏七与丘))]
	private IEnumerator 丙丕世丑丑万与丁专(float 丐业丁丞不丕且与七) { }

}
