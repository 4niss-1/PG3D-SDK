namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteGameObjectObjectSegment`1 : RemoteGameObject, IZeroFormatterSegment
{
	private static readonly int[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _name; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteComponent[]> _components; //Field offset: 0x0
	private CacheSegment<TTypeResolver, List<RemoteGameObject>> _childGameObjects; //Field offset: 0x0

	public override bool active
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public override List<RemoteGameObject> childGameObjects
	{
		 get { } //Length: 27
		 set { } //Length: 30
	}

	public override RemoteComponent[] components
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public override int instanceId
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public override string name
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override int parentInstanceId
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public override int pendingChildCount
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	private static RemoteGameObjectObjectSegment`1() { }

	public RemoteGameObjectObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes) { }

	public bool CanDirectCopy() { }

	public override bool get_active() { }

	public override List<RemoteGameObject> get_childGameObjects() { }

	public override RemoteComponent[] get_components() { }

	public override int get_instanceId() { }

	public override string get_name() { }

	public override int get_parentInstanceId() { }

	public override int get_pendingChildCount() { }

	public ArraySegment<byte> GetBufferReference() { }

	public int Serialize(ref byte[] targetBytes, int offset) { }

	public override void set_active(bool value) { }

	public override void set_childGameObjects(List<RemoteGameObject> value) { }

	public override void set_components(RemoteComponent[] value) { }

	public override void set_instanceId(int value) { }

	public override void set_name(string value) { }

	public override void set_parentInstanceId(int value) { }

	public override void set_pendingChildCount(int value) { }

}
