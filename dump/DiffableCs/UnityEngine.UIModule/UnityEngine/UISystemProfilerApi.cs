namespace UnityEngine;

[IgnoredByDeepProfiler]
[NativeHeader("Modules/UI/Canvas.h")]
[StaticAccessor("UI::SystemProfilerApi", StaticAccessorType::DoubleColon (2))]
public static class UISystemProfilerApi
{
	public enum SampleType
	{
		Layout = 0,
		Render = 1,
	}


	public static void AddMarker(string name, Object obj) { }

	private static void AddMarker_Injected(ref ManagedSpanWrapper name, nint obj) { }

	public static void BeginSample(SampleType type) { }

	public static void EndSample(SampleType type) { }

}
