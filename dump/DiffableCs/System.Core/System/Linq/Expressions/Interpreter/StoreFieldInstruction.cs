namespace System.Linq.Expressions.Interpreter;

internal sealed class StoreFieldInstruction : FieldInstruction
{

	public override int ConsumedStack
	{
		 get { } //Length: 6
	}

	public override string InstructionName
	{
		 get { } //Length: 44
	}

	public StoreFieldInstruction(FieldInfo field) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int Run(InterpretedFrame frame) { }

}
