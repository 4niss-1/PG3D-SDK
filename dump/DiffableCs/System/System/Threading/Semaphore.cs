namespace System.Threading;

[ComVisible(False)]
public sealed class Semaphore : WaitHandle
{
	private const int MAX_PATH; //Field offset: 0x0

	public Semaphore(int initialCount, int maximumCount) { }

	public Semaphore(int initialCount, int maximumCount, string name) { }

	private static nint CreateSemaphore_icall(int initialCount, int maximumCount, char* name, int name_length, out int errorCode) { }

	internal static nint CreateSemaphore_internal(int initialCount, int maximumCount, string name, out int errorCode) { }

	[PrePrepareMethod]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public int Release() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public int Release(int releaseCount) { }

	internal static bool ReleaseSemaphore_internal(nint handle, int releaseCount, out int previousCount) { }

}
