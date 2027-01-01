namespace System.Linq.Expressions.Interpreter;

internal sealed class LoadLocalFromClosureBoxedInstruction : LocalAccessInstruction
{

	public override string InstructionName
	{
		 get { } //Length: 44
	}

	public override int ProducedStack
	{
		 get { } //Length: 6
	}

	internal LoadLocalFromClosureBoxedInstruction(int index) { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}
