namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}, IsEmpty = {IsEmpty}")]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility]
public struct UnsafeText : IDisposable, IUTF8Bytes, INativeList<byte>, IIndexable<byte>
{
	internal UntypedUnsafeList m_UntypedListData; //Field offset: 0x0

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 88
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 112
	}

	public void Dispose() { }

	internal static void Free(UnsafeText* data) { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public int get_Length() { }

	public byte* GetUnsafePtr() { }

	[ExcludeFromBurstCompatTesting("Returns managed string")]
	public override string ToString() { }

}
