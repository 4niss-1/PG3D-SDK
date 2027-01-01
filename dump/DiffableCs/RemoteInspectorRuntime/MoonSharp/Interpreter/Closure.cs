namespace MoonSharp.Interpreter;

internal class Closure : RefIdObject, IScriptPrivateResource
{
	public enum UpvaluesType
	{
		None = 0,
		Environment = 1,
		Closure = 2,
	}

	private static ClosureContext emptyClosure; //Field offset: 0x0
	[CompilerGenerated]
	private int <EntryPointByteCodeLocation>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Script <OwnerScript>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ClosureContext <ClosureContext>k__BackingField; //Field offset: 0x28

	internal ClosureContext ClosureContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int EntryPointByteCodeLocation
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Script OwnerScript
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static Closure() { }

	internal Closure(Script script, int idx, SymbolRef[] symbols, IEnumerable<DynValue> resolvedLocals) { }

	[CompilerGenerated]
	private object <GetDelegate>b__18_0(object[] args) { }

	[CompilerGenerated]
	private T <GetDelegate>b__19_0(object[] args) { }

	public DynValue Call(object[] args) { }

	public DynValue Call() { }

	public DynValue Call(DynValue[] args) { }

	[CompilerGenerated]
	internal ClosureContext get_ClosureContext() { }

	[CompilerGenerated]
	public int get_EntryPointByteCodeLocation() { }

	[CompilerGenerated]
	public Script get_OwnerScript() { }

	public ScriptFunctionDelegate GetDelegate() { }

	public ScriptFunctionDelegate<T> GetDelegate() { }

	public DynValue GetUpvalue(int idx) { }

	public string GetUpvalueName(int idx) { }

	public int GetUpvaluesCount() { }

	public UpvaluesType GetUpvaluesType() { }

	[CompilerGenerated]
	private void set_ClosureContext(ClosureContext value) { }

	[CompilerGenerated]
	private void set_EntryPointByteCodeLocation(int value) { }

	[CompilerGenerated]
	private void set_OwnerScript(Script value) { }

}
