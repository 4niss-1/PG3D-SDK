namespace System.Xml;

[DefaultMember("ItemOf")]
public abstract class XmlNodeList : IEnumerable, IDisposable
{

	public abstract int Count
	{
		 get { } //Length: 0
	}

	public virtual XmlNode ItemOf
	{
		 get { } //Length: 20
	}

	protected XmlNodeList() { }

	public abstract int get_Count() { }

	public virtual XmlNode get_ItemOf(int i) { }

	public abstract IEnumerator GetEnumerator() { }

	public abstract XmlNode Item(int index) { }

	protected virtual void PrivateDisposeNodeList() { }

	private void System.IDisposable.Dispose() { }

}
