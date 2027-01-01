namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class AnrWatchDogSingleThreaded : AnrWatchDog
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public IDiagnosticLogger logger; //Field offset: 0x10
		[Nullable(0)]
		public AnrWatchDogSingleThreaded <>4__this; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <.ctor>b__0() { }

		internal void <.ctor>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <UpdateUiStatus>d__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public AnrWatchDogSingleThreaded <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private WaitForSecondsRealtime <waitForSeconds>5__2; //Field offset: 0x28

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
		public <UpdateUiStatus>d__5(int <>1__state) { }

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

	private readonly Stopwatch _watch; //Field offset: 0x38
	private bool _stop; //Field offset: 0x40
	[Nullable(2)]
	private Coroutine _updateUiStatusCoroutine; //Field offset: 0x48

	internal AnrWatchDogSingleThreaded(IDiagnosticLogger logger, SentryMonoBehaviour monoBehaviour, TimeSpan detectionTimeout) { }

	internal override void Stop(bool wait = false) { }

	[IteratorStateMachine(typeof(<UpdateUiStatus>d__5))]
	private IEnumerator UpdateUiStatus() { }

}
