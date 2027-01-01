namespace System.Xml;

public class XmlDocumentType : XmlLinkedNode
{
	private string name; //Field offset: 0x20
	private string publicId; //Field offset: 0x28
	private string systemId; //Field offset: 0x30
	private string internalSubset; //Field offset: 0x38
	private bool namespaces; //Field offset: 0x40
	private XmlNamedNodeMap entities; //Field offset: 0x48
	private XmlNamedNodeMap notations; //Field offset: 0x50
	private SchemaInfo schemaInfo; //Field offset: 0x58

	internal SchemaInfo DtdSchemaInfo
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public XmlNamedNodeMap Entities
	{
		 get { } //Length: 109
	}

	public string InternalSubset
	{
		 get { } //Length: 5
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public override string LocalName
	{
		 get { } //Length: 5
	}

	public override string Name
	{
		 get { } //Length: 5
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 6
	}

	public XmlNamedNodeMap Notations
	{
		 get { } //Length: 109
	}

	internal bool ParseWithNamespaces
	{
		 get { } //Length: 5
	}

	public string PublicId
	{
		 get { } //Length: 5
	}

	public string SystemId
	{
		 get { } //Length: 5
	}

	protected internal XmlDocumentType(string name, string publicId, string systemId, string internalSubset, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	internal SchemaInfo get_DtdSchemaInfo() { }

	public XmlNamedNodeMap get_Entities() { }

	public string get_InternalSubset() { }

	public override bool get_IsReadOnly() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public XmlNamedNodeMap get_Notations() { }

	internal bool get_ParseWithNamespaces() { }

	public string get_PublicId() { }

	public string get_SystemId() { }

	internal void set_DtdSchemaInfo(SchemaInfo value) { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}
