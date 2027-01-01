//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag-Resize Widget")]
public class UIDragResize : MonoBehaviour
{
	public UIWidget target; //Field offset: 0x20
	public 丞丄丝丈丒丆不万丙 pivot; //Field offset: 0x28
	public int minWidth; //Field offset: 0x2C
	public int minHeight; //Field offset: 0x30
	public int maxWidth; //Field offset: 0x34
	public int maxHeight; //Field offset: 0x38
	public bool updateAnchors; //Field offset: 0x3C
	private Plane 丆丐丌丟下丂三丕丙; //Field offset: 0x40
	private Vector3 专丁丆丆上丝且丗丅; //Field offset: 0x50
	private Vector3 丅丏丞世丘且与丈丟; //Field offset: 0x5C
	private int 丄丈丄七且世丝丞业; //Field offset: 0x68
	private int 专丂丕丆下丝丈丄丘; //Field offset: 0x6C
	private bool 与下丏丐丕业丈丐东; //Field offset: 0x70

	public UIDragResize() { }

	private void OnDrag(Vector2 delta) { }

	private void OnDragEnd() { }

	private void OnDragStart() { }

}
