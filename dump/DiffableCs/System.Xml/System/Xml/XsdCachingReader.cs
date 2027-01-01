namespace System.Xml;

[DefaultMember("Item")]
internal class XsdCachingReader : XmlReader, IXmlLineInfo
{
	private enum CachingReaderState
	{
		None = 0,
		Init = 1,
		Record = 2,
		Replay = 3,
		ReaderClosed = 4,
		Error = 5,
	}

	private XmlReader coreReader; //Field offset: 0x10
	private XmlNameTable coreReaderNameTable; //Field offset: 0x18
	private ValidatingReaderNodeData[] contentEvents; //Field offset: 0x20
	private ValidatingReaderNodeData[] attributeEvents; //Field offset: 0x28
	private ValidatingReaderNodeData cachedNode; //Field offset: 0x30
	private CachingReaderState cacheState; //Field offset: 0x38
	private int contentIndex; //Field offset: 0x3C
	private int attributeCount; //Field offset: 0x40
	private bool returnOriginalStringValues; //Field offset: 0x44
	private CachingEventHandler cacheHandler; //Field offset: 0x48
	private int currentAttrIndex; //Field offset: 0x50
	private int currentContentIndex; //Field offset: 0x54
	private bool readAhead; //Field offset: 0x58
	private IXmlLineInfo lineInfo; //Field offset: 0x60
	private ValidatingReaderNodeData textNode; //Field offset: 0x68

	public override int AttributeCount
	{
		 get { } //Length: 4
	}

	public override string BaseURI
	{
		 get { } //Length: 42
	}

	public override int Depth
	{
		 get { } //Length: 26
	}

	public override bool EOF
	{
		 get { } //Length: 55
	}

	public override bool IsDefault
	{
		 get { } //Length: 3
	}

	public override bool IsEmptyElement
	{
		 get { } //Length: 3
	}

	public override string LocalName
	{
		 get { } //Length: 27
	}

	public override string Name
	{
		 get { } //Length: 37
	}

	public override string NamespaceURI
	{
		 get { } //Length: 27
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 5
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 26
	}

	public override string Prefix
	{
		 get { } //Length: 27
	}

	public override char QuoteChar
	{
		 get { } //Length: 42
	}

	public override ReadState ReadState
	{
		 get { } //Length: 42
	}

	public override XmlReaderSettings Settings
	{
		 get { } //Length: 42
	}

	private int System.Xml.IXmlLineInfo.LineNumber
	{
		 get { } //Length: 26
	}

	private int System.Xml.IXmlLineInfo.LinePosition
	{
		 get { } //Length: 26
	}

	public override string Value
	{
		 get { } //Length: 42
	}

	public override string XmlLang
	{
		 get { } //Length: 42
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 42
	}

	internal XsdCachingReader(XmlReader reader, IXmlLineInfo lineInfo, CachingEventHandler handlerMethod) { }

	private ValidatingReaderNodeData AddAttribute(int attIndex) { }

	private ValidatingReaderNodeData AddContent(XmlNodeType nodeType) { }

	private void ClearAttributesInfo() { }

	public override void Close() { }

	private ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth) { }

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override int get_Depth() { }

	public override bool get_EOF() { }

	public override bool get_IsDefault() { }

	public override bool get_IsEmptyElement() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Prefix() { }

	public override char get_QuoteChar() { }

	public override ReadState get_ReadState() { }

	public override XmlReaderSettings get_Settings() { }

	public override string get_Value() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(int i) { }

	public override string GetAttribute(string name, string namespaceURI) { }

	public override string GetAttribute(string name) { }

	private int GetAttributeIndexWithoutPrefix(string name) { }

	private int GetAttributeIndexWithPrefix(string name) { }

	internal XmlReader GetCoreReader() { }

	internal IXmlLineInfo GetLineInfo() { }

	private void Init() { }

	public override string LookupNamespace(string prefix) { }

	public override void MoveToAttribute(int i) { }

	public override bool MoveToAttribute(string name) { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	private void RecordAttributes() { }

	internal void RecordEndElementNode() { }

	internal ValidatingReaderNodeData RecordTextNode(string textValue, string originalStringValue, int depth, int lineNo, int linePos) { }

	internal void Reset(XmlReader reader) { }

	public override void ResolveEntity() { }

	internal void SetToReplayMode() { }

	public override void Skip() { }

	internal void SwitchTextNodeAndEndElement(string textValue, string originalStringValue) { }

	private int System.Xml.IXmlLineInfo.get_LineNumber() { }

	private int System.Xml.IXmlLineInfo.get_LinePosition() { }

	private bool System.Xml.IXmlLineInfo.HasLineInfo() { }

}
