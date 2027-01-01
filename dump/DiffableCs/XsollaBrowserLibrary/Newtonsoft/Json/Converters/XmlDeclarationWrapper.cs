namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
internal class XmlDeclarationWrapper : XmlNodeWrapper, IXmlDeclaration, IXmlNode
{
	private readonly XmlDeclaration _declaration; //Field offset: 0x28

	public string Encoding
	{
		 get { } //Length: 27
	}

	public string Standalone
	{
		 get { } //Length: 27
	}

	public string Version
	{
		 get { } //Length: 27
	}

	public XmlDeclarationWrapper(XmlDeclaration declaration) { }

	public string get_Encoding() { }

	public string get_Standalone() { }

	public string get_Version() { }

}
