namespace Rilisoft;

[ExecuteInEditMode]
internal class FortItemSkyboxComponent : MonoBehaviour
{
	private Color 丑丛下丂丄丐专丅丟; //Field offset: 0x20
	private FogSettings 丞万七东丌下丗业丘; //Field offset: 0x30
	[SerializeField]
	private Color _ambientColor; //Field offset: 0x38
	[SerializeField]
	private FogSettings _fog; //Field offset: 0x48

	public FortItemSkyboxComponent() { }

	private void OnDisable() { }

	private void OnEnable() { }

}
