namespace Unity.Profiling;

[IgnoredByDeepProfiler]
[UsedByNativeCode]
public struct ProfilerMarker
{
	[IgnoredByDeepProfiler]
	[UsedByNativeCode]
	public struct AutoScope : IDisposable
	{
		[NativeDisableUnsafePtrRestriction]
		internal readonly nint m_Ptr; //Field offset: 0x0

		internal AutoScope(nint markerPtr) { }

		public void Dispose() { }

	}

	[NativeDisableUnsafePtrRestriction]
	internal readonly nint m_Ptr; //Field offset: 0x0

	public nint Handle
	{
		 get { } //Length: 4
	}

	public ProfilerMarker(string name) { }

	public ProfilerMarker(ProfilerCategory category, string name) { }

	public ProfilerMarker(ProfilerCategory category, string name, MarkerFlags flags) { }

	[Pure]
	public AutoScope Auto() { }

	public nint get_Handle() { }

}
