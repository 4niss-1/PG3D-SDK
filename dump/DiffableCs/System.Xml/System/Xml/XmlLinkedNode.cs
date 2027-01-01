namespace System.Xml;

public abstract class XmlLinkedNode : XmlNode
{
	internal XmlLinkedNode next; //Field offset: 0x18

	public override XmlNode NextSibling
	{
		 get { } //Length: 93
	}

	public override XmlNode PreviousSibling
	{
		 get { } //Length: 130
	}

	internal XmlLinkedNode(XmlDocument doc) { }

	public override XmlNode get_NextSibling() { }

	public override XmlNode get_PreviousSibling() { }

}
