namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct GPUDrivenLODGroupDataNative
{
	public EntityId* lodGroupID; //Field offset: 0x0
	public int* lodOffset; //Field offset: 0x8
	public int* lodCount; //Field offset: 0x10
	public LODFadeMode* fadeMode; //Field offset: 0x18
	public Vector3* worldSpaceReferencePoint; //Field offset: 0x20
	public float* worldSpaceSize; //Field offset: 0x28
	public short* renderersCount; //Field offset: 0x30
	public bool* lastLODIsBillboard; //Field offset: 0x38
	public byte* forceLODMask; //Field offset: 0x40
	public int lodGroupCount; //Field offset: 0x48
	public EntityId* invalidLODGroupID; //Field offset: 0x50
	public int invalidLODGroupCount; //Field offset: 0x58
	public short* lodRenderersCount; //Field offset: 0x60
	public float* lodScreenRelativeTransitionHeight; //Field offset: 0x68
	public float* lodFadeTransitionWidth; //Field offset: 0x70
	public int lodDataCount; //Field offset: 0x78

}
