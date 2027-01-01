namespace System.Configuration;

[DebuggerDisplay("Count = {Count}")]
public abstract class ConfigurationElementCollection : ConfigurationElement
{

	public virtual ConfigurationElementCollectionType CollectionType
	{
		 get { } //Length: 44
	}

	protected virtual string ElementName
	{
		 get { } //Length: 44
	}

	protected virtual bool ThrowOnDuplicate
	{
		 get { } //Length: 44
	}

	protected abstract ConfigurationElement CreateNewElement() { }

	public virtual ConfigurationElementCollectionType get_CollectionType() { }

	protected virtual string get_ElementName() { }

	protected virtual bool get_ThrowOnDuplicate() { }

	protected abstract object GetElementKey(ConfigurationElement element) { }

}
