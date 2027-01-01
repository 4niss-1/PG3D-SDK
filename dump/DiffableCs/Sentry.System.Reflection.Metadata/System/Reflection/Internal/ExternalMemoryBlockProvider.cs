namespace System.Reflection.Internal;

internal sealed class ExternalMemoryBlockProvider : MemoryBlockProvider
{
	private byte* _memory; //Field offset: 0x10
	private int _size; //Field offset: 0x18

	public override int Size
	{
		 get { } //Length: 4
	}

	public ExternalMemoryBlockProvider(byte* memory, int size) { }

	protected override void Dispose(bool disposing) { }

	public override int get_Size() { }

	[NullableContext(1)]
	protected override AbstractMemoryBlock GetMemoryBlockImpl(int start, int size) { }

	[NullableContext(1)]
	public override Stream GetStream(out StreamConstraints constraints) { }

}
