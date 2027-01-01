namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerToggleHistory : DebugUIHandlerToggle
{
	[CompilerGenerated]
	private sealed class <RefreshAfterSanitization>d__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DebugUIHandlerToggleHistory <>4__this; //Field offset: 0x20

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
		public <RefreshAfterSanitization>d__4(int <>1__state) { }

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

	private const float k_XOffset; //Field offset: 0x0
	private Toggle[] historyToggles; //Field offset: 0x80

	public DebugUIHandlerToggleHistory() { }

	[IteratorStateMachine(typeof(<RefreshAfterSanitization>d__4))]
	private IEnumerator RefreshAfterSanitization() { }

	internal override void SetWidget(Widget widget) { }

	protected internal override void UpdateValueLabel() { }

}
