namespace System.Xml;

public class XmlCDataSection : XmlCharacterData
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

	protected internal XmlCDataSection(string data, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	internal override bool get_IsText() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public override XmlNode get_ParentNode() { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}
