namespace MoonSharp.Interpreter.Tree.Expressions;

internal class AdjustmentExpression : Expression
{
	private Expression expression; //Field offset: 0x20

	public AdjustmentExpression(ScriptLoadingContext lcontext, Expression exp) { }

	public override void Compile(ByteCode bc) { }

	public override DynValue Eval(ScriptExecutionContext context) { }

}
