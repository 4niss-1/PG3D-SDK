namespace System.Linq.Expressions.Interpreter;

internal sealed class AssignLocalBoxedInstruction : LocalAccessInstruction
{

	public override int ConsumedStack
	{
		 get { } //Length: 6
	}

	public override string InstructionName
	{
		 get { } //Length: 44
	}

	public override int ProducedStack
	{
		 get { } //Length: 6
	}

	internal AssignLocalBoxedInstruction(int index) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}
