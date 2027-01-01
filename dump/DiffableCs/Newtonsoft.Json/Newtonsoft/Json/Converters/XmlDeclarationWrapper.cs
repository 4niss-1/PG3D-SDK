namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
internal class XmlDeclarationWrapper : XmlNodeWrapper, IXmlDeclaration, IXmlNode
{
	[Nullable(1)]
	private readonly XmlDeclaration _declaration; //Field offset: 0x28

	public string Encoding
	{
		 get { } //Length: 27
		 set { } //Length: 30
	}

	public string Standalone
	{
		 get { } //Length: 27
		 set { } //Length: 30
	}

	public string Version
	{
		 get { } //Length: 27
	}

	[NullableContext(1)]
	public XmlDeclarationWrapper(XmlDeclaration declaration) { }

	public string get_Encoding() { }

	public string get_Standalone() { }

	public string get_Version() { }

	public void set_Encoding(string value) { }

	public void set_Standalone(string value) { }

}
