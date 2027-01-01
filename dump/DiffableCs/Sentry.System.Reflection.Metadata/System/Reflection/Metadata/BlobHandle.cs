namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct BlobHandle : IEquatable<BlobHandle>
{
	internal enum VirtualIndex
	{
		Nil = 0,
		ContractPublicKeyToken = 1,
		ContractPublicKey = 2,
		AttributeUsage_AllowSingle = 3,
		AttributeUsage_AllowMultiple = 4,
		Count = 5,
	}

	private readonly uint _value; //Field offset: 0x0

	internal bool IsVirtual
	{
		 get { } //Length: 10
	}

	internal uint RawValue
	{
		 get { } //Length: 3
	}

	private ushort VirtualValue
	{
		 get { } //Length: 6
	}

	private BlobHandle(uint value) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public bool Equals(BlobHandle other) { }

	internal static BlobHandle FromOffset(int heapOffset) { }

	internal bool get_IsVirtual() { }

	internal uint get_RawValue() { }

	private ushort get_VirtualValue() { }

	public override int GetHashCode() { }

	internal int GetHeapOffset() { }

	internal VirtualIndex GetVirtualIndex() { }

	[NullableContext(1)]
	internal void SubstituteTemplateParameters(byte[] blob) { }

}
