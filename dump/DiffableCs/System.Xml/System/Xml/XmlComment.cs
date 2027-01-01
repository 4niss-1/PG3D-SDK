namespace System.Xml;

public class XmlComment : XmlCharacterData
{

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

	protected internal XmlComment(string comment, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}
