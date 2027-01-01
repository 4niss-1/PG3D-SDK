namespace Rilisoft;

[ExecuteInEditMode]
internal class LobbyItemSkyboxComponent : MonoBehaviour
{
	private Color 丑丛下丂丄丐专丅丟; //Field offset: 0x20
	private FogSettings 丞万七东丌下丗业丘; //Field offset: 0x30
	[SerializeField]
	private List<GameObject> _listObjectsInLobby; //Field offset: 0x38
	[SerializeField]
	private List<GameObject> _listObjectsInPolygon; //Field offset: 0x40
	[SerializeField]
	private Color _ambientColor; //Field offset: 0x48
	[SerializeField]
	private FogSettings _fog; //Field offset: 0x58

	public LobbyItemSkyboxComponent() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void 丌丆丅丛不丛一下下(bool 丅丟丂专与业三丕丕) { }

}
