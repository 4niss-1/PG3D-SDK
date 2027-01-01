namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct Handle : IEquatable<Handle>
{
	public static readonly ModuleDefinitionHandle ModuleDefinition; //Field offset: 0x0
	public static readonly AssemblyDefinitionHandle AssemblyDefinition; //Field offset: 0x4
	private readonly int _value; //Field offset: 0x0
	private readonly byte _vType; //Field offset: 0x4

	public HandleKind Kind
	{
		 get { } //Length: 86
	}

	internal int RowId
	{
		 get { } //Length: 3
	}

	internal uint Type
	{
		 get { } //Length: 8
	}

	internal byte VType
	{
		 get { } //Length: 5
	}

	private static Handle() { }

	internal Handle(byte vType, int value) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public bool Equals(Handle other) { }

	internal static Handle FromVToken(uint vToken) { }

	public HandleKind get_Kind() { }

	internal int get_RowId() { }

	internal uint get_Type() { }

	internal byte get_VType() { }

	public override int GetHashCode() { }

}
