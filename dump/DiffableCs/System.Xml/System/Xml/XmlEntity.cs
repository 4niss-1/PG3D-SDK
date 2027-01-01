namespace System.Xml;

public class XmlEntity : XmlNode
{
	private string publicId; //Field offset: 0x18
	private string systemId; //Field offset: 0x20
	private string notationName; //Field offset: 0x28
	private string name; //Field offset: 0x30
	private string unparsedReplacementStr; //Field offset: 0x38
	private string baseURI; //Field offset: 0x40
	private XmlLinkedNode lastChild; //Field offset: 0x48
	private bool childrenFoliating; //Field offset: 0x50

	public override string BaseURI
	{
		 get { } //Length: 5
	}

	public override string InnerText
	{
		 get { } //Length: 7
		 set { } //Length: 95
	}

	public override string InnerXml
	{
		 set { } //Length: 95
	}

	internal override bool IsContainer
	{
		 get { } //Length: 3
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	internal override XmlLinkedNode LastNode
	{
		 get { } //Length: 251
		 set { } //Length: 13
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

	public string SystemId
	{
		 get { } //Length: 5
	}

	internal XmlEntity(string name, string strdata, string publicId, string systemId, string notationName, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	public override string get_BaseURI() { }

	public override string get_InnerText() { }

	internal override bool get_IsContainer() { }

	public override bool get_IsReadOnly() { }

	internal override XmlLinkedNode get_LastNode() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public string get_SystemId() { }

	internal override bool IsValidChildType(XmlNodeType type) { }

	public override void set_InnerText(string value) { }

	public override void set_InnerXml(string value) { }

	internal override void set_LastNode(XmlLinkedNode value) { }

	internal void SetBaseURI(string inBaseURI) { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}
