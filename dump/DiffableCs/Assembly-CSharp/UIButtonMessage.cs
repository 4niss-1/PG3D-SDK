//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Button Message (Legacy)")]
public class UIButtonMessage : MonoBehaviour
{
	internal enum 不丛与丛丐七丌丂丙 : int
	{
		OnClick = 0,
		OnMouseOver = 1,
		OnMouseOut = 2,
		OnPress = 3,
		OnRelease = 4,
		OnDoubleClick = 5,
	}

	public GameObject target; //Field offset: 0x20
	public string functionName; //Field offset: 0x28
	public 不丛与丛丐七丌丂丙 trigger; //Field offset: 0x30
	public bool includeChildren; //Field offset: 0x34
	private bool 丒专丝不世丞业丐万; //Field offset: 0x35

	public UIButtonMessage() { }

	private void OnClick() { }

	private void OnDoubleClick() { }

	private void OnEnable() { }

	private void OnHover(bool 丙上下丏且上万丗上) { }

	private void OnPress(bool 丘丟七丘一一丏丝业) { }

	private void OnSelect(bool 万不三万丈东丙丏丗) { }

	private void Start() { }

	private void 丕丈丘业丟丛上东一() { }

}
