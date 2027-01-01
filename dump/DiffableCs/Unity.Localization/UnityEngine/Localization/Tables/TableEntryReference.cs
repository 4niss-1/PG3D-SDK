namespace UnityEngine.Localization.Tables;

public struct TableEntryReference : ISerializationCallbackReceiver, IEquatable<TableEntryReference>
{
	public enum Type
	{
		Empty = 0,
		Name = 1,
		Id = 2,
	}

	[SerializeField]
	private long m_KeyId; //Field offset: 0x0
	[SerializeField]
	private string m_Key; //Field offset: 0x8
	private bool m_Valid; //Field offset: 0x10
	[CompilerGenerated]
	private Type <ReferenceType>k__BackingField; //Field offset: 0x14

	public string Key
	{
		 get { } //Length: 5
		private set { } //Length: 13
	}

	public long KeyId
	{
		 get { } //Length: 4
		private set { } //Length: 4
	}

	public Type ReferenceType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool Equals(TableEntryReference other) { }

	public override bool Equals(object obj) { }

	public string get_Key() { }

	public long get_KeyId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Type get_ReferenceType() { }

	public override int GetHashCode() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public static TableEntryReference op_Implicit(long keyId) { }

	public static string op_Implicit(TableEntryReference tableEntryReference) { }

	public static TableEntryReference op_Implicit(string key) { }

	public static long op_Implicit(TableEntryReference tableEntryReference) { }

	public string ResolveKeyName(SharedTableData sharedData) { }

	private void set_Key(string value) { }

	private void set_KeyId(long value) { }

	[CompilerGenerated]
	private void set_ReferenceType(Type value) { }

	public override string ToString() { }

	public string ToString(TableReference tableReference) { }

	internal void Validate() { }

}
