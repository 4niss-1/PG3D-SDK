namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
internal class XDeclarationWrapper : XObjectWrapper, IXmlDeclaration, IXmlNode
{
	[CompilerGenerated]
	private readonly XDeclaration <Declaration>k__BackingField; //Field offset: 0x18

	internal XDeclaration Declaration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Encoding
	{
		 get { } //Length: 27
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 6
	}

	public string Standalone
	{
		 get { } //Length: 27
	}

	public string Version
	{
		 get { } //Length: 27
	}

	public XDeclarationWrapper(XDeclaration declaration) { }

	[CompilerGenerated]
	internal XDeclaration get_Declaration() { }

	public string get_Encoding() { }

	public override XmlNodeType get_NodeType() { }

	public string get_Standalone() { }

	public string get_Version() { }

}
