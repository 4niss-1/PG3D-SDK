namespace ZeroFormatter.Segments;

[DefaultMember("Item")]
internal class FixedListSegment`2 : IZeroFormatterSegment
{
	private readonly int elementSize; //Field offset: 0x0

	public override T Item
	{
		 get { } //Length: 343
		 set { } //Length: 379
	}

	private FixedListSegment`2(DirtyTracker tracker, ArraySegment<byte> originalBytes, int length) { }

	public bool CanDirectCopy() { }

	internal static FixedListSegment<TTypeResolver, T> Create(DirtyTracker tracker, byte[] bytes, int offset, out int byteSize) { }

	public override T get_Item(int index) { }

	public ArraySegment<byte> GetBufferReference() { }

	protected override int GetOffset(int index) { }

	public int Serialize(ref byte[] bytes, int offset) { }

	public override void set_Item(int index, T value) { }

}
