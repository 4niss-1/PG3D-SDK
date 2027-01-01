namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct AssemblyDefinitionHandle : IEquatable<AssemblyDefinitionHandle>
{
	private readonly int _rowId; //Field offset: 0x0

	internal AssemblyDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public bool Equals(AssemblyDefinitionHandle other) { }

	public override int GetHashCode() { }

}
