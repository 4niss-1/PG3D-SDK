namespace System.Xml;

public class XmlNodeReader : XmlReader, IXmlNamespaceResolver
{
	private XmlNodeReaderNavigator readerNav; //Field offset: 0x10
	private XmlNodeType nodeType; //Field offset: 0x18
	private int curDepth; //Field offset: 0x1C
	private ReadState readState; //Field offset: 0x20
	private bool fEOF; //Field offset: 0x24
	private bool bResolveEntity; //Field offset: 0x25
	private bool bStartFromDocument; //Field offset: 0x26
	private bool bInReadBinary; //Field offset: 0x27
	private ReadContentAsBinaryHelper readBinaryHelper; //Field offset: 0x28

	public override int AttributeCount
	{
		 get { } //Length: 48
	}

	public override string BaseURI
	{
		 get { } //Length: 51
	}

	public override bool CanResolveEntity
	{
		 get { } //Length: 3
	}

	public override int Depth
	{
		 get { } //Length: 4
	}

	internal override IDtdInfo DtdInfo
	{
		 get { } //Length: 36
	}

	public override bool EOF
	{
		 get { } //Length: 14
	}

	public override bool HasAttributes
	{
		 get { } //Length: 33
	}

	public override bool IsDefault
	{
		 get { } //Length: 214
	}

	public override bool IsEmptyElement
	{
		 get { } //Length: 42
	}

	public override string LocalName
	{
		 get { } //Length: 92
	}

	public override string Name
	{
		 get { } //Length: 57
	}

	public override string NamespaceURI
	{
		 get { } //Length: 79
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 27
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 13
	}

	public override string Prefix
	{
		 get { } //Length: 79
	}

	public override ReadState ReadState
	{
		 get { } //Length: 4
	}

	public override IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 64
	}

	public override string Value
	{
		 get { } //Length: 57
	}

	public override string XmlLang
	{
		 get { } //Length: 79
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 64
	}

	public XmlNodeReader(XmlNode node) { }

	public override void Close() { }

	private void FinishReadBinary() { }

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override bool get_CanResolveEntity() { }

	public override int get_Depth() { }

	internal override IDtdInfo get_DtdInfo() { }

	public override bool get_EOF() { }

	public override bool get_HasAttributes() { }

	public override bool get_IsDefault() { }

	public override bool get_IsEmptyElement() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Prefix() { }

	public override ReadState get_ReadState() { }

	public override IXmlSchemaInfo get_SchemaInfo() { }

	public override string get_Value() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(string name, string namespaceURI) { }

	public override string GetAttribute(string name) { }

	public override string GetAttribute(int attributeIndex) { }

	internal bool IsInReadingStates() { }

	public override string LookupNamespace(string prefix) { }

	public override bool MoveToAttribute(string name) { }

	public override void MoveToAttribute(int attributeIndex) { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	private bool Read(bool fSkipChildren) { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	private bool ReadAtZeroLevel(bool fSkipChildren) { }

	private bool ReadForward(bool fSkipChildren) { }

	private bool ReadNextNode(bool fSkipChildren) { }

	public override string ReadString() { }

	private void ReSetReadingMarks() { }

	public override void ResolveEntity() { }

	private void SetEndOfFile() { }

	public override void Skip() { }

	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

}
