namespace System.Xml;

[DefaultMember("Item")]
internal class XmlAsyncCheckReader : XmlReader
{
	private readonly XmlReader coreReader; //Field offset: 0x10
	private Task lastTask; //Field offset: 0x18

	public override int AttributeCount
	{
		 get { } //Length: 55
	}

	public override string BaseURI
	{
		 get { } //Length: 55
	}

	public override bool CanReadValueChunk
	{
		 get { } //Length: 55
	}

	public override bool CanResolveEntity
	{
		 get { } //Length: 55
	}

	internal XmlReader CoreReader
	{
		 get { } //Length: 5
	}

	public override int Depth
	{
		 get { } //Length: 55
	}

	internal override IDtdInfo DtdInfo
	{
		 get { } //Length: 55
	}

	public override bool EOF
	{
		 get { } //Length: 55
	}

	public override bool HasAttributes
	{
		 get { } //Length: 55
	}

	public override bool IsDefault
	{
		 get { } //Length: 55
	}

	public override bool IsEmptyElement
	{
		 get { } //Length: 55
	}

	public override string LocalName
	{
		 get { } //Length: 55
	}

	public override string Name
	{
		 get { } //Length: 55
	}

	internal override XmlNamespaceManager NamespaceManager
	{
		 get { } //Length: 55
	}

	public override string NamespaceURI
	{
		 get { } //Length: 55
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 55
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 55
	}

	public override string Prefix
	{
		 get { } //Length: 55
	}

	public override char QuoteChar
	{
		 get { } //Length: 55
	}

	public override ReadState ReadState
	{
		 get { } //Length: 55
	}

	public override IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 55
	}

	public override XmlReaderSettings Settings
	{
		 get { } //Length: 249
	}

	public override string Value
	{
		 get { } //Length: 55
	}

	public override Type ValueType
	{
		 get { } //Length: 55
	}

	public override string XmlLang
	{
		 get { } //Length: 55
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 55
	}

	public XmlAsyncCheckReader(XmlReader reader) { }

	private void CheckAsync() { }

	public override void Close() { }

	public static XmlAsyncCheckReader CreateAsyncCheckWrapper(XmlReader reader) { }

	protected override void Dispose(bool disposing) { }

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override bool get_CanReadValueChunk() { }

	public override bool get_CanResolveEntity() { }

	internal XmlReader get_CoreReader() { }

	public override int get_Depth() { }

	internal override IDtdInfo get_DtdInfo() { }

	public override bool get_EOF() { }

	public override bool get_HasAttributes() { }

	public override bool get_IsDefault() { }

	public override bool get_IsEmptyElement() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	internal override XmlNamespaceManager get_NamespaceManager() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Prefix() { }

	public override char get_QuoteChar() { }

	public override ReadState get_ReadState() { }

	public override IXmlSchemaInfo get_SchemaInfo() { }

	public override XmlReaderSettings get_Settings() { }

	public override string get_Value() { }

	public override Type get_ValueType() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(string name, string namespaceURI) { }

	public override string GetAttribute(int i) { }

	public override string GetAttribute(string name) { }

	public override bool IsStartElement(string localname, string ns) { }

	public override string LookupNamespace(string prefix) { }

	public override void MoveToAttribute(int i) { }

	public override bool MoveToAttribute(string name) { }

	public override XmlNodeType MoveToContent() { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	public override string ReadElementString() { }

	public override void ReadEndElement() { }

	public override string ReadInnerXml() { }

	public override void ReadStartElement() { }

	public override string ReadString() { }

	public override int ReadValueChunk(char[] buffer, int index, int count) { }

	public override void ResolveEntity() { }

	public override void Skip() { }

}
