namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public class ScreenshotEventProcessor : ISentryEventProcessor
{
	[CompilerGenerated]
	private sealed class <CaptureScreenshotCoroutine>d__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public ScreenshotEventProcessor <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public SentryEvent event; //Field offset: 0x28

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
		public <CaptureScreenshotCoroutine>d__6(int <>1__state) { }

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

	private readonly SentryUnityOptions _options; //Field offset: 0x10
	private readonly ISentryMonoBehaviour _sentryMonoBehaviour; //Field offset: 0x18
	private int _isCapturingScreenshot; //Field offset: 0x20

	public ScreenshotEventProcessor(SentryUnityOptions sentryOptions) { }

	internal ScreenshotEventProcessor(SentryUnityOptions sentryOptions, ISentryMonoBehaviour sentryMonoBehaviour) { }

	internal virtual void CaptureAttachment(SentryId eventId, SentryAttachment attachment) { }

	[IteratorStateMachine(typeof(<CaptureScreenshotCoroutine>d__6))]
	internal IEnumerator CaptureScreenshotCoroutine(SentryEvent event) { }

	internal virtual Texture2D CreateNewScreenshotTexture2D(SentryUnityOptions options) { }

	public SentryEvent Process(SentryEvent event) { }

	internal virtual YieldInstruction WaitForEndOfFrame() { }

}
