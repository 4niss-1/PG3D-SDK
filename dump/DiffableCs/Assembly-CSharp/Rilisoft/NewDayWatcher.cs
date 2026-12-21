namespace Rilisoft;

internal sealed class NewDayWatcher : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 东丛丒丂专上丞丘三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		public NewDayWatcher <>4__this; //Field offset: 0x28
		private WaitForSecondsRealtime <secondsRealtime>5__2; //Field offset: 0x30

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
		public 东丛丒丂专上丞丘三(int <>1__state) { }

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

	private CancellationTokenSource 一且七万丄丏万丅丗; //Field offset: 0x20
	private Nullable<DateTime> 丘万丑丈一与丗丒丘; //Field offset: 0x28
	[CompilerGenerated]
	private EventHandler 七上世丌丕丈万专七; //Field offset: 0x38

	internal event EventHandler 七上世丌丕丈万专七
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public NewDayWatcher() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Start() { }

	[IteratorStateMachine(typeof(东丛丒丂专上丞丘三))]
	private IEnumerator 丂一丘丈丝东七丘丌(CancellationToken 与七业丆丈三专业一) { }

	[CompilerGenerated]
	internal void 不丟不丑丕业丒丁丌(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丘丏丆丗丛丐丙丅东(EventHandler 丒丂丐丘丂三丅丐丕) { }

}
