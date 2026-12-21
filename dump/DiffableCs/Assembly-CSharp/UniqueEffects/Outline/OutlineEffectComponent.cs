namespace UniqueEffects.Outline;

public sealed class OutlineEffectComponent : MonoBehaviour
{
	public Color color; //Field offset: 0x20
	[SerializeField]
	private bool debugLogging; //Field offset: 0x30
	[SerializeField]
	private List<Renderer> renderers; //Field offset: 0x38
	private readonly HashSet<Renderer> 丞不丘丛丕丌丟丙丗; //Field offset: 0x40

	public IReadOnlyCollection<Renderer> 世丅上世丒丙丐丐丐
	{
		 get { } //Length: 5
	}

	public OutlineEffectComponent() { }

	public void AddMeshRenderer(SkinnedMeshRenderer 一一三丑一一丘丙东) { }

	public void AddMeshRenderer(Renderer 一一三丑一一丘丙东) { }

	public void AddMeshRenderer(MeshRenderer 一一三丑一一丘丙东) { }

	private void Awake() { }

	public void ClearAllRenderers() { }

	public IReadOnlyCollection<Renderer> get_Renderers() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void RemoveMeshRenderer(MeshRenderer 一一三丑一一丘丙东) { }

	public void RemoveMeshRenderer(SkinnedMeshRenderer 一一三丑一一丘丙东) { }

	public void RemoveMeshRenderer(Renderer 一一三丑一一丘丙东) { }

	public void SetMeshRenderers(IEnumerable<Renderer> 丟丈丗不丕丐下三下) { }

	private static string 不丘丛上丘三丙东丞(Transform 丗丛与丝丂丟业上丗) { }

	private void 丕丘专丞业上业丅丆(string 东上丛丆丏丐丈且与) { }

	private static bool 丝丐三丅丈丏丑丏万(Renderer 丕一不万丞三丗丛业) { }

	private void 丞且与东三丑丞丅丘() { }

}
