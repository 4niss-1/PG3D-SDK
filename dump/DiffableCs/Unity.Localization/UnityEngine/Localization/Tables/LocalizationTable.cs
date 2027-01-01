namespace UnityEngine.Localization.Tables;

public abstract class LocalizationTable : ScriptableObject, IMetadataCollection, IComparable<LocalizationTable>
{
	[SerializeField]
	private LocaleIdentifier m_LocaleId; //Field offset: 0x18
	[FormerlySerializedAs("m_KeyDatabase")]
	[HideInInspector]
	[SerializeField]
	private SharedTableData m_SharedData; //Field offset: 0x28
	[SerializeField]
	private MetadataCollection m_Metadata; //Field offset: 0x30
	[SerializeField]
	private List<TableEntryData> m_TableData; //Field offset: 0x38

	public LocaleIdentifier LocaleIdentifier
	{
		 get { } //Length: 11
		 set { } //Length: 18
	}

	public IList<IMetadata> MetadataEntries
	{
		 get { } //Length: 27
	}

	public SharedTableData SharedData
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public string TableCollectionName
	{
		 get { } //Length: 40
	}

	internal List<TableEntryData> TableData
	{
		 get { } //Length: 5
	}

	protected LocalizationTable() { }

	public void AddMetadata(IMetadata md) { }

	public int CompareTo(LocalizationTable other) { }

	public bool Contains(IMetadata md) { }

	public abstract void CreateEmpty(TableEntryReference entryReference) { }

	protected long FindKeyId(string key, bool addKey) { }

	public LocaleIdentifier get_LocaleIdentifier() { }

	public IList<IMetadata> get_MetadataEntries() { }

	public SharedTableData get_SharedData() { }

	public string get_TableCollectionName() { }

	internal List<TableEntryData> get_TableData() { }

	public TObject GetMetadata() { }

	public void GetMetadatas(IList<TObject> foundItems) { }

	public IList<TObject> GetMetadatas() { }

	public bool RemoveMetadata(IMetadata md) { }

	public void set_LocaleIdentifier(LocaleIdentifier value) { }

	public void set_SharedData(SharedTableData value) { }

	public override string ToString() { }

	private void VerifySharedTableDataIsNotNull() { }

}
