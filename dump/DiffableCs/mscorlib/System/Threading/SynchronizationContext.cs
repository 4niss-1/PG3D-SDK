namespace System.Threading;

public class SynchronizationContext
{
	private SynchronizationContextProperties _props; //Field offset: 0x10

	public static SynchronizationContext Current
	{
		 get { } //Length: 137
	}

	internal static SynchronizationContext CurrentExplicit
	{
		 get { } //Length: 7
	}

	internal static SynchronizationContext CurrentNoFlow
	{
		[FriendAccessAllowed]
		 get { } //Length: 137
	}

	public SynchronizationContext() { }

	public virtual SynchronizationContext CreateCopy() { }

	public static SynchronizationContext get_Current() { }

	internal static SynchronizationContext get_CurrentExplicit() { }

	[FriendAccessAllowed]
	internal static SynchronizationContext get_CurrentNoFlow() { }

	private static SynchronizationContext GetThreadLocalContext() { }

	public bool IsWaitNotificationRequired() { }

	public virtual void OperationCompleted() { }

	public virtual void OperationStarted() { }

	public virtual void Post(SendOrPostCallback d, object state) { }

	public virtual void Send(SendOrPostCallback d, object state) { }

	public static void SetSynchronizationContext(SynchronizationContext syncContext) { }

	[CLSCompliant(False)]
	[PrePrepareMethod]
	public virtual int Wait(nint[] waitHandles, bool waitAll, int millisecondsTimeout) { }

	[CLSCompliant(False)]
	[PrePrepareMethod]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	protected static int WaitHelper(nint[] waitHandles, bool waitAll, int millisecondsTimeout) { }

}
