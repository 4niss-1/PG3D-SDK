namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteArrayFieldObjectSegment`1 : RemoteArrayField, IZeroFormatterSegment
{
	private static readonly int[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _name; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _elementType; //Field offset: 0x0
	private CacheSegment<TTypeResolver, List<string>> _value; //Field offset: 0x0

	public override string elementType
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override bool isPublic
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public override string name
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override List<string> value
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	private static RemoteArrayFieldObjectSegment`1() { }

	public RemoteArrayFieldObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes) { }

	public bool CanDirectCopy() { }

	public override string get_elementType() { }

	public override bool get_isPublic() { }

	public override string get_name() { }

	public override List<string> get_value() { }

	public ArraySegment<byte> GetBufferReference() { }

	public int Serialize(ref byte[] targetBytes, int offset) { }

	public override void set_elementType(string value) { }

	public override void set_isPublic(bool value) { }

	public override void set_name(string value) { }

	public override void set_value(List<string> value) { }

}
