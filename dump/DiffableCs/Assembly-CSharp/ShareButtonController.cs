//Type is in global namespace

internal sealed class ShareButtonController : PGBehaviour
{
	public enum 丁丟三万下丅丒七丂 : int
	{
		None = 0,
		Full = 1,
		Square_Left = 2,
		Square_Center = 3,
		Square_Right = 4,
	}

	[CompilerGenerated]
	private sealed class 世业丌丆丗丌丌不与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ShareButtonController <>4__this; //Field offset: 0x20
		public 丁丟三万下丅丒七丂 screenshotType; //Field offset: 0x28
		private NativeShare <nativeShare>5__2; //Field offset: 0x30
		private Texture2D <screenImage>5__3; //Field offset: 0x38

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
		public 世业丌丆丗丌丌不与(int <>1__state) { }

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
	internal string _titleKey; //Field offset: 0x50
	[SerializeField]
	internal string _textKey; //Field offset: 0x58
	[SerializeField]
	internal string _linkURL; //Field offset: 0x60
	[SerializeField]
	internal 丁丟三万下丅丒七丂 _screenshotType; //Field offset: 0x68
	[SerializeField]
	internal List<GameObject> disableOnScreen; //Field offset: 0x70
	[SerializeField]
	internal List<GameObject> enableOnScreen; //Field offset: 0x78
	private Coroutine 丛丏丟上世丘不与东; //Field offset: 0x80

	public ShareButtonController() { }

	public void U_Share() { }

	[IteratorStateMachine(typeof(世业丌丆丗丌丌不与))]
	private IEnumerator 丅丟不一东三与专不(丁丟三万下丅丒七丂 丅丂一丗丅丆丄丁丗) { }

	internal void 丘丅业丅不丑丟丗丟(string 丞且丘丑丄丘丐丄丁, string 丁上丕丟与丞丑丛丗, string 丙丂且丒丝不专丞丕, 丁丟三万下丅丒七丂 丅丂一丗丅丆丄丁丗) { }

	private Texture2D 丞东丆丘丞丈上下丘(丁丟三万下丅丒七丂 丅丂一丗丅丆丄丁丗) { }

}
