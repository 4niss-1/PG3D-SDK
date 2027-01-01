namespace UnityEngine.Localization.Tables;

public struct TableReference : ISerializationCallbackReceiver, IEquatable<TableReference>
{
	public enum Type
	{
		Empty = 0,
		Guid = 1,
		Name = 2,
	}

	private static readonly Dictionary<Guid, string> s_GuidToStringCache; //Field offset: 0x0
	private const string k_GuidTag; //Field offset: 0x0
	private static readonly Dictionary<string, Guid> s_StringToGuidCache; //Field offset: 0x8
	[FormerlySerializedAs("m_TableName")]
	[SerializeField]
	private string m_TableCollectionName; //Field offset: 0x0
	private bool m_Valid; //Field offset: 0x8
	[CompilerGenerated]
	private Type <ReferenceType>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private Guid <TableCollectionNameGuid>k__BackingField; //Field offset: 0x10

	public Type ReferenceType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal SharedTableData SharedTableData
	{
		 get { } //Length: 1444
	}

	public string TableCollectionName
	{
		 get { } //Length: 125
		private set { } //Length: 8
	}

	public Guid TableCollectionNameGuid
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static TableReference() { }

	public bool Equals(TableReference other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	[IsReadOnly]
	public Type get_ReferenceType() { }

	internal SharedTableData get_SharedTableData() { }

	public string get_TableCollectionName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Guid get_TableCollectionNameGuid() { }

	public override int GetHashCode() { }

	internal string GetSerializedString() { }

	internal static Guid GuidFromString(string value) { }

	internal static bool IsGuid(string value) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public static string op_Implicit(TableReference tableReference) { }

	public static Guid op_Implicit(TableReference tableReference) { }

	public static TableReference op_Implicit(string tableCollectionName) { }

	public static TableReference op_Implicit(Guid tableCollectionNameGuid) { }

	[CompilerGenerated]
	private void set_ReferenceType(Type value) { }

	private void set_TableCollectionName(string value) { }

	[CompilerGenerated]
	private void set_TableCollectionNameGuid(Guid value) { }

	internal static string StringFromGuid(Guid value) { }

	internal static TableReference TableReferenceFromString(string value) { }

	public override string ToString() { }

	internal void Validate() { }

}
