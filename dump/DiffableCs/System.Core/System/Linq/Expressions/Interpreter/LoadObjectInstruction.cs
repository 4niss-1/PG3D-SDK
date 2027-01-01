namespace System.Linq.Expressions.Interpreter;

internal sealed class LoadObjectInstruction : Instruction
{
	private readonly object _value; //Field offset: 0x10

	public override string InstructionName
	{
		 get { } //Length: 44
	}

	public override int ProducedStack
	{
		 get { } //Length: 6
	}

	internal LoadObjectInstruction(object value) { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

	public override string ToString() { }

}
