namespace System.Configuration;

public class DictionarySectionHandler : IConfigurationSectionHandler
{

	protected virtual string KeyAttributeName
	{
		 get { } //Length: 44
	}

	protected virtual string ValueAttributeName
	{
		 get { } //Length: 44
	}

	public DictionarySectionHandler() { }

	public virtual object Create(object parent, object context, XmlNode section) { }

	protected virtual string get_KeyAttributeName() { }

	protected virtual string get_ValueAttributeName() { }

}
