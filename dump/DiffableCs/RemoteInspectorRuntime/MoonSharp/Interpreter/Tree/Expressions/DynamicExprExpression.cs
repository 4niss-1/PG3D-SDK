namespace MoonSharp.Interpreter.Tree.Expressions;

internal class DynamicExprExpression : Expression
{
	private Expression m_Exp; //Field offset: 0x20

	public DynamicExprExpression(Expression exp, ScriptLoadingContext lcontext) { }

	public override void Compile(ByteCode bc) { }

	public override DynValue Eval(ScriptExecutionContext context) { }

	public override SymbolRef FindDynamic(ScriptExecutionContext context) { }

}
