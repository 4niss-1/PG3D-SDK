namespace System.Linq.Expressions;

internal sealed class MethodCallExpressionN : MethodCallExpression, IArgumentProvider
{
	private IReadOnlyList<Expression> _arguments; //Field offset: 0x18

	public override int ArgumentCount
	{
		 get { } //Length: 70
	}

	public MethodCallExpressionN(MethodInfo method, IReadOnlyList<Expression> args) { }

	public override int get_ArgumentCount() { }

	public override Expression GetArgument(int index) { }

	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}
