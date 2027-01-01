namespace MoonSharp.Interpreter.Loaders;

internal abstract class ScriptLoaderBase : IScriptLoader
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, string> <>9__8_0; //Field offset: 0x8
		public static Func<string, bool> <>9__8_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <UnpackStringPaths>b__8_0(string s) { }

		internal bool <UnpackStringPaths>b__8_1(string s) { }

	}

	[CompilerGenerated]
	private string[] <ModulePaths>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IgnoreLuaPathGlobal>k__BackingField; //Field offset: 0x18

	public bool IgnoreLuaPathGlobal
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string[] ModulePaths
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected ScriptLoaderBase() { }

	[CompilerGenerated]
	public bool get_IgnoreLuaPathGlobal() { }

	[CompilerGenerated]
	public string[] get_ModulePaths() { }

	public static string[] GetDefaultEnvironmentPaths() { }

	public abstract object LoadFile(string file, Table globalContext) { }

	public virtual string ResolveFileName(string filename, Table globalContext) { }

	protected virtual string ResolveModuleName(string modname, string[] paths) { }

	public virtual string ResolveModuleName(string modname, Table globalContext) { }

	public abstract bool ScriptFileExists(string name) { }

	[CompilerGenerated]
	public void set_IgnoreLuaPathGlobal(bool value) { }

	[CompilerGenerated]
	public void set_ModulePaths(string[] value) { }

	public static string[] UnpackStringPaths(string str) { }

}
