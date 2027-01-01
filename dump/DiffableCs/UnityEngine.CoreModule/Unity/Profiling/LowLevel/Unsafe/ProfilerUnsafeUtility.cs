namespace Unity.Profiling.LowLevel.Unsafe;

[IgnoredByDeepProfiler]
[NativeHeader("Runtime/Profiler/ScriptBindings/ProfilerUnsafeUtility.bindings.h")]
[UsedByNativeCode]
public static class ProfilerUnsafeUtility
{

	[ThreadSafe]
	public static void BeginSample(nint markerPtr) { }

	[ThreadSafe]
	internal static ushort CreateCategory__Unmanaged(byte* name, int nameLen, ProfilerCategoryColor colorIndex) { }

	[ThreadSafe]
	internal static void* CreateCounterValue__Unmanaged(out nint counterPtr, byte* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions) { }

	[ThreadSafe]
	public static nint CreateMarker(string name, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	[ThreadSafe]
	internal static nint CreateMarker__Unmanaged(byte* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	private static nint CreateMarker_Injected(ref ManagedSpanWrapper name, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	[ThreadSafe]
	public static void EndSample(nint markerPtr) { }

	[ThreadSafe]
	public static ProfilerCategoryDescription GetCategoryDescription(ushort categoryId) { }

	private static void GetCategoryDescription_Injected(ushort categoryId, out ProfilerCategoryDescription ret) { }

	[NativeConditional("ENABLE_MEM_PROFILER")]
	[ThreadSafe(ThrowsException = False)]
	internal static nint GetOrCreateMemLabel(string areaName, string objectName) { }

	[NativeConditional("ENABLE_MEM_PROFILER")]
	[ThreadSafe(ThrowsException = False)]
	internal static nint GetOrCreateMemLabel__Unmanaged(byte* areaName, int areaNameLen, byte* objectName, int objectNameLen) { }

	private static nint GetOrCreateMemLabel_Injected(ref ManagedSpanWrapper areaName, ref ManagedSpanWrapper objectName) { }

	[ThreadSafe]
	public static void SetMarkerMetadata(nint markerPtr, int index, string name, byte type, byte unit) { }

	[ThreadSafe]
	internal static void SetMarkerMetadata__Unmanaged(nint markerPtr, int index, byte* name, int nameLen, byte type, byte unit) { }

	private static void SetMarkerMetadata_Injected(nint markerPtr, int index, ref ManagedSpanWrapper name, byte type, byte unit) { }

	[ThreadSafe]
	public static void SingleSampleWithMetadata(nint markerPtr, int metadataCount, void* metadata) { }

	internal static string Utf8ToString(byte* chars, int charsLen) { }

}
