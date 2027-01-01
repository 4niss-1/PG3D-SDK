namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodDebugInformationHandle : IEquatable<MethodDebugInformationHandle>
{
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		 get { } //Length: 3
	}

	private MethodDebugInformationHandle(int rowId) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public bool Equals(MethodDebugInformationHandle other) { }

	internal static MethodDebugInformationHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public override int GetHashCode() { }

}
