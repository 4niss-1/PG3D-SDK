namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(MethodCallExpressionProxy))]
public class MethodCallExpression : Expression, IArgumentProvider
{
	[CompilerGenerated]
	private readonly MethodInfo <Method>k__BackingField; //Field offset: 0x10

	[ExcludeFromCodeCoverage]
	public virtual int ArgumentCount
	{
		 get { } //Length: 39
	}

	public MethodInfo Method
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 6
	}

	public Expression Object
	{
		 get { } //Length: 20
	}

	public sealed override Type Type
	{
		 get { } //Length: 42
	}

	internal MethodCallExpression(MethodInfo method) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public virtual int get_ArgumentCount() { }

	[CompilerGenerated]
	public MethodInfo get_Method() { }

	public sealed override ExpressionType get_NodeType() { }

	public Expression get_Object() { }

	public sealed override Type get_Type() { }

	[ExcludeFromCodeCoverage]
	public virtual Expression GetArgument(int index) { }

	internal virtual Expression GetInstance() { }

	[ExcludeFromCodeCoverage]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}
