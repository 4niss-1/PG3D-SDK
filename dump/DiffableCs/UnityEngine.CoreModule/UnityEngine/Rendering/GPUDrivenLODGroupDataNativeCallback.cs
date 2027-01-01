namespace UnityEngine.Rendering;

internal delegate GPUDrivenLODGroupDataNativeCallback
{

	public GPUDrivenLODGroupDataNativeCallback(object object, nint method) { }

	public virtual void Invoke(in GPUDrivenLODGroupDataNative lodGroupDataNative, GPUDrivenLODGroupDataCallback callback) { }

}
