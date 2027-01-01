namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteArrayPropertyObjectSegment`1 : RemoteArrayProperty, IZeroFormatterSegment
{
	private static readonly int[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _name; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _elementType; //Field offset: 0x0
	private CacheSegment<TTypeResolver, List<string>> _value; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _exception; //Field offset: 0x0

	public override bool canRead
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public override bool canWrite
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public override string elementType
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public override string exception
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public override bool isPublicRead
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public override bool isPublicWrite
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

	private static RemoteArrayPropertyObjectSegment`1() { }

	public RemoteArrayPropertyObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes) { }

	public bool CanDirectCopy() { }

	public override bool get_canRead() { }

	public override bool get_canWrite() { }

	public override string get_elementType() { }

	public override string get_exception() { }

	public override bool get_isPublicRead() { }

	public override bool get_isPublicWrite() { }

	public override string get_name() { }

	public override List<string> get_value() { }

	public ArraySegment<byte> GetBufferReference() { }

	public int Serialize(ref byte[] targetBytes, int offset) { }

	public override void set_canRead(bool value) { }

	public override void set_canWrite(bool value) { }

	public override void set_elementType(string value) { }

	public override void set_exception(string value) { }

	public override void set_isPublicRead(bool value) { }

	public override void set_isPublicWrite(bool value) { }

	public override void set_name(string value) { }

	public override void set_value(List<string> value) { }

}
