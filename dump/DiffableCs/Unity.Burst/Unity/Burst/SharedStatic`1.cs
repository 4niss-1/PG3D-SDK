namespace Unity.Burst;

[IsReadOnly]
public struct SharedStatic`1
{
	private readonly void* _buffer; //Field offset: 0x0

	public T Data
	{
		 get { } //Length: 36
	}

	private SharedStatic`1(void* buffer) { }

	public T get_Data() { }

	public static SharedStatic<T> GetOrCreateUnsafe(uint alignment, long hashCode, long subHashCode) { }

}
