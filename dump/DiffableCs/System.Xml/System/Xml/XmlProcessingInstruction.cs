namespace System.Xml;

public class XmlProcessingInstruction : XmlLinkedNode
{
	private string target; //Field offset: 0x20
	private string data; //Field offset: 0x28

	public string Data
	{
		 set { } //Length: 218
	}

	public override string InnerText
	{
		 get { } //Length: 5
		 set { } //Length: 8
	}

	public override string LocalName
	{
		 get { } //Length: 20
	}

	public override string Name
	{
		 get { } //Length: 30
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 6
	}

	public override string Value
	{
		 get { } //Length: 5
		 set { } //Length: 8
	}

	protected internal XmlProcessingInstruction(string target, string data, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	public override string get_InnerText() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Value() { }

	public void set_Data(string value) { }

	public override void set_InnerText(string value) { }

	public override void set_Value(string value) { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}
