namespace System.Xml;

internal sealed class XmlValidatingReaderImpl : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
{
	private enum ParsingFunction
	{
		Read = 0,
		Init = 1,
		ParseDtdFromContext = 2,
		ResolveEntityInternally = 3,
		InReadBinaryContent = 4,
		ReaderClosed = 5,
		Error = 6,
		None = 7,
	}

	internal class ValidationEventHandling : IValidationEventHandling
	{
		private XmlValidatingReaderImpl reader; //Field offset: 0x10
		private ValidationEventHandler eventHandler; //Field offset: 0x18

		private object System.Xml.IValidationEventHandling.EventHandler
		{
			 get { } //Length: 5
		}

		internal ValidationEventHandling(XmlValidatingReaderImpl reader) { }

		internal void AddHandler(ValidationEventHandler handler) { }

		private object System.Xml.IValidationEventHandling.get_EventHandler() { }

		private void System.Xml.IValidationEventHandling.SendEvent(Exception exception, XmlSeverityType severity) { }

	}

	private static XmlResolver s_tempResolver; //Field offset: 0x0
	private XmlReader coreReader; //Field offset: 0x10
	private XmlTextReaderImpl coreReaderImpl; //Field offset: 0x18
	private IXmlNamespaceResolver coreReaderNSResolver; //Field offset: 0x20
	private ValidationType validationType; //Field offset: 0x28
	private BaseValidator validator; //Field offset: 0x30
	private XmlSchemaCollection schemaCollection; //Field offset: 0x38
	private bool processIdentityConstraints; //Field offset: 0x40
	private ParsingFunction parsingFunction; //Field offset: 0x44
	private ValidationEventHandling eventHandling; //Field offset: 0x48
	private XmlParserContext parserContext; //Field offset: 0x50
	private ReadContentAsBinaryHelper readBinaryHelper; //Field offset: 0x58
	private XmlReader outerReader; //Field offset: 0x60

	public override int AttributeCount
	{
		 get { } //Length: 42
	}

	public override string BaseURI
	{
		 get { } //Length: 42
	}

	public override bool CanResolveEntity
	{
		 get { } //Length: 3
	}

	public override int Depth
	{
		 get { } //Length: 42
	}

	internal override IDtdInfo DtdInfo
	{
		 get { } //Length: 42
	}

	public override bool EOF
	{
		 get { } //Length: 42
	}

	public override bool IsDefault
	{
		 get { } //Length: 42
	}

	public override bool IsEmptyElement
	{
		 get { } //Length: 42
	}

	public int LineNumber
	{
		 get { } //Length: 152
	}

	public int LinePosition
	{
		 get { } //Length: 152
	}

	public override string LocalName
	{
		 get { } //Length: 42
	}

	public override string Name
	{
		 get { } //Length: 42
	}

	internal override XmlNamespaceManager NamespaceManager
	{
		 get { } //Length: 42
	}

	internal bool Namespaces
	{
		 get { } //Length: 30
	}

	public override string NamespaceURI
	{
		 get { } //Length: 42
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 42
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 42
	}

	public override string Prefix
	{
		 get { } //Length: 42
	}

	public override char QuoteChar
	{
		 get { } //Length: 42
	}

	public override ReadState ReadState
	{
		 get { } //Length: 55
	}

	internal XmlSchemaCollection Schemas
	{
		 get { } //Length: 5
	}

	internal object SchemaTypeObject
	{
		 set { } //Length: 30
	}

	public override XmlReaderSettings Settings
	{
		 get { } //Length: 204
	}

	internal bool StandAlone
	{
		 get { } //Length: 30
	}

	internal object TypedValueObject
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	internal ValidationType ValidationType
	{
		 get { } //Length: 4
	}

	internal BaseValidator Validator
	{
		 get { } //Length: 5
		 set { } //Length: 13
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

	internal XmlValidatingReaderImpl(XmlReader reader, ValidationEventHandler settingsEventHandler, bool processIdentityConstraints) { }

	internal bool AddDefaultAttribute(SchemaAttDef attdef) { }

	public override void Close() { }

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override bool get_CanResolveEntity() { }

	public override int get_Depth() { }

	internal override IDtdInfo get_DtdInfo() { }

	public override bool get_EOF() { }

	public override bool get_IsDefault() { }

	public override bool get_IsEmptyElement() { }

	public int get_LineNumber() { }

	public int get_LinePosition() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	internal override XmlNamespaceManager get_NamespaceManager() { }

	internal bool get_Namespaces() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Prefix() { }

	public override char get_QuoteChar() { }

	public override ReadState get_ReadState() { }

	internal XmlSchemaCollection get_Schemas() { }

	public override XmlReaderSettings get_Settings() { }

	internal bool get_StandAlone() { }

	internal object get_TypedValueObject() { }

	internal ValidationType get_ValidationType() { }

	internal BaseValidator get_Validator() { }

	public override string get_Value() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(string localName, string namespaceURI) { }

	public override string GetAttribute(string name) { }

	public override string GetAttribute(int i) { }

	internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	private XmlResolver GetResolver() { }

	public bool HasLineInfo() { }

	public override string LookupNamespace(string prefix) { }

	internal string LookupPrefix(string namespaceName) { }

	internal void MoveOffEntityReference() { }

	public override void MoveToAttribute(int i) { }

	public override bool MoveToAttribute(string name) { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	private void ParseDtdFromParserContext() { }

	private void ProcessCoreReaderEvent() { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	public override string ReadString() { }

	public override void ResolveEntity() { }

	private void ResolveEntityInternally() { }

	internal void set_SchemaTypeObject(object value) { }

	internal void set_TypedValueObject(object value) { }

	internal void set_Validator(BaseValidator value) { }

	private void SetupValidation(ValidationType valType) { }

	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	internal void ValidateDefaultAttributeOnUse(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader) { }

	private void ValidateDtd() { }

}
