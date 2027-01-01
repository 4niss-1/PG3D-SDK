namespace System.Text.Encodings.Web;

[Nullable(0)]
[NullableContext(1)]
internal class TextEncoderSettings
{
	[CompilerGenerated]
	private sealed class <GetAllowedCodePoints>d__14 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private int <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		public TextEncoderSettings <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

		private int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 33
		}

		[DebuggerHidden]
		public <GetAllowedCodePoints>d__14(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[DebuggerHidden]
		private int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private AllowedBmpCodePointsBitmap _allowedCodePointsBitmap; //Field offset: 0x10

	public TextEncoderSettings(UnicodeRange[] allowedRanges) { }

	public virtual void AllowRange(UnicodeRange range) { }

	public virtual void AllowRanges(UnicodeRange[] ranges) { }

	[IteratorStateMachine(typeof(<GetAllowedCodePoints>d__14))]
	public virtual IEnumerable<int> GetAllowedCodePoints() { }

	internal AllowedBmpCodePointsBitmap GetAllowedCodePointsBitmap() { }

}
