namespace System.Buffers;

public interface IBufferWriter`1
{

	public void Advance(int count) { }

	public Memory<T> GetMemory(int sizeHint = 0) { }

}
