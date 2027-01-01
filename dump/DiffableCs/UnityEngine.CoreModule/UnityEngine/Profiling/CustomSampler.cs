namespace UnityEngine.Profiling;

[NativeHeader("Runtime/Profiler/ScriptBindings/Sampler.bindings.h")]
[NativeHeader("Runtime/Profiler/Marker.h")]
[UsedByNativeCode]
public sealed class CustomSampler : Sampler
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(CustomSampler customSampler) { }

	}

	internal static CustomSampler s_InvalidCustomSampler; //Field offset: 0x0

	private static CustomSampler() { }

	internal CustomSampler() { }

	private CustomSampler(nint ptr) { }

	public static CustomSampler Create(string name, bool collectGpuData = false) { }

}
