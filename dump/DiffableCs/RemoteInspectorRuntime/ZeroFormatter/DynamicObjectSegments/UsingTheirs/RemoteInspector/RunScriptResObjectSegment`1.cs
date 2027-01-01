namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RunScriptResObjectSegment`1 : RunScriptRes, IZeroFormatterSegment
{
	private static readonly int[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _error; //Field offset: 0x0
	private CacheSegment<TTypeResolver, string> _resultText; //Field offset: 0x0

	public override string error
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override string resultText
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	private static RunScriptResObjectSegment`1() { }

	public RunScriptResObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes) { }

	public bool CanDirectCopy() { }

	public override string get_error() { }

	public override string get_resultText() { }

	public ArraySegment<byte> GetBufferReference() { }

	public int Serialize(ref byte[] targetBytes, int offset) { }

	public override void set_error(string value) { }

	public override void set_resultText(string value) { }

}
