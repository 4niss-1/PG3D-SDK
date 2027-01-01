namespace MoonSharp.Interpreter.Loaders;

internal class UnityAssetsScriptLoader : ScriptLoaderBase
{
	public const string DEFAULT_PATH; //Field offset: 0x0
	private Dictionary<string, string> m_Resources; //Field offset: 0x20

	public UnityAssetsScriptLoader(string assetsPath = null) { }

	public UnityAssetsScriptLoader(Dictionary<string, string> scriptToCodeMap) { }

	private string GetFileName(string filename) { }

	public string[] GetLoadedScripts() { }

	public override object LoadFile(string file, Table globalContext) { }

	private void LoadResourcesWithReflection(string assetsPath) { }

	public override bool ScriptFileExists(string file) { }

}
