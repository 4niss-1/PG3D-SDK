//Type is in global namespace

[RequireComponent(typeof(UISprite))]
[RequireComponent(typeof(UIToggle))]
public class RilisoftAlphaToggle : MonoBehaviour
{
	private UIToggle 丒丏丂东万东丏三丁; //Field offset: 0x20
	private UISprite 丞丑丅丕丘丌不丛丈; //Field offset: 0x28
	[Range(0, 1)]
	public float alphaOffState; //Field offset: 0x30
	[Range(0, 1)]
	public float alphaOnState; //Field offset: 0x34

	public RilisoftAlphaToggle() { }

	public void OnAlphaChange() { }

	private void OnDestroy() { }

	private void Start() { }

}
