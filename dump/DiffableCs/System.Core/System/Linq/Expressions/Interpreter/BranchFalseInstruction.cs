namespace System.Linq.Expressions.Interpreter;

internal sealed class BranchFalseInstruction : OffsetInstruction
{
	private static Instruction[] s_cache; //Field offset: 0x0

	public override Instruction[] Cache
	{
		 get { } //Length: 142
	}

	public override int ConsumedStack
	{
		 get { } //Length: 6
	}

	public override string InstructionName
	{
		 get { } //Length: 44
	}

	public BranchFalseInstruction() { }

	public override Instruction[] get_Cache() { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int Run(InterpretedFrame frame) { }

}
