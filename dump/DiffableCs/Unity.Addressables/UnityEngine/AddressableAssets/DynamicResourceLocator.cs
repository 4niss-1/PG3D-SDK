namespace UnityEngine.AddressableAssets;

internal class DynamicResourceLocator : IResourceLocator
{
	private AddressablesImpl m_Addressables; //Field offset: 0x10
	private string m_AtlasSpriteProviderId; //Field offset: 0x18

	public IEnumerable<IResourceLocation> AllLocations
	{
		 get { } //Length: 50
	}

	private string AtlasSpriteProviderId
	{
		 get { } //Length: 589
	}

	public virtual IEnumerable<object> Keys
	{
		 get { } //Length: 50
	}

	public string LocatorId
	{
		 get { } //Length: 44
	}

	public DynamicResourceLocator(AddressablesImpl addr) { }

	internal void CreateDynamicLocations(Type type, IList<IResourceLocation> locations, string locName, string subKey, IResourceLocation mainLoc) { }

	public IEnumerable<IResourceLocation> get_AllLocations() { }

	private string get_AtlasSpriteProviderId() { }

	public virtual IEnumerable<object> get_Keys() { }

	public string get_LocatorId() { }

	public bool Locate(object key, Type type, out IList<IResourceLocation> locations) { }

}
