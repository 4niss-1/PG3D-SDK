namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteComponentObjectSegment`1 : RemoteComponent, IZeroFormatterSegment
{
	private static readonly int[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _type; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteField[]> _fields; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteArrayField[]> _arrayFields; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteProperty[]> _properties; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteArrayProperty[]> _arrayProperties; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _error; //Field offset: 0x0

	public override RemoteArrayField[] arrayFields
	{
		 get { } //Length: 27
		 set { } //Length: 30
	}

	public override RemoteArrayProperty[] arrayProperties
	{
		 get { } //Length: 30
		 set { } //Length: 30
	}

	public override bool enabled
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public override string error
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public override RemoteField[] fields
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public override bool hasEnabled
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public override int instanceId
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public override RemoteProperty[] properties
	{
		 get { } //Length: 30
		 set { } //Length: 30
	}

	public override string type
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	private static RemoteComponentObjectSegment`1() { }

	public RemoteComponentObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes) { }

	public bool CanDirectCopy() { }

	public override RemoteArrayField[] get_arrayFields() { }

	public override RemoteArrayProperty[] get_arrayProperties() { }

	public override bool get_enabled() { }

	public override string get_error() { }

	public override RemoteField[] get_fields() { }

	public override bool get_hasEnabled() { }

	public override int get_instanceId() { }

	public override RemoteProperty[] get_properties() { }

	public override string get_type() { }

	public ArraySegment<byte> GetBufferReference() { }

	public int Serialize(ref byte[] targetBytes, int offset) { }

	public override void set_arrayFields(RemoteArrayField[] value) { }

	public override void set_arrayProperties(RemoteArrayProperty[] value) { }

	public override void set_enabled(bool value) { }

	public override void set_error(string value) { }

	public override void set_fields(RemoteField[] value) { }

	public override void set_hasEnabled(bool value) { }

	public override void set_instanceId(int value) { }

	public override void set_properties(RemoteProperty[] value) { }

	public override void set_type(string value) { }

}
