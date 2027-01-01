namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class ChangeGameObjectResObjectSegment`1 : ChangeGameObjectRes, IZeroFormatterSegment
{
	private static readonly int[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _error; //Field offset: 0x0

	public override string error
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	private static ChangeGameObjectResObjectSegment`1() { }

	public ChangeGameObjectResObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes) { }

	public bool CanDirectCopy() { }

	public override string get_error() { }

	public ArraySegment<byte> GetBufferReference() { }

	public int Serialize(ref byte[] targetBytes, int offset) { }

	public override void set_error(string value) { }

}
