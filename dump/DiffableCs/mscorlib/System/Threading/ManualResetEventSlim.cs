namespace System.Threading;

[DebuggerDisplay("Set = {IsSet}")]
public class ManualResetEventSlim : IDisposable
{
	private static Action<object> s_cancellationTokenCallback; //Field offset: 0x0
	private object m_lock; //Field offset: 0x10
	private ManualResetEvent m_eventObj; //Field offset: 0x18
	private int m_combinedState; //Field offset: 0x20

	public bool IsSet
	{
		 get { } //Length: 81
		private set { } //Length: 38
	}

	public int SpinCount
	{
		 get { } //Length: 83
		private set { } //Length: 63
	}

	private int Waiters
	{
		 get { } //Length: 80
		 set { } //Length: 167
	}

	public WaitHandle WaitHandle
	{
		 get { } //Length: 146
	}

	private static ManualResetEventSlim() { }

	public ManualResetEventSlim() { }

	public ManualResetEventSlim(bool initialState) { }

	public ManualResetEventSlim(bool initialState, int spinCount) { }

	private static void CancellationTokenCallback(object obj) { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	private void EnsureLockObjectCreated() { }

	private static int ExtractStatePortion(int state, int mask) { }

	private static int ExtractStatePortionAndShiftRight(int state, int mask, int rightBitShiftCount) { }

	public bool get_IsSet() { }

	public int get_SpinCount() { }

	private int get_Waiters() { }

	public WaitHandle get_WaitHandle() { }

	private void Initialize(bool initialState, int spinCount) { }

	private bool LazyInitializeEvent() { }

	public void Reset() { }

	public void Set() { }

	private void Set(bool duringCancellation) { }

	private void set_IsSet(bool value) { }

	private void set_SpinCount(int value) { }

	private void set_Waiters(int value) { }

	private void ThrowIfDisposed() { }

	private void UpdateStateAtomically(int newBits, int updateBitsMask) { }

	public void Wait() { }

	public void Wait(CancellationToken cancellationToken) { }

	public bool Wait(TimeSpan timeout, CancellationToken cancellationToken) { }

	public bool Wait(int millisecondsTimeout) { }

	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

}
