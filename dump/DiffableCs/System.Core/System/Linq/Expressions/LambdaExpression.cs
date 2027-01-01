namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(LambdaExpressionProxy))]
public abstract class LambdaExpression : Expression, IParameterProvider
{
	private readonly Expression _body; //Field offset: 0x10

	public Expression Body
	{
		 get { } //Length: 5
	}

	public string Name
	{
		 get { } //Length: 20
	}

	internal virtual string NameCore
	{
		 get { } //Length: 3
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 6
	}

	[ExcludeFromCodeCoverage]
	internal virtual int ParameterCount
	{
		 get { } //Length: 39
	}

	internal abstract Type PublicType
	{
		 get { } //Length: 0
	}

	public Type ReturnType
	{
		 get { } //Length: 131
	}

	[ExcludeFromCodeCoverage]
	private int System.Linq.Expressions.IParameterProvider.ParameterCount
	{
		 get { } //Length: 20
	}

	public bool TailCall
	{
		 get { } //Length: 20
	}

	internal virtual bool TailCallCore
	{
		 get { } //Length: 3
	}

	public sealed override Type Type
	{
		 get { } //Length: 20
	}

	internal abstract Type TypeCore
	{
		 get { } //Length: 0
	}

	internal LambdaExpression(Expression body) { }

	public Delegate Compile() { }

	public Delegate Compile(bool preferInterpretation) { }

	public Expression get_Body() { }

	public string get_Name() { }

	internal virtual string get_NameCore() { }

	public sealed override ExpressionType get_NodeType() { }

	internal virtual int get_ParameterCount() { }

	internal abstract Type get_PublicType() { }

	public Type get_ReturnType() { }

	public bool get_TailCall() { }

	internal virtual bool get_TailCallCore() { }

	public sealed override Type get_Type() { }

	internal abstract Type get_TypeCore() { }

	[ExcludeFromCodeCoverage]
	internal virtual ParameterExpression GetParameter(int index) { }

	private int System.Linq.Expressions.IParameterProvider.get_ParameterCount() { }

	[ExcludeFromCodeCoverage]
	private ParameterExpression System.Linq.Expressions.IParameterProvider.GetParameter(int index) { }

}
