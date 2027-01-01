namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ModuleDefinitionHandle : IEquatable<ModuleDefinitionHandle>
{
	private readonly int _rowId; //Field offset: 0x0

	internal ModuleDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public bool Equals(ModuleDefinitionHandle other) { }

	public override int GetHashCode() { }

}
