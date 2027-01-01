namespace System.Linq.Expressions.Interpreter;

internal sealed class QuoteInstruction : Instruction
{
	private sealed class ExpressionQuoter : ExpressionVisitor
	{
		private readonly Dictionary<ParameterExpression, LocalVariable> _variables; //Field offset: 0x10
		private readonly InterpretedFrame _frame; //Field offset: 0x18
		private readonly Stack<HashSet<ParameterExpression>> _shadowedVars; //Field offset: 0x20

		internal ExpressionQuoter(Dictionary<ParameterExpression, LocalVariable> hoistedVariables, InterpretedFrame frame) { }

		private IStrongBox GetBox(ParameterExpression variable) { }

		protected internal override Expression VisitBlock(BlockExpression node) { }

		protected override CatchBlock VisitCatchBlock(CatchBlock node) { }

		protected internal override Expression VisitLambda(Expression<T> node) { }

		protected internal override Expression VisitParameter(ParameterExpression node) { }

	}

	private readonly Expression _operand; //Field offset: 0x10
	private readonly Dictionary<ParameterExpression, LocalVariable> _hoistedVariables; //Field offset: 0x18

	public override string InstructionName
	{
		 get { } //Length: 44
	}

	public override int ProducedStack
	{
		 get { } //Length: 6
	}

	public QuoteInstruction(Expression operand, Dictionary<ParameterExpression, LocalVariable> hoistedVariables) { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}
