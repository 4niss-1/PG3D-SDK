namespace System.Xml;

internal abstract class XmlRawWriter : XmlWriter
{
	protected XmlRawWriterBase64Encoder base64Encoder; //Field offset: 0x18
	protected IXmlNamespaceResolver resolver; //Field offset: 0x20

	internal virtual IXmlNamespaceResolver NamespaceResolver
	{
		 set { } //Length: 13
	}

	internal virtual bool SupportsNamespaceDeclarationInChunks
	{
		 get { } //Length: 3
	}

	public override WriteState WriteState
	{
		 get { } //Length: 95
	}

	protected XmlRawWriter() { }

	internal virtual void Close(WriteState currentState) { }

	internal virtual bool get_SupportsNamespaceDeclarationInChunks() { }

	public override WriteState get_WriteState() { }

	public override string LookupPrefix(string ns) { }

	internal virtual void OnRootElement(ConformanceLevel conformanceLevel) { }

	internal virtual void set_NamespaceResolver(IXmlNamespaceResolver value) { }

	internal abstract void StartElementContent() { }

	public override void WriteAttributes(XmlReader reader, bool defattr) { }

	public override void WriteBase64(byte[] buffer, int index, int count) { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] buffer, int index, int count) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	internal virtual void WriteEndBase64() { }

	public override void WriteEndDocument() { }

	public override void WriteEndElement() { }

	internal abstract void WriteEndElement(string prefix, string localName, string ns) { }

	internal virtual void WriteEndNamespaceDeclaration() { }

	public override void WriteFullEndElement() { }

	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	internal abstract void WriteNamespaceDeclaration(string prefix, string ns) { }

	public override void WriteNode(XmlReader reader, bool defattr) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteRaw(string data) { }

	public override void WriteStartDocument() { }

	public override void WriteStartDocument(bool standalone) { }

	internal virtual void WriteStartNamespaceDeclaration(string prefix) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteValue(string value) { }

	public override void WriteWhitespace(string ws) { }

	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

	internal virtual void WriteXmlDeclaration(string xmldecl) { }

}
