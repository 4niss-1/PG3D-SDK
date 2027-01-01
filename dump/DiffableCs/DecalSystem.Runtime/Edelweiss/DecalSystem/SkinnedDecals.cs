namespace Edelweiss.DecalSystem;

public abstract class SkinnedDecals
{
	private List<SkinnedDecalsMeshRenderer> m_SkinnedDecalsMeshRenderers; //Field offset: 0x78

	public override bool CastShadows
	{
		 get { } //Length: 116
		 set { } //Length: 328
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

	public SkinnedDecalsMeshRenderer[] SkinnedDecalsMeshRenderers
	{
		 get { } //Length: 68
	}

	public override bool UseLightProbes
	{
		 get { } //Length: 116
		 set { } //Length: 328
	}

	protected SkinnedDecals() { }

	protected abstract SkinnedDecalsMeshRenderer AddSkinnedDecalsMeshRendererComponentToGameObject(GameObject a_GameObject) { }

	protected override void ApplyMaterialToMeshRenderers() { }

	private void ApplyToSkinnedDecalsMeshRenderer(SkinnedDecalsMeshRenderer a_SkinnedDecalsMeshRenderer, SkinnedDecalsMesh a_SkinnedDecalsMesh, GenericDecalProjectorBase a_FirstProjector, GenericDecalProjectorBase a_LastProjector) { }

	private void ApplyToSkinnedDecalsMeshRenderer(SkinnedDecalsMeshRenderer a_SkinnedDecalsMeshRenderer, SkinnedDecalsMesh a_SkinnedDecalsMesh) { }

	private static void CopyListRangeToArray(ref T[] a_Array, List<T> a_List, int a_LowerListIndex, int a_UpperListIndex) { }

	public override bool get_CastShadows() { }

	public override Transform get_LightProbeAnchor() { }

	public override bool get_ReceiveShadows() { }

	public SkinnedDecalsMeshRenderer[] get_SkinnedDecalsMeshRenderers() { }

	public override bool get_UseLightProbes() { }

	public override void InitializeDecalsMeshRenderers() { }

	public bool IsSkinnedDecalsMeshRenderer(SkinnedMeshRenderer a_SkinnedMeshRenderer) { }

	private Mesh MeshOfSkinnedDecalsMeshRenderer(SkinnedDecalsMeshRenderer a_SkinnedDecalsMeshRenderer) { }

	public override void OnEnable() { }

	public override void OptimizeDecalsMeshes() { }

	private void PopSkinnedDecalsMeshRenderer() { }

	private void PushSkinnedDecalsMeshRenderer() { }

	public override void set_CastShadows(bool value) { }

	public override void set_LightProbeAnchor(Transform value) { }

	public override void set_ReceiveShadows(bool value) { }

	public override void set_UseLightProbes(bool value) { }

	public void UpdateSkinnedDecalsMeshes(SkinnedDecalsMesh a_SkinnedDecalsMesh) { }

}
