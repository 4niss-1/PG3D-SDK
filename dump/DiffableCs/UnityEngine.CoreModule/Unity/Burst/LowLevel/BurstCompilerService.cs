namespace Unity.Burst.LowLevel;

[NativeHeader("Runtime/Burst/BurstDelegateCache.h")]
[NativeHeader("Runtime/Burst/Burst.h")]
[StaticAccessor("BurstCompilerService::Get()", StaticAccessorType::Arrow (1))]
internal static class BurstCompilerService
{
	public enum BurstLogType
	{
		Info = 0,
		Warning = 1,
		Error = 2,
	}


	[ThreadSafe]
	public static void* GetOrCreateSharedMemory(ref Hash128 key, uint size_of, uint alignment) { }

	[FreeFunction("DefaultBurstLogCallback", True)]
	public static void Log(void* userData, BurstLogType logType, byte* message, byte* filename, int lineNumber) { }

	[FreeFunction("DefaultBurstRuntimeLogCallback", True)]
	public static void RuntimeLog(void* userData, BurstLogType logType, byte* message, byte* filename, int lineNumber) { }

}
