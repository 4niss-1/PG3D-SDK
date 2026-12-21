//Type is in global namespace

[RequireComponent(typeof(UISprite))]
[RequireComponent(typeof(UIToggle))]
public class RilisoftAlphaToggle : MonoBehaviour
{
	private UIToggle 且丂丘万下丂丙不丌; //Field offset: 0x20
	private UISprite 丘丞三万丐丝丅丏一; //Field offset: 0x28
	[Range(0, 1)]
	public float alphaOffState; //Field offset: 0x30
	[Range(0, 1)]
	public float alphaOnState; //Field offset: 0x34

	public RilisoftAlphaToggle() { }

	public void OnAlphaChange() { }

	private void OnDestroy() { }

	private void Start() { }

}
