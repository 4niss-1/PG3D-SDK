namespace System.Xml.Schema;

public class XmlSchemaSequence : XmlSchemaGroupBase
{
	private XmlSchemaObjectCollection items; //Field offset: 0x78

	internal override bool IsEmpty
	{
		 get { } //Length: 170
	}

	[XmlElement("element", typeof(XmlSchemaElement))]
	[XmlElement("choice", typeof(XmlSchemaChoice))]
	[XmlElement("sequence", typeof(XmlSchemaSequence))]
	[XmlElement("any", typeof(XmlSchemaAny))]
	[XmlElement("group", typeof(XmlSchemaGroupRef))]
	public override XmlSchemaObjectCollection Items
	{
		 get { } //Length: 5
	}

	public XmlSchemaSequence() { }

	internal override bool get_IsEmpty() { }

	public override XmlSchemaObjectCollection get_Items() { }

	internal override void SetItems(XmlSchemaObjectCollection newItems) { }

}
