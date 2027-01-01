namespace MoonSharp.Interpreter.Platforms;

internal class StandardPlatformAccessor : PlatformAccessorBase
{

	public StandardPlatformAccessor() { }

	public override void DefaultPrint(string content) { }

	public override CoreModules FilterSupportedCoreModules(CoreModules module) { }

	public override string GetEnvironmentVariable(string envvarname) { }

	public override string GetPlatformNamePrefix() { }

	public override Stream IO_GetStandardStream(StandardFileType type) { }

	public override Stream IO_OpenFile(Script script, string filename, Encoding encoding, string mode) { }

	public override string IO_OS_GetTempFilename() { }

	public override int OS_Execute(string cmdline) { }

	public override void OS_ExitFast(int exitCode) { }

	public override void OS_FileDelete(string file) { }

	public override bool OS_FileExists(string file) { }

	public override void OS_FileMove(string src, string dst) { }

	public static FileAccess ParseFileAccess(string mode) { }

	public static FileMode ParseFileMode(string mode) { }

}
