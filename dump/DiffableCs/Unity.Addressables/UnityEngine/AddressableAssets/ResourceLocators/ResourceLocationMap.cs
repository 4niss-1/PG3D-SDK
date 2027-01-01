namespace UnityEngine.AddressableAssets.ResourceLocators;

public class ResourceLocationMap : IResourceLocator
{
	[CompilerGenerated]
	private string <LocatorId>k__BackingField; //Field offset: 0x10
	private Dictionary<object, IList<IResourceLocation>> locations; //Field offset: 0x18

	public IEnumerable<object> Keys
	{
		 get { } //Length: 68
	}

	public Dictionary<object, IList<IResourceLocation>> Locations
	{
		 get { } //Length: 5
	}

	public string LocatorId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ResourceLocationMap(string id, int capacity = 0) { }

	public ResourceLocationMap(string id, IList<ResourceLocationData> locations) { }

	public void Add(object key, IResourceLocation location) { }

	public void Add(object key, IList<IResourceLocation> locations) { }

	public IEnumerable<object> get_Keys() { }

	public Dictionary<object, IList<IResourceLocation>> get_Locations() { }

	[CompilerGenerated]
	public string get_LocatorId() { }

	public bool Locate(object key, Type type, out IList<IResourceLocation> locations) { }

	[CompilerGenerated]
	private void set_LocatorId(string value) { }

}
