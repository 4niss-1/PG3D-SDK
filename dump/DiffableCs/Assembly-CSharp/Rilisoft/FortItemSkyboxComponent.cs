namespace Rilisoft;

[ExecuteInEditMode]
internal class FortItemSkyboxComponent : MonoBehaviour
{
	private Color 丘不丞且与丝一一三; //Field offset: 0x20
	private FogSettings 与丑丛丗丂丟丆一丅; //Field offset: 0x30
	[SerializeField]
	private Color _ambientColor; //Field offset: 0x38
	[SerializeField]
	private FogSettings _fog; //Field offset: 0x48

	public FortItemSkyboxComponent() { }

	private void OnDisable() { }

	private void OnEnable() { }

}
