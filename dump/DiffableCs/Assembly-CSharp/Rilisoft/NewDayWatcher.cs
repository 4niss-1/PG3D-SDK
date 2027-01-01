namespace Rilisoft;

internal sealed class NewDayWatcher : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 上七丗丐一七一丙丂 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		public NewDayWatcher <>4__this; //Field offset: 0x28
		private WaitForSecondsRealtime <secondsRealtime>5__2; //Field offset: 0x30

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
		public 上七丗丐一七一丙丂(int <>1__state) { }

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

	private CancellationTokenSource 丘丘丘丌下业丏丝丕; //Field offset: 0x20
	private Nullable<DateTime> 世丂丞丛专七丁丙丐; //Field offset: 0x28
	[CompilerGenerated]
	private EventHandler 丙丒丁三丂上业下万; //Field offset: 0x38

	internal event EventHandler 丙丒丁三丂上业下万
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public NewDayWatcher() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Start() { }

	[CompilerGenerated]
	internal void 万业丒三世七与东丝(EventHandler 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(上七丗丐一七一丙丂))]
	private IEnumerator 丗业丌丞丞丟丛不丑(CancellationToken 丂丆丅丏丙一且丕丏) { }

	[CompilerGenerated]
	internal void 世丂不丒丛丑东下三(EventHandler 丁丗世下七丒丑丏丒) { }

}
