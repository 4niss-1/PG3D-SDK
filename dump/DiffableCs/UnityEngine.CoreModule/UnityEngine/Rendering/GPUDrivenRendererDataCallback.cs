namespace UnityEngine.Rendering;

internal delegate GPUDrivenRendererDataCallback
{

	public GPUDrivenRendererDataCallback(object object, nint method) { }

	public virtual void Invoke(in GPUDrivenRendererGroupData rendererData, IList<Mesh> meshes, IList<Material> materials) { }

}
