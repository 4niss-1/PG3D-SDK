namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
internal class XmlDocumentTypeWrapper : XmlNodeWrapper, IXmlDocumentType, IXmlNode
{
	private readonly XmlDocumentType _documentType; //Field offset: 0x28

	public string InternalSubset
	{
		 get { } //Length: 27
	}

	[Nullable(2)]
	public override string LocalName
	{
		[NullableContext(2)]
		 get { } //Length: 44
	}

	public string Name
	{
		 get { } //Length: 42
	}

	public string Public
	{
		 get { } //Length: 27
	}

	public string System
	{
		 get { } //Length: 27
	}

	public XmlDocumentTypeWrapper(XmlDocumentType documentType) { }

	public string get_InternalSubset() { }

	[NullableContext(2)]
	public override string get_LocalName() { }

	public string get_Name() { }

	public string get_Public() { }

	public string get_System() { }

}
