namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteSceneObjectSegment`1 : RemoteScene, IZeroFormatterSegment
{
	private static readonly int[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _path; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteGameObject[]> _rootGameObjects; //Field offset: 0x0

	public override bool isActive
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public override string path
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override RemoteGameObject[] rootGameObjects
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	private static RemoteSceneObjectSegment`1() { }

	public RemoteSceneObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes) { }

	public bool CanDirectCopy() { }

	public override bool get_isActive() { }

	public override string get_path() { }

	public override RemoteGameObject[] get_rootGameObjects() { }

	public ArraySegment<byte> GetBufferReference() { }

	public int Serialize(ref byte[] targetBytes, int offset) { }

	public override void set_isActive(bool value) { }

	public override void set_path(string value) { }

	public override void set_rootGameObjects(RemoteGameObject[] value) { }

}
