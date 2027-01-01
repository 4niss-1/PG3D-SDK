namespace Sentry.Unity.Native;

[Nullable(0)]
[NullableContext(2)]
internal static class ContextWriterUtils
{

	internal static void WriteApp(string AppStartTime, string AppBuildType) { }

	internal static void WriteDevice(Nullable<int> DeviceProcessorCount, string DeviceCpuDescription, string DeviceTimezone, Nullable<bool> DeviceSupportsVibration, string DeviceName, Nullable<bool> DeviceSimulator, string DeviceDeviceUniqueIdentifier, string DeviceDeviceType, string DeviceModel, Nullable<long> DeviceMemorySize) { }

	internal static void WriteGpu(Nullable<int> GpuId, string GpuName, string GpuVendorName, Nullable<int> GpuMemorySize, string GpuNpotSupport, string GpuVersion, string GpuApiType, Nullable<int> GpuMaxTextureSize, Nullable<bool> GpuSupportsDrawCallInstancing, Nullable<bool> GpuSupportsRayTracing, Nullable<bool> GpuSupportsComputeShaders, Nullable<bool> GpuSupportsGeometryShaders, string GpuVendorId, Nullable<bool> GpuMultiThreadedRendering, string GpuGraphicsShaderLevel) { }

	internal static void WriteOS(string OperatingSystemRawDescription) { }

	internal static void WriteUnity(string EditorVersion, string UnityInstallMode, string UnityTargetFrameRate, string UnityCopyTextureSupport, string UnityRenderingThreadingMode) { }

}
