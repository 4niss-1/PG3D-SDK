namespace System.Xml.Schema;

internal class LeafNode : SyntaxTreeNode
{
	private int pos; //Field offset: 0x10

	public override bool IsNullable
	{
		 get { } //Length: 3
	}

	public int Pos
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public LeafNode(int pos) { }

	public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	public override bool get_IsNullable() { }

	public int get_Pos() { }

	public void set_Pos(int value) { }

}
