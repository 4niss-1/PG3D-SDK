namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct StringHandle : IEquatable<StringHandle>
{
	private readonly uint _value; //Field offset: 0x0

	private StringHandle(uint value) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public bool Equals(StringHandle other) { }

	internal static StringHandle FromOffset(int heapOffset) { }

	public override int GetHashCode() { }

	internal int GetHeapOffset() { }

}
