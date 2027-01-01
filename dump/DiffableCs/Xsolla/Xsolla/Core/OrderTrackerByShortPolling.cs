namespace Xsolla.Core;

internal class OrderTrackerByShortPolling : OrderTracker
{
	[CompilerGenerated]
	private sealed class <TrackOrderStatus>d__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OrderTrackerByShortPolling <>4__this; //Field offset: 0x20
		private float <timeLimit>5__2; //Field offset: 0x28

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
		public <TrackOrderStatus>d__4(int <>1__state) { }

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

	private Coroutine checkStatusCoroutine; //Field offset: 0x20

	public OrderTrackerByShortPolling(OrderTrackingData trackingData) { }

	private void HandleError(Error error) { }

	private void HandleOrderDone() { }

	public override void Start() { }

	public override void Stop() { }

	[IteratorStateMachine(typeof(<TrackOrderStatus>d__4))]
	private IEnumerator TrackOrderStatus() { }

}
