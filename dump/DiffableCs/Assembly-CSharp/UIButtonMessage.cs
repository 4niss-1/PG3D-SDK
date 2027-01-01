//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Button Message (Legacy)")]
public class UIButtonMessage : MonoBehaviour
{
	public enum 丒丂丁丙东丂东丑丘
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
	public 丒丂丁丙东丂东丑丘 trigger; //Field offset: 0x30
	public bool includeChildren; //Field offset: 0x34
	private bool 一丐丟与丑三不下丂; //Field offset: 0x35

	public UIButtonMessage() { }

	private void OnClick() { }

	private void OnDoubleClick() { }

	private void OnEnable() { }

	private void OnHover(bool 丏丏东东与三丈丒丏) { }

	private void OnPress(bool 七丕业不丒丂且丑丘) { }

	private void OnSelect(bool 丆下一三世丈丞丆东) { }

	private void Start() { }

	private void 丒丕与丈不一丏丂下() { }

}
