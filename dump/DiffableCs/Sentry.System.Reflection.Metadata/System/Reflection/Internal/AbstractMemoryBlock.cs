namespace System.Reflection.Internal;

internal abstract class AbstractMemoryBlock : IDisposable
{

	public abstract byte* Pointer
	{
		 get { } //Length: 0
	}

	public abstract int Size
	{
		 get { } //Length: 0
	}

	protected AbstractMemoryBlock() { }

	public abstract void Dispose() { }

	public abstract byte* get_Pointer() { }

	public abstract int get_Size() { }

	public BlobReader GetReader() { }

}
