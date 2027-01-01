namespace UnityEngine.AddressableAssets.ResourceLocators;

public interface IResourceLocator
{

	public IEnumerable<object> Keys
	{
		 get { } //Length: 0
	}

	public string LocatorId
	{
		 get { } //Length: 0
	}

	public IEnumerable<object> get_Keys() { }

	public string get_LocatorId() { }

	public bool Locate(object key, Type type, out IList<IResourceLocation> locations) { }

}
