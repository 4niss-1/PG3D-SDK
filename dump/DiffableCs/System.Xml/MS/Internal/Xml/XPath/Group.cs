namespace MS.Internal.Xml.XPath;

internal class Group : AstNode
{
	private AstNode _groupNode; //Field offset: 0x10

	public override XPathResultType ReturnType
	{
		 get { } //Length: 6
	}

	public override AstType Type
	{
		 get { } //Length: 6
	}

	public Group(AstNode groupNode) { }

	public override XPathResultType get_ReturnType() { }

	public override AstType get_Type() { }

}
