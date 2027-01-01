namespace Edelweiss.DecalSystem;

public abstract class GenericDecalsMesh`3 : GenericDecalsMeshBase
{
	protected D m_Decals; //Field offset: 0x0
	private List<P> m_Projectors; //Field offset: 0x0

	internal List<P> Projectors
	{
		 get { } //Length: 5
	}

	private void CalculateProjectedTangents(GenericDecalProjectorBase a_Projector) { }

	private void CalculateProjectedUV(Matrix4x4 a_DecalsToProjectorMatrix, UVRectangle a_UVRectangle, List<Vector2> a_UVs, int a_LowerIndex, int a_UpperIndex) { }

	private void CalculateProjectedUV1(GenericDecalProjectorBase a_Projector) { }

	private void CalculateProjectedUV2(GenericDecalProjectorBase a_Projector) { }

	internal List<P> get_Projectors() { }

	protected override bool HasUV2LightmappingMode() { }

	protected override void RecalculateTangents() { }

	protected override void RecalculateUV2s() { }

	protected override void RecalculateUVs() { }

}
