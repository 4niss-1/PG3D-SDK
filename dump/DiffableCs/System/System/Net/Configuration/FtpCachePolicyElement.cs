namespace System.Net.Configuration;

public sealed class FtpCachePolicyElement : ConfigurationElement
{

	public RequestCacheLevel PolicyLevel
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	protected override ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public FtpCachePolicyElement() { }

	protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey) { }

	public RequestCacheLevel get_PolicyLevel() { }

	protected override ConfigurationPropertyCollection get_Properties() { }

	protected override void Reset(ConfigurationElement parentElement) { }

	public void set_PolicyLevel(RequestCacheLevel value) { }

}
