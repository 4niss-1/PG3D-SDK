namespace UniqueEffects.Outline;

[DisallowMultipleComponent]
public sealed class CharacterDepthPrepassComponent : MonoBehaviour
{
	[SerializeField]
	private List<Renderer> renderers; //Field offset: 0x20
	private readonly HashSet<Renderer> 丅丌世丝丛丅万上丈; //Field offset: 0x28

	public IReadOnlyCollection<Renderer> 丘丂业业丄丘下丗丈
	{
		 get { } //Length: 5
	}

	public CharacterDepthPrepassComponent() { }

	public void ClearAllRenderers() { }

	public IReadOnlyCollection<Renderer> get_Renderers() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void SetMeshRenderers(IEnumerable<Renderer> 丘丁不丁丙万丐丛且) { }

	private void 与业丅且专下丆一与() { }

}
