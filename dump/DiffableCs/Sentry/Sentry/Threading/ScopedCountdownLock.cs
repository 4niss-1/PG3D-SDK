namespace Sentry.Threading;

[DebuggerDisplay("IsSet = {IsSet}, Count = {Count}, IsEngaged = {IsEngaged}")]
internal sealed class ScopedCountdownLock : IDisposable
{
	[CompilerFeatureRequired("RefStructs")]
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct CounterScope : IDisposable
	{
		[Nullable(2)]
		private ScopedCountdownLock _lockObj; //Field offset: 0x0

		internal bool IsEntered
		{
			 get { } //Length: 8
		}

		[NullableContext(1)]
		internal CounterScope(ScopedCountdownLock lockObj) { }

		public void Dispose() { }

		internal bool get_IsEntered() { }

	}

	[CompilerFeatureRequired("RefStructs")]
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct LockScope : IDisposable
	{
		[Nullable(2)]
		private ScopedCountdownLock _lockObj; //Field offset: 0x0

		internal bool IsEntered
		{
			 get { } //Length: 8
		}

		[NullableContext(1)]
		internal LockScope(ScopedCountdownLock lockObj) { }

		public void Dispose() { }

		internal bool get_IsEntered() { }

		internal void Wait() { }

	}

	[Nullable(1)]
	private readonly CountdownEvent _event; //Field offset: 0x10
	private InterlockedBoolean _isEngaged; //Field offset: 0x18

	internal bool IsEngaged
	{
		 get { } //Length: 25
	}

	internal ScopedCountdownLock() { }

	public void Dispose() { }

	private void ExitCounterScope() { }

	private void ExitLockScope() { }

	internal bool get_IsEngaged() { }

	internal CounterScope TryEnterCounterScope() { }

	internal LockScope TryEnterLockScope() { }

}
