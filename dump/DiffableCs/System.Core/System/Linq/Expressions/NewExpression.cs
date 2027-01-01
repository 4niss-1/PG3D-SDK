namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(NewExpressionProxy))]
public class NewExpression : Expression, IArgumentProvider
{
	private IReadOnlyList<Expression> _arguments; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ConstructorInfo <Constructor>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ReadOnlyCollection<MemberInfo> <Members>k__BackingField; //Field offset: 0x20

	public int ArgumentCount
	{
		 get { } //Length: 70
	}

	public ReadOnlyCollection<Expression> Arguments
	{
		 get { } //Length: 58
	}

	public ConstructorInfo Constructor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlyCollection<MemberInfo> Members
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public sealed override ExpressionType NodeType
	{
		 get { } //Length: 6
	}

	public override Type Type
	{
		 get { } //Length: 42
	}

	internal NewExpression(ConstructorInfo constructor, IReadOnlyList<Expression> arguments, ReadOnlyCollection<MemberInfo> members) { }

	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	public int get_ArgumentCount() { }

	public ReadOnlyCollection<Expression> get_Arguments() { }

	[CompilerGenerated]
	public ConstructorInfo get_Constructor() { }

	[CompilerGenerated]
	public ReadOnlyCollection<MemberInfo> get_Members() { }

	public sealed override ExpressionType get_NodeType() { }

	public override Type get_Type() { }

	public Expression GetArgument(int index) { }

	public NewExpression Update(IEnumerable<Expression> arguments) { }

}
