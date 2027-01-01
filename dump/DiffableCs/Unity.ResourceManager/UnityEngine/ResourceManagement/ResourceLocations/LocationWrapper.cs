namespace UnityEngine.ResourceManagement.ResourceLocations;

internal class LocationWrapper : IResourceLocation
{
	private IResourceLocation m_InternalLocation; //Field offset: 0x10

	public object Data
	{
		 get { } //Length: 73
	}

	public IList<IResourceLocation> Dependencies
	{
		 get { } //Length: 73
	}

	public int DependencyHashCode
	{
		 get { } //Length: 73
	}

	public bool HasDependencies
	{
		 get { } //Length: 73
	}

	public string InternalId
	{
		 get { } //Length: 70
	}

	public string PrimaryKey
	{
		 get { } //Length: 73
	}

	public string ProviderId
	{
		 get { } //Length: 73
	}

	public Type ResourceType
	{
		 get { } //Length: 73
	}

	public LocationWrapper(IResourceLocation location) { }

	public object get_Data() { }

	public IList<IResourceLocation> get_Dependencies() { }

	public int get_DependencyHashCode() { }

	public bool get_HasDependencies() { }

	public string get_InternalId() { }

	public string get_PrimaryKey() { }

	public string get_ProviderId() { }

	public Type get_ResourceType() { }

	public int Hash(Type resultType) { }

}
