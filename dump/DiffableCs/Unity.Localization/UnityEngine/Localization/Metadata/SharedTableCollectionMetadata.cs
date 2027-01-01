namespace UnityEngine.Localization.Metadata;

public abstract class SharedTableCollectionMetadata : IMetadata, ISerializationCallbackReceiver
{
	private class Item
	{
		[SerializeField]
		private long m_KeyId; //Field offset: 0x10
		[SerializeField]
		private List<string> m_TableCodes; //Field offset: 0x18

		public long KeyId
		{
			 get { } //Length: 5
			 set { } //Length: 5
		}

		public List<string> Tables
		{
			 get { } //Length: 5
			 set { } //Length: 13
		}

		public Item() { }

		public long get_KeyId() { }

		public List<string> get_Tables() { }

		public void set_KeyId(long value) { }

		public void set_Tables(List<string> value) { }

	}

	[HideInInspector]
	[SerializeField]
	private List<Item> m_Entries; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<long, HashSet<string>> <EntriesLookup>k__BackingField; //Field offset: 0x18

	public Dictionary<long, HashSet<string>> EntriesLookup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsEmpty
	{
		 get { } //Length: 74
	}

	protected SharedTableCollectionMetadata() { }

	public void AddEntry(long keyId, string code) { }

	public bool Contains(long keyId) { }

	public bool Contains(long keyId, string code) { }

	[CompilerGenerated]
	public Dictionary<long, HashSet<string>> get_EntriesLookup() { }

	public bool get_IsEmpty() { }

	public virtual void OnAfterDeserialize() { }

	public virtual void OnBeforeSerialize() { }

	public void RemoveEntry(long keyId, string code) { }

	[CompilerGenerated]
	public void set_EntriesLookup(Dictionary<long, HashSet<string>> value) { }

}
