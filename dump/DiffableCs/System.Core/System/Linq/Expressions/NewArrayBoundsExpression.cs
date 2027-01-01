namespace System.Linq.Expressions;

internal sealed class NewArrayBoundsExpression : NewArrayExpression
{

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 6
	}

	internal NewArrayBoundsExpression(Type type, ReadOnlyCollection<Expression> expressions) { }

	public sealed override ExpressionType get_NodeType() { }

}
