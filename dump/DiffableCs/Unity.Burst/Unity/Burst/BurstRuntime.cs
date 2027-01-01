namespace Unity.Burst;

public static class BurstRuntime
{
	internal class PreserveAttribute : Attribute
	{

		public PreserveAttribute() { }

	}


	[Preserve]
	internal static void Log(byte* message, int logType, byte* fileName, int lineNumber) { }

	[Preserve]
	internal static void PreventRequiredAttributeStrip() { }

	[Preserve]
	internal static void RuntimeLog(byte* message, int logType, byte* fileName, int lineNumber) { }

}
