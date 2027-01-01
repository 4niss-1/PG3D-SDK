namespace System.Linq.Expressions.Interpreter;

internal sealed class LoadLocalInstruction : LocalAccessInstruction, IBoxableInstruction
{

	public override string InstructionName
	{
		 get { } //Length: 44
	}

	public override int ProducedStack
	{
		 get { } //Length: 6
	}

	internal LoadLocalInstruction(int index) { }

	public Instruction BoxIfIndexMatches(int index) { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}
