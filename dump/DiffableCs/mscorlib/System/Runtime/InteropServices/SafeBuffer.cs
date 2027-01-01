namespace System.Runtime.InteropServices;

public abstract class SafeBuffer : SafeHandleZeroOrMinusOneIsInvalid
{
	private static readonly nuint Uninitialized; //Field offset: 0x0
	private nuint _numBytes; //Field offset: 0x20

	[CLSCompliant(False)]
	public ulong ByteLength
	{
		 get { } //Length: 175
	}

	private static SafeBuffer() { }

	protected SafeBuffer(bool ownsHandle) { }

	[CLSCompliant(False)]
	public void AcquirePointer(ref byte* pointer) { }

	public ulong get_ByteLength() { }

	[CLSCompliant(False)]
	public void Initialize(ulong numBytes) { }

	private static InvalidOperationException NotInitialized() { }

	public void ReleasePointer() { }

}
