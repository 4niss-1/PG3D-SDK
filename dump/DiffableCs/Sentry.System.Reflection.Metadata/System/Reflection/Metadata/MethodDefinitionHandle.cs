namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodDefinitionHandle : IEquatable<MethodDefinitionHandle>
{
	private readonly int _rowId; //Field offset: 0x0

	private MethodDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public bool Equals(MethodDefinitionHandle other) { }

	internal static MethodDefinitionHandle FromRowId(int rowId) { }

	public override int GetHashCode() { }

	public static MethodDefinitionHandle op_Explicit(Handle handle) { }

	public MethodDebugInformationHandle ToDebugInformationHandle() { }

}
