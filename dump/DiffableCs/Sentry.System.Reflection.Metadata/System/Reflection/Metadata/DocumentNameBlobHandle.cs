namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct DocumentNameBlobHandle : IEquatable<DocumentNameBlobHandle>
{
	private readonly int _heapOffset; //Field offset: 0x0

	private DocumentNameBlobHandle(int heapOffset) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public bool Equals(DocumentNameBlobHandle other) { }

	internal static DocumentNameBlobHandle FromOffset(int heapOffset) { }

	public override int GetHashCode() { }

	public static BlobHandle op_Implicit(DocumentNameBlobHandle handle) { }

}
