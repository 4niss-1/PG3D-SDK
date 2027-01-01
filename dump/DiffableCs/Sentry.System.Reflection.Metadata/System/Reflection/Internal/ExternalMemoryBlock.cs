namespace System.Reflection.Internal;

internal sealed class ExternalMemoryBlock : AbstractMemoryBlock
{
	private readonly object _memoryOwner; //Field offset: 0x10
	private byte* _buffer; //Field offset: 0x18
	private int _size; //Field offset: 0x20

	public override byte* Pointer
	{
		 get { } //Length: 5
	}

	public override int Size
	{
		 get { } //Length: 4
	}

	public ExternalMemoryBlock(object memoryOwner, byte* buffer, int size) { }

	public override void Dispose() { }

	public override byte* get_Pointer() { }

	public override int get_Size() { }

}
