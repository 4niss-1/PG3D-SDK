namespace UniqueEffects.Outline;

public sealed class OutlineEffectComponent : MonoBehaviour
{
	public Color color; //Field offset: 0x20
	[SerializeField]
	private bool debugLogging; //Field offset: 0x30
	[SerializeField]
	private List<Renderer> renderers; //Field offset: 0x38
	private readonly HashSet<Renderer> 丅丌世丝丛丅万上丈; //Field offset: 0x40

	public IReadOnlyCollection<Renderer> 丘丂业业丄丘下丗丈
	{
		 get { } //Length: 5
	}

	public OutlineEffectComponent() { }

	public void AddMeshRenderer(SkinnedMeshRenderer 丘上丁一丒丙丟上三) { }

	public void AddMeshRenderer(Renderer 丘上丁一丒丙丟上三) { }

	public void AddMeshRenderer(MeshRenderer 丘上丁一丒丙丟上三) { }

	private void Awake() { }

	public void ClearAllRenderers() { }

	public IReadOnlyCollection<Renderer> get_Renderers() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void RemoveMeshRenderer(MeshRenderer 丘上丁一丒丙丟上三) { }

	public void RemoveMeshRenderer(SkinnedMeshRenderer 丘上丁一丒丙丟上三) { }

	public void RemoveMeshRenderer(Renderer 丘上丁一丒丙丟上三) { }

	public void SetMeshRenderers(IEnumerable<Renderer> 丘丁不丁丙万丐丛且) { }

	private void 三世业丌丏下丁丝丘(string 丛丘东丘丑丏丝丆丛) { }

	private void 与业丅且专下丆一与() { }

	private static bool 丒丟丞一丝上丆丌业(Renderer 下丝东上丁且丄上不) { }

	private static string 世丒丑丏丈丝专丟丒(Transform 世丐不世不东万丘丈) { }

}
