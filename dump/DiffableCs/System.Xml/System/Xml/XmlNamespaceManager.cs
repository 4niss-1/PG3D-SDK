namespace System.Xml;

public class XmlNamespaceManager : IXmlNamespaceResolver, IEnumerable
{
	private struct NamespaceDeclaration
	{
		public string prefix; //Field offset: 0x0
		public string uri; //Field offset: 0x8
		public int scopeId; //Field offset: 0x10
		public int previousNsIndex; //Field offset: 0x14

		public void Set(string prefix, string uri, int scopeId, int previousNsIndex) { }

	}

	private NamespaceDeclaration[] nsdecls; //Field offset: 0x10
	private int lastDecl; //Field offset: 0x18
	private XmlNameTable nameTable; //Field offset: 0x20
	private int scopeId; //Field offset: 0x28
	private Dictionary<string, int> hashTable; //Field offset: 0x30
	private bool useHashtable; //Field offset: 0x38
	private string xml; //Field offset: 0x40
	private string xmlNs; //Field offset: 0x48

	public virtual string DefaultNamespace
	{
		 get { } //Length: 67
	}

	public virtual XmlNameTable NameTable
	{
		 get { } //Length: 5
	}

	internal XmlNamespaceManager() { }

	public XmlNamespaceManager(XmlNameTable nameTable) { }

	public virtual void AddNamespace(string prefix, string uri) { }

	public virtual string get_DefaultNamespace() { }

	public virtual XmlNameTable get_NameTable() { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	public virtual string LookupNamespace(string prefix) { }

	private int LookupNamespaceDecl(string prefix) { }

	public virtual string LookupPrefix(string uri) { }

	public virtual bool PopScope() { }

	public virtual void PushScope() { }

	public virtual void RemoveNamespace(string prefix, string uri) { }

}
