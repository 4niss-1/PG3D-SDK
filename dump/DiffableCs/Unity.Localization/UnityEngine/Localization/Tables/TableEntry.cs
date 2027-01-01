namespace UnityEngine.Localization.Tables;

public class TableEntry : IMetadataCollection
{
	private SharedTableEntry m_SharedTableEntry; //Field offset: 0x10
	[CompilerGenerated]
	private LocalizationTable <Table>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private TableEntryData <Data>k__BackingField; //Field offset: 0x20

	internal TableEntryData Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Key
	{
		 get { } //Length: 101
		 set { } //Length: 93
	}

	public long KeyId
	{
		 get { } //Length: 27
	}

	public string LocalizedValue
	{
		 get { } //Length: 27
	}

	public IList<IMetadata> MetadataEntries
	{
		 get { } //Length: 36
	}

	public SharedTableEntry SharedEntry
	{
		 get { } //Length: 86
	}

	public LocalizationTable Table
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public TableEntry() { }

	public void AddMetadata(IMetadata md) { }

	public void AddSharedMetadata(SharedTableCollectionMetadata md) { }

	public void AddSharedMetadata(SharedTableEntryMetadata md) { }

	public void AddTagMetadata() { }

	public bool Contains(IMetadata md) { }

	[CompilerGenerated]
	internal TableEntryData get_Data() { }

	public string get_Key() { }

	public long get_KeyId() { }

	public string get_LocalizedValue() { }

	public IList<IMetadata> get_MetadataEntries() { }

	public SharedTableEntry get_SharedEntry() { }

	[CompilerGenerated]
	public LocalizationTable get_Table() { }

	public TObject GetMetadata() { }

	public void GetMetadatas(IList<TObject> foundItems) { }

	public IList<TObject> GetMetadatas() { }

	public bool HasTagMetadata() { }

	public bool RemoveMetadata(IMetadata md) { }

	public void RemoveSharedMetadata(SharedTableEntryMetadata md) { }

	public void RemoveSharedMetadata(SharedTableCollectionMetadata md) { }

	public void RemoveTagMetadata() { }

	[CompilerGenerated]
	internal void set_Data(TableEntryData value) { }

	public void set_Key(string value) { }

	[CompilerGenerated]
	internal void set_Table(LocalizationTable value) { }

	public override string ToString() { }

}
