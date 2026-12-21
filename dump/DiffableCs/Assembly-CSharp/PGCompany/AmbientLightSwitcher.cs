namespace PGCompany;

internal sealed class AmbientLightSwitcher : PGBehaviour
{
	[SerializeField]
	private bool _fog; //Field offset: 0x50
	[SerializeField]
	private Color _ambientLight; //Field offset: 0x54
	private 万丈三丝丞丄丅丝丗 不丑丛与丘丐东丆丟; //Field offset: 0x68

	public AmbientLightSwitcher() { }

	private void OnDisable() { }

	private void OnEnable() { }

}
