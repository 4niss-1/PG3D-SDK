namespace PGCompany;

internal sealed class AmbientLightSwitcher : PGBehaviour
{
	[SerializeField]
	private bool _fog; //Field offset: 0x50
	[SerializeField]
	private Color _ambientLight; //Field offset: 0x54
	private 丛丙东丆丙丄丄丝丐 丄丄丁丘丆一丑丐丘; //Field offset: 0x68

	public AmbientLightSwitcher() { }

	private void OnDisable() { }

	private void OnEnable() { }

}
