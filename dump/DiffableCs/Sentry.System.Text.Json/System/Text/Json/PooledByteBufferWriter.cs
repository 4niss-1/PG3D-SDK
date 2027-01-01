namespace System.Text.Json;

internal sealed class PooledByteBufferWriter : IBufferWriter<byte>, IDisposable
{
	private byte[] _rentedBuffer; //Field offset: 0x10
	private int _index; //Field offset: 0x18

	public ReadOnlyMemory<byte> WrittenMemory
	{
		 get { } //Length: 144
	}

	private PooledByteBufferWriter() { }

	public PooledByteBufferWriter(int initialCapacity) { }

	public void Advance(int count) { }

	private void CheckAndResizeBuffer(int sizeHint) { }

	public void ClearAndReturnBuffers() { }

	private void ClearHelper() { }

	public static PooledByteBufferWriter CreateEmptyInstanceForCaching() { }

	public void Dispose() { }

	public ReadOnlyMemory<byte> get_WrittenMemory() { }

	public Memory<byte> GetMemory(int sizeHint = 256) { }

	public void InitializeEmptyInstance(int initialCapacity) { }

}
