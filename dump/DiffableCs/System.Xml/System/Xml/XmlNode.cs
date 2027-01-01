namespace System.Xml;

[DebuggerDisplay("{debuggerDisplayProxy}")]
[DefaultMember("Item")]
public abstract class XmlNode : ICloneable, IEnumerable
{
	internal XmlNode parentNode; //Field offset: 0x10

	public virtual XmlAttributeCollection Attributes
	{
		 get { } //Length: 3
	}

	public virtual string BaseURI
	{
		 get { } //Length: 257
	}

	public virtual XmlNodeList ChildNodes
	{
		 get { } //Length: 84
	}

	internal XmlDocument Document
	{
		 get { } //Length: 152
	}

	public virtual XmlNode FirstChild
	{
		 get { } //Length: 42
	}

	public virtual bool HasChildNodes
	{
		 get { } //Length: 34
	}

	public virtual string InnerText
	{
		 get { } //Length: 284
		 set { } //Length: 265
	}

	public virtual string InnerXml
	{
		 set { } //Length: 95
	}

	internal virtual bool IsContainer
	{
		 get { } //Length: 3
	}

	public virtual bool IsReadOnly
	{
		 get { } //Length: 219
	}

	internal virtual bool IsText
	{
		 get { } //Length: 3
	}

	public virtual XmlNode LastChild
	{
		 get { } //Length: 20
	}

	internal virtual XmlLinkedNode LastNode
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public abstract string LocalName
	{
		 get { } //Length: 0
	}

	public abstract string Name
	{
		 get { } //Length: 0
	}

	public virtual string NamespaceURI
	{
		 get { } //Length: 18
	}

	public virtual XmlNode NextSibling
	{
		 get { } //Length: 3
	}

	public abstract XmlNodeType NodeType
	{
		 get { } //Length: 0
	}

	public virtual XmlDocument OwnerDocument
	{
		 get { } //Length: 190
	}

	public virtual XmlNode ParentNode
	{
		 get { } //Length: 248
	}

	public virtual string Prefix
	{
		 get { } //Length: 18
		 set { } //Length: 3
	}

	public virtual XmlNode PreviousSibling
	{
		 get { } //Length: 3
	}

	public virtual IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 79
	}

	public virtual string Value
	{
		 get { } //Length: 3
		 set { } //Length: 212
	}

	internal virtual string XmlLang
	{
		 get { } //Length: 224
	}

	internal virtual XmlSpace XmlSpace
	{
		 get { } //Length: 378
	}

	internal XmlNode() { }

	internal XmlNode(XmlDocument doc) { }

	internal virtual void AfterEvent(XmlNodeChangedEventArgs args) { }

	internal bool AncestorNode(XmlNode node) { }

	public virtual XmlNode AppendChild(XmlNode newChild) { }

	internal virtual XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	private void AppendChildText(StringBuilder builder) { }

	internal virtual void BeforeEvent(XmlNodeChangedEventArgs args) { }

	internal virtual bool CanInsertAfter(XmlNode newChild, XmlNode refChild) { }

	internal virtual bool CanInsertBefore(XmlNode newChild, XmlNode refChild) { }

	public abstract XmlNode CloneNode(bool deep) { }

	internal virtual void CopyChildren(XmlDocument doc, XmlNode container, bool deep) { }

	internal virtual XmlNode FindChild(XmlNodeType type) { }

	public virtual XmlAttributeCollection get_Attributes() { }

	public virtual string get_BaseURI() { }

	public virtual XmlNodeList get_ChildNodes() { }

	internal XmlDocument get_Document() { }

	public virtual XmlNode get_FirstChild() { }

	public virtual bool get_HasChildNodes() { }

	public virtual string get_InnerText() { }

	internal virtual bool get_IsContainer() { }

	public virtual bool get_IsReadOnly() { }

	internal virtual bool get_IsText() { }

	public virtual XmlNode get_LastChild() { }

	internal virtual XmlLinkedNode get_LastNode() { }

	public abstract string get_LocalName() { }

	public abstract string get_Name() { }

	public virtual string get_NamespaceURI() { }

	public virtual XmlNode get_NextSibling() { }

	public abstract XmlNodeType get_NodeType() { }

	public virtual XmlDocument get_OwnerDocument() { }

	public virtual XmlNode get_ParentNode() { }

	public virtual string get_Prefix() { }

	public virtual XmlNode get_PreviousSibling() { }

	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	public virtual string get_Value() { }

	internal virtual string get_XmlLang() { }

	internal virtual XmlSpace get_XmlSpace() { }

	public IEnumerator GetEnumerator() { }

	internal virtual XmlNodeChangedEventArgs GetEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action) { }

	public virtual string GetPrefixOfNamespace(string namespaceURI) { }

	internal string GetPrefixOfNamespaceStrict(string namespaceURI) { }

	internal static bool HasReadOnlyParent(XmlNode n) { }

	public virtual XmlNode InsertAfter(XmlNode newChild, XmlNode refChild) { }

	public virtual XmlNode InsertBefore(XmlNode newChild, XmlNode refChild) { }

	internal virtual bool IsValidChildType(XmlNodeType type) { }

	internal static void NestTextNodes(XmlNode prevNode, XmlNode nextNode) { }

	public virtual XmlNode PrependChild(XmlNode newChild) { }

	public virtual void RemoveAll() { }

	public virtual XmlNode RemoveChild(XmlNode oldChild) { }

	public virtual void set_InnerText(string value) { }

	public virtual void set_InnerXml(string value) { }

	internal virtual void set_LastNode(XmlLinkedNode value) { }

	public virtual void set_Prefix(string value) { }

	public virtual void set_Value(string value) { }

	internal virtual void SetParent(XmlNode node) { }

	internal virtual void SetParentForLoad(XmlNode node) { }

	internal static void SplitName(string name, out string prefix, out string localName) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private object System.ICloneable.Clone() { }

	internal static void UnnestTextNodes(XmlNode prevNode, XmlNode nextNode) { }

	public abstract void WriteContentTo(XmlWriter w) { }

	public abstract void WriteTo(XmlWriter w) { }

}
