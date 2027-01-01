namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
internal class XDocumentWrapper : XContainerWrapper, IXmlDocument, IXmlNode
{

	public override List<IXmlNode> ChildNodes
	{
		 get { } //Length: 405
	}

	private XDocument Document
	{
		 get { } //Length: 107
	}

	[Nullable(2)]
	public IXmlElement DocumentElement
	{
		[NullableContext(2)]
		 get { } //Length: 248
	}

	protected override bool HasChildNodes
	{
		 get { } //Length: 155
	}

	public XDocumentWrapper(XDocument document) { }

	public override IXmlNode AppendChild(IXmlNode newChild) { }

	public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value) { }

	public IXmlNode CreateAttribute(string name, string value) { }

	public IXmlNode CreateCDataSection(string data) { }

	public IXmlNode CreateComment(string text) { }

	public IXmlElement CreateElement(string qualifiedName, string namespaceUri) { }

	public IXmlElement CreateElement(string elementName) { }

	public IXmlNode CreateProcessingInstruction(string target, string data) { }

	public IXmlNode CreateSignificantWhitespace(string text) { }

	public IXmlNode CreateTextNode(string text) { }

	public IXmlNode CreateWhitespace(string text) { }

	[NullableContext(2)]
	public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone) { }

	[NullableContext(2)]
	public IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	public override List<IXmlNode> get_ChildNodes() { }

	private XDocument get_Document() { }

	[NullableContext(2)]
	public IXmlElement get_DocumentElement() { }

	protected override bool get_HasChildNodes() { }

}
