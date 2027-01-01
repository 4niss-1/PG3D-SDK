namespace ZeroFormatter.Segments;

[DefaultMember("Item")]
internal class VariableListSegment`2 : IZeroFormatterSegment
{

	public override T Item
	{
		 get { } //Length: 422
		 set { } //Length: 226
	}

	private VariableListSegment`2(DirtyTracker tracker, ArraySegment<byte> originalBytes, int length) { }

	public bool CanDirectCopy() { }

	internal static VariableListSegment<TTypeResolver, T> Create(DirtyTracker tracker, byte[] bytes, int offset, out int byteSize) { }

	public override T get_Item(int index) { }

	public ArraySegment<byte> GetBufferReference() { }

	protected override int GetOffset(int index) { }

	public int Serialize(ref byte[] bytes, int offset) { }

	public override void set_Item(int index, T value) { }

}
