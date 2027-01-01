namespace System.Buffers;

public abstract class MemoryManager`1
{

	public virtual Memory<T> Memory
	{
		 get { } //Length: 118
	}

	public virtual Memory<T> get_Memory() { }

	public abstract Span<T> GetSpan() { }

	public abstract MemoryHandle Pin(int elementIndex = 0) { }

	protected internal virtual bool TryGetArray(out ArraySegment<T> segment) { }

}
