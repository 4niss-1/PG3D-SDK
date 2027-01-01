namespace MoonSharp.Interpreter.Debugging;

internal sealed class DebugService : IScriptPrivateResource
{
	private Processor m_Processor; //Field offset: 0x10
	[CompilerGenerated]
	private Script <OwnerScript>k__BackingField; //Field offset: 0x18

	public Script OwnerScript
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal DebugService(Script script, Processor processor) { }

	[CompilerGenerated]
	public Script get_OwnerScript() { }

	public HashSet<int> ResetBreakPoints(SourceCode src, HashSet<int> lines) { }

	[CompilerGenerated]
	private void set_OwnerScript(Script value) { }

}
