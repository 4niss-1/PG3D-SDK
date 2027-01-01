//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Forward Events (Legacy)")]
public class UIForwardEvents : MonoBehaviour
{
	public GameObject target; //Field offset: 0x20
	public bool onHover; //Field offset: 0x28
	public bool onPress; //Field offset: 0x29
	public bool onClick; //Field offset: 0x2A
	public bool onDoubleClick; //Field offset: 0x2B
	public bool onSelect; //Field offset: 0x2C
	public bool onDrag; //Field offset: 0x2D
	public bool onDrop; //Field offset: 0x2E
	public bool onSubmit; //Field offset: 0x2F
	public bool onScroll; //Field offset: 0x30

	public UIForwardEvents() { }

	private void OnClick() { }

	private void OnDoubleClick() { }

	private void OnDrag(Vector2 丝丛丑七丝丁丌三世) { }

	private void OnDrop(GameObject 七丙丛丕丘七且丒不) { }

	private void OnHover(bool 丏丏东东与三丈丒丏) { }

	private void OnPress(bool 丅丒上丆丈丂业不丘) { }

	private void OnScroll(float 丝丛丑七丝丁丌三世) { }

	private void OnSelect(bool 丅万丈万丑丝丄丛丞) { }

	private void OnSubmit() { }

}
