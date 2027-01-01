namespace UnityEngine.Localization.Metadata;

public class MetadataCollection : IMetadataCollection
{
	[SerializeReference]
	private List<IMetadata> m_Items; //Field offset: 0x10

	public bool HasData
	{
		 get { } //Length: 81
	}

	public IList<IMetadata> MetadataEntries
	{
		 get { } //Length: 5
	}

	public MetadataCollection() { }

	public void AddMetadata(IMetadata md) { }

	public bool Contains(IMetadata md) { }

	public bool get_HasData() { }

	public IList<IMetadata> get_MetadataEntries() { }

	public TObject GetMetadata() { }

	public void GetMetadatas(IList<TObject> foundItems) { }

	public IList<TObject> GetMetadatas() { }

	public bool HasMetadata() { }

	public bool RemoveMetadata(IMetadata md) { }

}
