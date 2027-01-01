namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct DocumentHandle : IEquatable<DocumentHandle>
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

	private DocumentHandle(int rowId) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public bool Equals(DocumentHandle other) { }

	internal static DocumentHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public override int GetHashCode() { }

	public static bool op_Equality(DocumentHandle left, DocumentHandle right) { }

}
