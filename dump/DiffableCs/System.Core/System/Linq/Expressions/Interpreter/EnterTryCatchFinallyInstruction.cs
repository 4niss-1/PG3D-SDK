namespace System.Linq.Expressions.Interpreter;

internal sealed class EnterTryCatchFinallyInstruction : IndexedBranchInstruction
{
	private readonly bool _hasFinally; //Field offset: 0x18
	private TryCatchFinallyHandler _tryHandler; //Field offset: 0x20

	internal TryCatchFinallyHandler Handler
	{
		 get { } //Length: 5
	}

	public override string InstructionName
	{
		 get { } //Length: 74
	}

	public override int ProducedContinuations
	{
		 get { } //Length: 9
	}

	private EnterTryCatchFinallyInstruction(int targetIndex, bool hasFinally) { }

	internal static EnterTryCatchFinallyInstruction CreateTryCatch() { }

	internal static EnterTryCatchFinallyInstruction CreateTryFinally(int labelIndex) { }

	internal TryCatchFinallyHandler get_Handler() { }

	public override string get_InstructionName() { }

	public override int get_ProducedContinuations() { }

	public override int Run(InterpretedFrame frame) { }

	internal void SetTryHandler(TryCatchFinallyHandler tryHandler) { }

	public override string ToString() { }

}
