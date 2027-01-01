namespace System.Linq.Expressions.Interpreter;

internal sealed class RuntimeVariablesInstruction : Instruction
{
	private readonly int _count; //Field offset: 0x10

	public override int ConsumedStack
	{
		 get { } //Length: 4
	}

	public override string InstructionName
	{
		 get { } //Length: 44
	}

	public override int ProducedStack
	{
		 get { } //Length: 6
	}

	public RuntimeVariablesInstruction(int count) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}
