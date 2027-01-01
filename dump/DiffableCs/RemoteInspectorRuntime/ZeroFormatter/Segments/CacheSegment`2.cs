namespace ZeroFormatter.Segments;

internal struct CacheSegment`2 : IZeroFormatterSegment
{
	private readonly DirtyTracker tracker; //Field offset: 0x0
	private SegmentState state; //Field offset: 0x0
	private ArraySegment<byte> serializedBytes; //Field offset: 0x0
	private T cached; //Field offset: 0x0

	public T Value
	{
		 get { } //Length: 318
		 set { } //Length: 81
	}

	public CacheSegment`2(DirtyTracker tracker, ArraySegment<byte> originalBytes) { }

	public bool CanDirectCopy() { }

	public T get_Value() { }

	public ArraySegment<byte> GetBufferReference() { }

	public int Serialize(ref byte[] targetBytes, int offset) { }

	public void set_Value(T value) { }

}
