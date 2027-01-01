namespace UnityEngine.Rendering;

internal struct GPUDrivenRendererGroupData
{
	public NativeArray<EntityId> rendererGroupID; //Field offset: 0x0
	public NativeArray<Bounds> localBounds; //Field offset: 0x10
	public NativeArray<Vector4> lightmapScaleOffset; //Field offset: 0x20
	public NativeArray<int> gameObjectLayer; //Field offset: 0x30
	public NativeArray<uint> renderingLayerMask; //Field offset: 0x40
	public NativeArray<uint> rendererUserValues; //Field offset: 0x50
	public NativeArray<EntityId> lodGroupID; //Field offset: 0x60
	public NativeArray<int> lightmapIndex; //Field offset: 0x70
	public NativeArray<GPUDrivenPackedRendererData> packedRendererData; //Field offset: 0x80
	public NativeArray<int> rendererPriority; //Field offset: 0x90
	public NativeArray<int> meshIndex; //Field offset: 0xA0
	public NativeArray<short> subMeshStartIndex; //Field offset: 0xB0
	public NativeArray<int> materialsOffset; //Field offset: 0xC0
	public NativeArray<short> materialsCount; //Field offset: 0xD0
	public NativeArray<int> instancesOffset; //Field offset: 0xE0
	public NativeArray<int> instancesCount; //Field offset: 0xF0
	public NativeArray<GPUDrivenRendererEditorData> editorData; //Field offset: 0x100
	public NativeArray<GPUDrivenRendererMeshLodData> meshLodData; //Field offset: 0x110
	public NativeArray<EntityId> invalidRendererGroupID; //Field offset: 0x120
	public NativeArray<Matrix4x4> localToWorldMatrix; //Field offset: 0x130
	public NativeArray<Matrix4x4> prevLocalToWorldMatrix; //Field offset: 0x140
	public NativeArray<int> rendererGroupIndex; //Field offset: 0x150
	public NativeArray<EntityId> meshID; //Field offset: 0x160
	public NativeArray<GPUDrivenMeshLodInfo> meshLodInfo; //Field offset: 0x170
	public NativeArray<short> subMeshCount; //Field offset: 0x180
	public NativeArray<int> subMeshDescOffset; //Field offset: 0x190
	public NativeArray<SubMeshDescriptor> subMeshDesc; //Field offset: 0x1A0
	public NativeArray<int> materialIndex; //Field offset: 0x1B0
	public NativeArray<EntityId> materialID; //Field offset: 0x1C0
	public NativeArray<GPUDrivenPackedMaterialData> packedMaterialData; //Field offset: 0x1D0
	public NativeArray<int> materialFilterFlags; //Field offset: 0x1E0

}
