namespace UnityEngine.Rendering;

internal delegate GPUDrivenRendererDataNativeCallback
{

	public GPUDrivenRendererDataNativeCallback(object object, nint method) { }

	public virtual void Invoke(in GPUDrivenRendererGroupDataNative rendererDataNative, List<Mesh> meshes, List<Material> materials, GPUDrivenRendererDataCallback callback) { }

}
