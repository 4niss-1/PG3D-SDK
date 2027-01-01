namespace MoonSharp.Interpreter.Loaders;

internal class InvalidScriptLoader : IScriptLoader
{
	private string m_Error; //Field offset: 0x10

	internal InvalidScriptLoader(string frameworkname) { }

	public object LoadFile(string file, Table globalContext) { }

	public string ResolveFileName(string filename, Table globalContext) { }

	public string ResolveModuleName(string modname, Table globalContext) { }

}
