namespace System.Xml.Linq;

public class XDocument : XContainer
{
	private XDeclaration _declaration; //Field offset: 0x30

	public XDeclaration Declaration
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 6
	}

	public XElement Root
	{
		 get { } //Length: 57
	}

	public XDocument() { }

	public XDocument(object[] content) { }

	public XDocument(XDocument other) { }

	internal override void AddAttribute(XAttribute a) { }

	internal override void AddAttributeSkipNotify(XAttribute a) { }

	internal override XNode CloneNode() { }

	public XDeclaration get_Declaration() { }

	public override XmlNodeType get_NodeType() { }

	public XElement get_Root() { }

	private T GetFirstNode() { }

	private static XDocument InitLoad(XmlReader reader, LoadOptions options) { }

	internal static bool IsWhitespace(string s) { }

	public static XDocument Load(string uri) { }

	public static XDocument Load(string uri, LoadOptions options) { }

	public static XDocument Load(XmlReader reader, LoadOptions options) { }

	public void Save(XmlWriter writer) { }

	public void Save(string fileName, SaveOptions options) { }

	public void Save(string fileName) { }

	public void set_Declaration(XDeclaration value) { }

	private void ValidateDocument(XNode previous, XmlNodeType allowBefore, XmlNodeType allowAfter) { }

	internal override void ValidateNode(XNode node, XNode previous) { }

	internal override void ValidateString(string s) { }

	public override void WriteTo(XmlWriter writer) { }

}
