namespace UnityEngine.Rendering;

internal struct GPUDrivenLODGroupData
{
	public NativeArray<EntityId> lodGroupID; //Field offset: 0x0
	public NativeArray<int> lodOffset; //Field offset: 0x10
	public NativeArray<int> lodCount; //Field offset: 0x20
	public NativeArray<LODFadeMode> fadeMode; //Field offset: 0x30
	public NativeArray<Vector3> worldSpaceReferencePoint; //Field offset: 0x40
	public NativeArray<float> worldSpaceSize; //Field offset: 0x50
	public NativeArray<short> renderersCount; //Field offset: 0x60
	public NativeArray<bool> lastLODIsBillboard; //Field offset: 0x70
	public NativeArray<byte> forceLODMask; //Field offset: 0x80
	public NativeArray<EntityId> invalidLODGroupID; //Field offset: 0x90
	public NativeArray<short> lodRenderersCount; //Field offset: 0xA0
	public NativeArray<float> lodScreenRelativeTransitionHeight; //Field offset: 0xB0
	public NativeArray<float> lodFadeTransitionWidth; //Field offset: 0xC0

}
