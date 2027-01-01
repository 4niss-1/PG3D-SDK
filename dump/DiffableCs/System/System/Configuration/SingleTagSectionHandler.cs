namespace System.Configuration;

public class SingleTagSectionHandler : IConfigurationSectionHandler
{

	public SingleTagSectionHandler() { }

	public virtual object Create(object parent, object context, XmlNode section) { }

}
