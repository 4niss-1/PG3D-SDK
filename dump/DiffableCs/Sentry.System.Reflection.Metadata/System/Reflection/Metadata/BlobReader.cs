namespace System.Reflection.Metadata;

[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
internal struct BlobReader
{
	private static readonly char[] s_nullCharArray; //Field offset: 0x0
	private static readonly uint[] s_corEncodeTokenArray; //Field offset: 0x8
	private readonly MemoryBlock _block; //Field offset: 0x0
	private readonly byte* _endPointer; //Field offset: 0x10
	private byte* _currentPointer; //Field offset: 0x18

	public int Length
	{
		 get { } //Length: 4
	}

	public int Offset
	{
		 get { } //Length: 6
		 set { } //Length: 31
	}

	public int RemainingBytes
	{
		 get { } //Length: 7
	}

	private static BlobReader() { }

	public BlobReader(byte* buffer, int length) { }

	internal BlobReader(MemoryBlock block) { }

	private void CheckBounds(int offset, int byteCount) { }

	public int get_Length() { }

	public int get_Offset() { }

	public int get_RemainingBytes() { }

	private byte* GetCurrentPointerAndAdvance(int length) { }

	private byte* GetCurrentPointerAndAdvance1() { }

	internal MemoryBlock GetMemoryBlockAt(int offset, int length) { }

	public BlobHandle ReadBlobHandle() { }

	public byte ReadByte() { }

	[NullableContext(1)]
	public byte[] ReadBytes(int byteCount) { }

	public int ReadCompressedInteger() { }

	private int ReadCompressedIntegerOrInvalid() { }

	public int ReadCompressedSignedInteger() { }

	public Guid ReadGuid() { }

	public short ReadInt16() { }

	public int ReadInt32() { }

	public long ReadInt64() { }

	public ushort ReadUInt16() { }

	public uint ReadUInt32() { }

	public ulong ReadUInt64() { }

	[NullableContext(1)]
	public string ReadUTF8(int byteCount) { }

	[NullableContext(1)]
	internal string ReadUtf8NullTerminated() { }

	public void Reset() { }

	public void set_Offset(int value) { }

	internal bool TryAlign(byte alignment) { }

	public bool TryReadCompressedInteger(out int value) { }

	public bool TryReadCompressedSignedInteger(out int value) { }

}
