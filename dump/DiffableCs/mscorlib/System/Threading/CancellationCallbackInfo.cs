namespace System.Threading;

internal class CancellationCallbackInfo
{
	internal sealed class WithSyncContext : CancellationCallbackInfo
	{
		internal readonly SynchronizationContext TargetSyncContext; //Field offset: 0x30

		internal WithSyncContext(Action<object> callback, object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource, SynchronizationContext targetSyncContext) { }

	}

	private static ContextCallback s_executionContextCallback; //Field offset: 0x0
	internal readonly Action<object> Callback; //Field offset: 0x10
	internal readonly object StateForCallback; //Field offset: 0x18
	internal readonly ExecutionContext TargetExecutionContext; //Field offset: 0x20
	internal readonly CancellationTokenSource CancellationTokenSource; //Field offset: 0x28

	internal CancellationCallbackInfo(Action<object> callback, object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource) { }

	internal void ExecuteCallback() { }

	private static void ExecutionContextCallback(object obj) { }

}
