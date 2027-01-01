//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag Scroll View")]
public class UIDragScrollView : MonoBehaviour
{
	public UIScrollView scrollView; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private UIScrollView draggablePanel; //Field offset: 0x28
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0x30
	private UIScrollView 不东世丂且上一世丗; //Field offset: 0x38
	private bool 丌丟丑丅丏丑东丌丕; //Field offset: 0x40
	private bool 一丐丟与丑三不下丂; //Field offset: 0x41

	public UIDragScrollView() { }

	private void OnDisable() { }

	private void OnDrag(Vector2 丝丛丑七丝丁丌三世) { }

	private void OnEnable() { }

	public void OnPan(Vector2 丝丛丑七丝丁丌三世) { }

	private void OnPress(bool 丅丒上丆丈丂业不丘) { }

	public void OnScroll(float 丝丛丑七丝丁丌三世) { }

	public void OnScrollStick(Vector2 丝丛丑七丝丁丌三世) { }

	private void Start() { }

	private void 不丒丂丝且丘丐丐丂() { }

}
