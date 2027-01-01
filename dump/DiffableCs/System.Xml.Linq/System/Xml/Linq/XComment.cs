namespace System.Xml.Linq;

public class XComment : XNode
{
	internal string value; //Field offset: 0x28

	public override XmlNodeType NodeType
	{
		 get { } //Length: 6
	}

	public string Value
	{
		 get { } //Length: 5
		 set { } //Length: 283
	}

	public XComment(string value) { }

	public XComment(XComment other) { }

	internal override XNode CloneNode() { }

	public override XmlNodeType get_NodeType() { }

	public string get_Value() { }

	public void set_Value(string value) { }

	public override void WriteTo(XmlWriter writer) { }

}
