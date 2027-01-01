namespace MoonSharp.Interpreter.Tree.Statements;

internal class EmptyStatement : Statement
{

	public EmptyStatement(ScriptLoadingContext lcontext) { }

	public override void Compile(ByteCode bc) { }

}
