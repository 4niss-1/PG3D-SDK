namespace UnityEngine.Localization.SmartFormat;

[Extension]
public static class SmartExtensions
{

	[Extension]
	public static void AppendLineSmart(StringBuilder sb, string format, object[] args) { }

	[Extension]
	public static void AppendSmart(StringBuilder sb, string format, object[] args) { }

	[Extension]
	public static string FormatSmart(string format, object[] args) { }

	[Extension]
	public static string FormatSmart(string format, ref FormatCache cache, object[] args) { }

	[Extension]
	public static void WriteLineSmart(TextWriter writer, string format, object[] args) { }

	[Extension]
	public static void WriteSmart(TextWriter writer, string format, object[] args) { }

}
