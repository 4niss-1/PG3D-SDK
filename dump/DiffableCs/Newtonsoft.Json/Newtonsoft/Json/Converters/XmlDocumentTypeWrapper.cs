namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
internal class XmlDocumentTypeWrapper : XmlNodeWrapper, IXmlDocumentType, IXmlNode
{
	[Nullable(1)]
	private readonly XmlDocumentType _documentType; //Field offset: 0x28

	public string InternalSubset
	{
		 get { } //Length: 27
	}

	public override string LocalName
	{
		 get { } //Length: 44
	}

	[Nullable(1)]
	public string Name
	{
		[NullableContext(1)]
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

	[NullableContext(1)]
	public XmlDocumentTypeWrapper(XmlDocumentType documentType) { }

	public string get_InternalSubset() { }

	public override string get_LocalName() { }

	[NullableContext(1)]
	public string get_Name() { }

	public string get_Public() { }

	public string get_System() { }

}
