namespace UnityEngine.Profiling;

[MovedFrom("UnityEngine")]
[NativeHeader("Runtime/Profiler/ScriptBindings/Profiler.bindings.h")]
[NativeHeader("Runtime/ScriptingBackend/ScriptingApi.h")]
[NativeHeader("NativeKernel/Allocator/MemoryManager.h")]
[NativeHeader("NativeKernel/Utilities/MemoryUtilities.h")]
[NativeHeader("Runtime/Profiler/MemoryProfiler.h")]
[NativeHeader("Runtime/Profiler/Profiler.h")]
[UsedByNativeCode]
public sealed class Profiler
{

	public static bool enableBinaryLog
	{
		[NativeMethod(Name = "ProfilerBindings::SetBinaryLogEnabled", IsFreeFunction = True)]
		 set { } //Length: 51
	}

	public static bool enabled
	{
		[NativeConditional("ENABLE_PROFILER")]
		[NativeMethod(Name = "profiler_is_enabled", IsFreeFunction = True, IsThreadSafe = True)]
		 get { } //Length: 42
		[NativeMethod(Name = "ProfilerBindings::SetProfilerEnabled", IsFreeFunction = True)]
		 set { } //Length: 51
	}

	[StaticAccessor("ProfilerBindings", StaticAccessorType::DoubleColon (2))]
	public static string logFile
	{
		 set { } //Length: 333
	}

	public static int maxUsedMemory
	{
		[NativeMethod(Name = "ProfilerBindings::SetMaxUsedMemory", IsFreeFunction = True)]
		 set { } //Length: 49
	}

	public static long usedHeapSizeLong
	{
		[NativeMethod(Name = "GetUsedHeapSize", IsFreeFunction = True)]
		 get { } //Length: 42
	}

	[NativeConditional("ENABLE_PROFILER")]
	[NativeMethod(Name = "profiler_is_enabled", IsFreeFunction = True, IsThreadSafe = True)]
	public static bool get_enabled() { }

	[NativeMethod(Name = "GetUsedHeapSize", IsFreeFunction = True)]
	public static long get_usedHeapSizeLong() { }

	[NativeConditional("ENABLE_PROFILER")]
	[NativeMethod(Name = "GetRegisteredGFXDriverMemory", IsThreadSafe = True)]
	[StaticAccessor("MemoryProfiler", StaticAccessorType::DoubleColon (2))]
	public static long GetAllocatedMemoryForGraphicsDriver() { }

	[NativeMethod(Name = "scripting_gc_get_heap_size", IsFreeFunction = True)]
	public static long GetMonoHeapSizeLong() { }

	[NativeMethod(Name = "scripting_gc_get_used_size", IsFreeFunction = True)]
	public static long GetMonoUsedSizeLong() { }

	[NativeMethod(Name = "ProfilerBindings::GetRuntimeMemorySizeLong", IsFreeFunction = True)]
	public static long GetRuntimeMemorySizeLong(object o) { }

	private static long GetRuntimeMemorySizeLong_Injected(IntPtr o) { }

	[NativeConditional("ENABLE_MEMORY_MANAGER")]
	[NativeMethod(Name = "GetTotalAllocatedMemory")]
	[StaticAccessor("GetMemoryManager()", StaticAccessorType::Dot (0))]
	public static long GetTotalAllocatedMemoryLong() { }

	[NativeMethod(Name = "ProfilerBindings::SetBinaryLogEnabled", IsFreeFunction = True)]
	public static void set_enableBinaryLog(bool value) { }

	[NativeMethod(Name = "ProfilerBindings::SetProfilerEnabled", IsFreeFunction = True)]
	public static void set_enabled(bool value) { }

	public static void set_logFile(string value) { }

	private static void set_logFile_Injected(ref ManagedSpanWrapper value) { }

	[NativeMethod(Name = "ProfilerBindings::SetMaxUsedMemory", IsFreeFunction = True)]
	public static void set_maxUsedMemory(int value) { }

}
