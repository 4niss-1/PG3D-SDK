namespace MoonSharp.Interpreter.Tree.Statements;

internal class BreakStatement : Statement
{
	private SourceRef m_Ref; //Field offset: 0x20

	public BreakStatement(ScriptLoadingContext lcontext) { }

	public override void Compile(ByteCode bc) { }

}
