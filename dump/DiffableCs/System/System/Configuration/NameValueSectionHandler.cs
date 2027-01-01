namespace System.Configuration;

public class NameValueSectionHandler : IConfigurationSectionHandler
{

	protected virtual string KeyAttributeName
	{
		 get { } //Length: 44
	}

	protected virtual string ValueAttributeName
	{
		 get { } //Length: 44
	}

	public NameValueSectionHandler() { }

	public object Create(object parent, object context, XmlNode section) { }

	protected virtual string get_KeyAttributeName() { }

	protected virtual string get_ValueAttributeName() { }

}
