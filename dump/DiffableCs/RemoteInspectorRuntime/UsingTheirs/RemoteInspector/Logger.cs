namespace UsingTheirs.RemoteInspector;

public static class Logger
{
	private static string header; //Field offset: 0x0

	private static Logger() { }

	[Conditional("DEBUG")]
	internal static void Log(string msg, Object context = null) { }

	internal static void LogError(string msg, Object context = null) { }

	[Conditional("DEBUG")]
	internal static void LogWarning(string msg, Object context = null) { }

}
