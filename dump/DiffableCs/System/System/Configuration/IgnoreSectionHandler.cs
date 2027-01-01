namespace System.Configuration;

public class IgnoreSectionHandler : IConfigurationSectionHandler
{

	public IgnoreSectionHandler() { }

	public virtual object Create(object parent, object configContext, XmlNode section) { }

}
