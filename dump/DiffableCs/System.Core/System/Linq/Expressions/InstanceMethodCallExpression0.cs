namespace System.Linq.Expressions;

internal sealed class InstanceMethodCallExpression0 : InstanceMethodCallExpression, IArgumentProvider
{

	public override int ArgumentCount
	{
		 get { } //Length: 3
	}

	public InstanceMethodCallExpression0(MethodInfo method, Expression instance) { }

	public override int get_ArgumentCount() { }

	public override Expression GetArgument(int index) { }

	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}
