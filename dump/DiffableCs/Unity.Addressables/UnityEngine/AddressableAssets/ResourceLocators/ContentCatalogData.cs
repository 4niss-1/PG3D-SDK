namespace UnityEngine.AddressableAssets.ResourceLocators;

public class ContentCatalogData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResourceLocation, string> <>9__48_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetData>b__48_0(IResourceLocation d) { }

	}

	private struct Bucket
	{
		public int dataOffset; //Field offset: 0x0
		public int[] entries; //Field offset: 0x8

	}

	private class CompactLocation : IResourceLocation
	{
		private ResourceLocationMap m_Locator; //Field offset: 0x10
		private string m_InternalId; //Field offset: 0x18
		private string m_ProviderId; //Field offset: 0x20
		private object m_Dependency; //Field offset: 0x28
		private object m_Data; //Field offset: 0x30
		private int m_HashCode; //Field offset: 0x38
		private int m_DependencyHashCode; //Field offset: 0x3C
		private string m_PrimaryKey; //Field offset: 0x40
		private Type m_Type; //Field offset: 0x48

		public object Data
		{
			 get { } //Length: 5
		}

		public IList<IResourceLocation> Dependencies
		{
			 get { } //Length: 152
		}

		public int DependencyHashCode
		{
			 get { } //Length: 4
		}

		public bool HasDependencies
		{
			 get { } //Length: 9
		}

		public string InternalId
		{
			 get { } //Length: 5
		}

		public string PrimaryKey
		{
			 get { } //Length: 5
			 set { } //Length: 13
		}

		public string ProviderId
		{
			 get { } //Length: 5
		}

		public Type ResourceType
		{
			 get { } //Length: 5
		}

		public CompactLocation(ResourceLocationMap locator, string internalId, string providerId, object dependencyKey, object data, int depHash, string primaryKey, Type type) { }

		public object get_Data() { }

		public IList<IResourceLocation> get_Dependencies() { }

		public int get_DependencyHashCode() { }

		public bool get_HasDependencies() { }

		public string get_InternalId() { }

		public string get_PrimaryKey() { }

		public string get_ProviderId() { }

		public Type get_ResourceType() { }

		public int Hash(Type t) { }

		public void set_PrimaryKey(string value) { }

		public override string ToString() { }

	}

	private static int kMagic; //Field offset: 0x0
	private const int kVersion; //Field offset: 0x0
	private const int k_EntryDataItemPerEntry; //Field offset: 0x0
	private const int kBytesPerInt32; //Field offset: 0x0
	public string LocalHash; //Field offset: 0x10
	internal IResourceLocation location; //Field offset: 0x18
	[SerializeField]
	internal string m_LocatorId; //Field offset: 0x20
	[SerializeField]
	internal string m_BuildResultHash; //Field offset: 0x28
	[SerializeField]
	private ObjectInitializationData m_InstanceProviderData; //Field offset: 0x30
	[SerializeField]
	private ObjectInitializationData m_SceneProviderData; //Field offset: 0x60
	[SerializeField]
	internal List<ObjectInitializationData> m_ResourceProviderData; //Field offset: 0x90
	private IList<ContentCatalogDataEntry> m_Entries; //Field offset: 0x98
	[FormerlySerializedAs("m_providerIds")]
	[SerializeField]
	internal string[] m_ProviderIds; //Field offset: 0xA0
	[FormerlySerializedAs("m_internalIds")]
	[SerializeField]
	internal string[] m_InternalIds; //Field offset: 0xA8
	[FormerlySerializedAs("m_keyDataString")]
	[SerializeField]
	internal string m_KeyDataString; //Field offset: 0xB0
	[FormerlySerializedAs("m_bucketDataString")]
	[SerializeField]
	internal string m_BucketDataString; //Field offset: 0xB8
	[FormerlySerializedAs("m_entryDataString")]
	[SerializeField]
	internal string m_EntryDataString; //Field offset: 0xC0
	[FormerlySerializedAs("m_extraDataString")]
	[SerializeField]
	internal string m_ExtraDataString; //Field offset: 0xC8
	[SerializeField]
	internal SerializedType[] m_resourceTypes; //Field offset: 0xD0
	[SerializeField]
	private string[] m_InternalIdPrefixes; //Field offset: 0xD8

	public string BuildResultHash
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public ObjectInitializationData InstanceProviderData
	{
		 get { } //Length: 27
		 set { } //Length: 34
	}

	public string[] InternalIds
	{
		 get { } //Length: 8
	}

	public string ProviderId
	{
		 get { } //Length: 5
		internal set { } //Length: 13
	}

	public string[] ProviderIds
	{
		 get { } //Length: 8
	}

	public List<ObjectInitializationData> ResourceProviderData
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public ObjectInitializationData SceneProviderData
	{
		 get { } //Length: 30
		 set { } //Length: 37
	}

	private static ContentCatalogData() { }

	public ContentCatalogData() { }

	public ContentCatalogData(string id) { }

	internal void CleanData() { }

	internal ResourceLocationMap CreateCustomLocator(string overrideId = "", string providerSuffix = null) { }

	public ResourceLocationMap CreateLocator(string providerSuffix = null) { }

	internal static string ExpandInternalId(string[] internalIdPrefixes, string v) { }

	public string get_BuildResultHash() { }

	public ObjectInitializationData get_InstanceProviderData() { }

	public string[] get_InternalIds() { }

	public string get_ProviderId() { }

	public string[] get_ProviderIds() { }

	public List<ObjectInitializationData> get_ResourceProviderData() { }

	public ObjectInitializationData get_SceneProviderData() { }

	internal IList<ContentCatalogDataEntry> GetData() { }

	internal static ContentCatalogData LoadFromFile(string path, int cacheSize = 1024) { }

	internal void SaveToFile(string path) { }

	public void set_BuildResultHash(string value) { }

	public void set_InstanceProviderData(ObjectInitializationData value) { }

	internal void set_ProviderId(string value) { }

	public void set_ResourceProviderData(List<ObjectInitializationData> value) { }

	public void set_SceneProviderData(ObjectInitializationData value) { }

}
