//Type is in global namespace

public class BlitAfterEndOfFrame : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丁东不丝七丏世不丈 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BlitAfterEndOfFrame <>4__this; //Field offset: 0x20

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
		public 丁东不丝七丏世不丈(int <>1__state) { }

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

	public static RenderTexture src; //Field offset: 0x0
	public static RenderTexture dest; //Field offset: 0x8
	[SerializeField]
	private Material material; //Field offset: 0x50
	private CommandBuffer 业专丂上世专七下且; //Field offset: 0x58

	public BlitAfterEndOfFrame() { }

	[IteratorStateMachine(typeof(丁东不丝七丏世不丈))]
	public IEnumerator DrawFullScreenQuad() { }

	private void Start() { }

}
