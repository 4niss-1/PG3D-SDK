namespace Sentry.Unity;

internal abstract class ContextWriter
{

	protected ContextWriter() { }

	[NullableContext(1)]
	public void Write(Scope scope) { }

	[NullableContext(2)]
	protected abstract void WriteScope(string AppStartTime, string AppBuildType, string OperatingSystemRawDescription, Nullable<int> DeviceProcessorCount, string DeviceCpuDescription, string DeviceTimezone, Nullable<bool> DeviceSupportsVibration, string DeviceName, Nullable<bool> DeviceSimulator, string DeviceDeviceUniqueIdentifier, string DeviceDeviceType, string DeviceModel, Nullable<long> DeviceMemorySize, Nullable<int> GpuId, string GpuName, string GpuVendorName, Nullable<int> GpuMemorySize, string GpuNpotSupport, string GpuVersion, string GpuApiType, Nullable<int> GpuMaxTextureSize, Nullable<bool> GpuSupportsDrawCallInstancing, Nullable<bool> GpuSupportsRayTracing, Nullable<bool> GpuSupportsComputeShaders, Nullable<bool> GpuSupportsGeometryShaders, string GpuVendorId, Nullable<bool> GpuMultiThreadedRendering, string GpuGraphicsShaderLevel, string UnityEditorVersion, string UnityInstallMode, string UnityTargetFrameRate, string UnityCopyTextureSupport, string UnityRenderingThreadingMode) { }

}
