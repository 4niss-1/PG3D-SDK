namespace System.Linq.Expressions.Interpreter;

internal sealed class IntSwitchInstruction`1 : Instruction
{
	private readonly Dictionary<T, int> _cases; //Field offset: 0x0

	public override int ConsumedStack
	{
		 get { } //Length: 6
	}

	public override string InstructionName
	{
		 get { } //Length: 44
	}

	internal IntSwitchInstruction`1(Dictionary<T, int> cases) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int Run(InterpretedFrame frame) { }

}
