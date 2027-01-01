namespace System.Xml;

public class XmlElement : XmlLinkedNode
{
	private XmlName name; //Field offset: 0x20
	private XmlAttributeCollection attributes; //Field offset: 0x28
	private XmlLinkedNode lastChild; //Field offset: 0x30

	public override XmlAttributeCollection Attributes
	{
		 get { } //Length: 292
	}

	public virtual bool HasAttributes
	{
		 get { } //Length: 51
	}

	public override string InnerText
	{
		 get { } //Length: 7
		 set { } //Length: 232
	}

	public override string InnerXml
	{
		 set { } //Length: 483
	}

	internal override bool IsContainer
	{
		 get { } //Length: 3
	}

	public bool IsEmpty
	{
		 get { } //Length: 8
		 set { } //Length: 85
	}

	internal override XmlLinkedNode LastNode
	{
		 get { } //Length: 14
		 set { } //Length: 13
	}

	public override string LocalName
	{
		 get { } //Length: 27
	}

	public override string Name
	{
		 get { } //Length: 29
	}

	public override string NamespaceURI
	{
		 get { } //Length: 27
	}

	public override XmlNode NextSibling
	{
		 get { } //Length: 62
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 6
	}

	public override XmlDocument OwnerDocument
	{
		 get { } //Length: 27
	}

	public override XmlNode ParentNode
	{
		 get { } //Length: 5
	}

	public override string Prefix
	{
		 get { } //Length: 27
		 set { } //Length: 209
	}

	public override IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 5
	}

	internal XmlName XmlName
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	internal XmlElement(XmlName name, bool empty, XmlDocument doc) { }

	protected internal XmlElement(string prefix, string localName, string namespaceURI, XmlDocument doc) { }

	internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	public override XmlAttributeCollection get_Attributes() { }

	public virtual bool get_HasAttributes() { }

	public override string get_InnerText() { }

	internal override bool get_IsContainer() { }

	public bool get_IsEmpty() { }

	internal override XmlLinkedNode get_LastNode() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override string get_NamespaceURI() { }

	public override XmlNode get_NextSibling() { }

	public override XmlNodeType get_NodeType() { }

	public override XmlDocument get_OwnerDocument() { }

	public override XmlNode get_ParentNode() { }

	public override string get_Prefix() { }

	public override IXmlSchemaInfo get_SchemaInfo() { }

	internal XmlName get_XmlName() { }

	public virtual string GetAttribute(string localName, string namespaceURI) { }

	public virtual string GetAttribute(string name) { }

	public virtual XmlAttribute GetAttributeNode(string localName, string namespaceURI) { }

	public virtual XmlAttribute GetAttributeNode(string name) { }

	public virtual bool HasAttribute(string name) { }

	internal override bool IsValidChildType(XmlNodeType type) { }

	public override void RemoveAll() { }

	public virtual void RemoveAllAttributes() { }

	internal void RemoveAllChildren() { }

	public override void set_InnerText(string value) { }

	public override void set_InnerXml(string value) { }

	public void set_IsEmpty(bool value) { }

	internal override void set_LastNode(XmlLinkedNode value) { }

	public override void set_Prefix(string value) { }

	internal void set_XmlName(XmlName value) { }

	public virtual string SetAttribute(string localName, string namespaceURI, string value) { }

	public virtual void SetAttribute(string name, string value) { }

	public virtual XmlAttribute SetAttributeNode(XmlAttribute newAttr) { }

	public virtual XmlAttribute SetAttributeNode(string localName, string namespaceURI) { }

	internal override void SetParent(XmlNode node) { }

	public override void WriteContentTo(XmlWriter w) { }

	private static void WriteElementTo(XmlWriter writer, XmlElement e) { }

	private void WriteStartElement(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}
