//Type is in global namespace

internal sealed class ShareButtonController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 专世丞丕丌上丝与丘 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ShareButtonController <>4__this; //Field offset: 0x20
		public 丙丏丒丂七丕丏丂丝 screenshotType; //Field offset: 0x28
		private NativeShare <nativeShare>5__2; //Field offset: 0x30
		private Texture2D <screenImage>5__3; //Field offset: 0x38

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
		public 专世丞丕丌上丝与丘(int <>1__state) { }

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

	internal enum 丙丏丒丂七丕丏丂丝
	{
		None = 0,
		Full = 1,
		Square_Left = 2,
		Square_Center = 3,
		Square_Right = 4,
	}

	[SerializeField]
	internal string _titleKey; //Field offset: 0x50
	[SerializeField]
	internal string _textKey; //Field offset: 0x58
	[SerializeField]
	internal string _linkURL; //Field offset: 0x60
	[SerializeField]
	internal 丙丏丒丂七丕丏丂丝 _screenshotType; //Field offset: 0x68
	[SerializeField]
	internal List<GameObject> disableOnScreen; //Field offset: 0x70
	[SerializeField]
	internal List<GameObject> enableOnScreen; //Field offset: 0x78
	private Coroutine 三七不丏三丙七丑丕; //Field offset: 0x80

	public ShareButtonController() { }

	public void U_Share() { }

	private Texture2D 七丌业专丈丄丏丒业(丙丏丒丂七丕丏丂丝 丌上专丞丅不世丏丐) { }

	internal void 丅丞与业世七丂万丂(string 丅丘丅与三且丙万上, string 三下丄东丕丁丒丅丛, string 丘丌丝一不世丛丒丛, 丙丏丒丂七丕丏丂丝 丌上专丞丅不世丏丐) { }

	[IteratorStateMachine(typeof(专世丞丕丌上丝与丘))]
	private IEnumerator 丗七且丅丛七丏丘丒(丙丏丒丂七丕丏丂丝 丌上专丞丅不世丏丐) { }

}
