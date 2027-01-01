namespace System.Xml.Schema;

internal sealed class SequenceNode : InteriorNode
{
	private struct SequenceConstructPosContext
	{
		public SequenceNode this_; //Field offset: 0x0
		public BitSet firstpos; //Field offset: 0x8
		public BitSet lastpos; //Field offset: 0x10
		public BitSet lastposLeft; //Field offset: 0x18
		public BitSet firstposRight; //Field offset: 0x20

		public SequenceConstructPosContext(SequenceNode node, BitSet firstpos, BitSet lastpos) { }

	}


	public override bool IsNullable
	{
		 get { } //Length: 413
	}

	public SequenceNode() { }

	public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	public override bool get_IsNullable() { }

}
