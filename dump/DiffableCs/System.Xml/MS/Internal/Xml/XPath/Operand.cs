namespace MS.Internal.Xml.XPath;

internal class Operand : AstNode
{
	private XPathResultType _type; //Field offset: 0x10
	private object _val; //Field offset: 0x18

	public override XPathResultType ReturnType
	{
		 get { } //Length: 4
	}

	public override AstType Type
	{
		 get { } //Length: 6
	}

	public Operand(string val) { }

	public Operand(double val) { }

	public override XPathResultType get_ReturnType() { }

	public override AstType get_Type() { }

}
