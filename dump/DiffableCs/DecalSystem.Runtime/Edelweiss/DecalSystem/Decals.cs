namespace Edelweiss.DecalSystem;

public abstract class Decals
{
	private List<DecalsMeshRenderer> m_DecalsMeshRenderers; //Field offset: 0x78

	public override bool CastShadows
	{
		 get { } //Length: 116
		 set { } //Length: 328
	}

	public DecalsMeshRenderer[] DecalsMeshRenderers
	{
		 get { } //Length: 68
	}

	public override Transform LightProbeAnchor
	{
		 get { } //Length: 116
		 set { } //Length: 327
	}

	public override bool ReceiveShadows
	{
		 get { } //Length: 116
		 set { } //Length: 328
	}

	public override bool UseLightProbes
	{
		 get { } //Length: 116
		 set { } //Length: 328
	}

	protected Decals() { }

	protected abstract DecalsMeshRenderer AddDecalsMeshRendererComponentToGameObject(GameObject a_GameObject) { }

	protected override void ApplyMaterialToMeshRenderers() { }

	private void ApplyToDecalsMeshRenderer(DecalsMeshRenderer a_DecalsMeshRenderer, DecalsMesh a_DecalsMesh, GenericDecalProjectorBase a_FirstProjector, GenericDecalProjectorBase a_LastProjector) { }

	private void ApplyToDecalsMeshRenderer(DecalsMeshRenderer a_DecalsMeshRenderer, DecalsMesh a_DecalsMesh) { }

	private static void CopyListRangeToArray(ref T[] a_Array, List<T> a_List, int a_LowerListIndex, int a_UpperListIndex) { }

	public override bool get_CastShadows() { }

	public DecalsMeshRenderer[] get_DecalsMeshRenderers() { }

	public override Transform get_LightProbeAnchor() { }

	public override bool get_ReceiveShadows() { }

	public override bool get_UseLightProbes() { }

	public override void InitializeDecalsMeshRenderers() { }

	public bool IsDecalsMeshRenderer(MeshRenderer a_MeshRenderer) { }

	private Mesh MeshOfDecalsMeshRenderer(DecalsMeshRenderer a_DecalsMeshRenderer) { }

	public override void OnEnable() { }

	public override void OptimizeDecalsMeshes() { }

	private void PopDecalsMeshRenderer() { }

	private void PushDecalsMeshRenderer() { }

	public override void set_CastShadows(bool value) { }

	public override void set_LightProbeAnchor(Transform value) { }

	public override void set_ReceiveShadows(bool value) { }

	public override void set_UseLightProbes(bool value) { }

	public void UpdateDecalsMeshes(DecalsMesh a_DecalsMesh) { }

}
