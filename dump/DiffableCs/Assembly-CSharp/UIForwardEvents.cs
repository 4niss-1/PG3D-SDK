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

	private void OnDrag(Vector2 世丙丅丙业丛七丆上) { }

	private void OnDrop(GameObject 东丂东下丂与下丂与) { }

	private void OnHover(bool 丙上下丏且上万丗上) { }

	private void OnPress(bool 东丕与丒丅不丟丈上) { }

	private void OnScroll(float 世丙丅丙业丛七丆上) { }

	private void OnSelect(bool 丝下丟专且业丆丌丕) { }

	private void OnSubmit() { }

}
