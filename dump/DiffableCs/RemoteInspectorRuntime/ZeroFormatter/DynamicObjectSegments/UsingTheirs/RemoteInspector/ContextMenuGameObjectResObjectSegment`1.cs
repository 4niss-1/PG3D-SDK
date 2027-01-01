namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class ContextMenuGameObjectResObjectSegment`1 : ContextMenuGameObjectRes, IZeroFormatterSegment
{
	private static readonly int[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _error; //Field offset: 0x0
	private RemoteGameObject _newGameObject; //Field offset: 0x0

	public override string error
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override RemoteGameObject newGameObject
	{
		 get { } //Length: 5
		 set { } //Length: 75
	}

	private static ContextMenuGameObjectResObjectSegment`1() { }

	public ContextMenuGameObjectResObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes) { }

	public bool CanDirectCopy() { }

	public override string get_error() { }

	public override RemoteGameObject get_newGameObject() { }

	public ArraySegment<byte> GetBufferReference() { }

	public int Serialize(ref byte[] targetBytes, int offset) { }

	public override void set_error(string value) { }

	public override void set_newGameObject(RemoteGameObject value) { }

}
