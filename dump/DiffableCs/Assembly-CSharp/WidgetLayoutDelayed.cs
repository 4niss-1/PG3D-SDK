//Type is in global namespace

internal sealed class WidgetLayoutDelayed : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 专丄丌丂丐丌不丏丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WidgetLayoutDelayed <>4__this; //Field offset: 0x20
		private Enumerator<UIWidget> <>7__wrap1; //Field offset: 0x28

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
		public 专丄丌丂丐丌不丏丏(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 业丝一丆丅丟不东一() { }

	}

	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x50
	[SerializeField]
	private float stepDelay; //Field offset: 0x58
	private Coroutine 丁业丘丄上世三丒丄; //Field offset: 0x60

	public WidgetLayoutDelayed() { }

	public void Animate() { }

	private void OnDisable() { }

	[IteratorStateMachine(typeof(专丄丌丂丐丌不丏丏))]
	private IEnumerator 下丏七丙丟下丘丏世() { }

}
