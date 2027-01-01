namespace Xsolla.Core;

internal static class OrderStatusCache
{
	[CompilerGenerated]
	private sealed class <PerformSuccess>d__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Action<OrderStatus> callback; //Field offset: 0x20
		public OrderStatus status; //Field offset: 0x28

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
		public <PerformSuccess>d__4(int <>1__state) { }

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

	private static readonly Dictionary<int, OrderStatus> Items; //Field offset: 0x0

	private static OrderStatusCache() { }

	private static OrderStatus GetCompleted(int orderId) { }

	[IteratorStateMachine(typeof(<PerformSuccess>d__4))]
	private static IEnumerator PerformSuccess(OrderStatus status, Action<OrderStatus> callback) { }

	public static bool TryPerform(int orderId, Action<OrderStatus> callback) { }

	public static void UpdateStatus(OrderStatus orderStatus) { }

}
