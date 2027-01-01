namespace System.Xml;

public class XmlText : XmlCharacterData
{

	internal override bool IsText
	{
		 get { } //Length: 3
	}

	public override string LocalName
	{
		 get { } //Length: 45
	}

	public override string Name
	{
		 get { } //Length: 45
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 6
	}

	public override XmlNode ParentNode
	{
		 get { } //Length: 147
	}

	public override string Value
	{
		 get { } //Length: 20
		 set { } //Length: 186
	}

	internal XmlText(string strData) { }

	protected internal XmlText(string strData, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	internal override bool get_IsText() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public override XmlNode get_ParentNode() { }

	public override string get_Value() { }

	public override void set_Value(string value) { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}
