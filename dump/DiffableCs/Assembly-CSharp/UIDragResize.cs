//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag-Resize Widget")]
public class UIDragResize : MonoBehaviour
{
	public UIWidget target; //Field offset: 0x20
	public 丗与丙丏且丌丛丛丅 pivot; //Field offset: 0x28
	public int minWidth; //Field offset: 0x2C
	public int minHeight; //Field offset: 0x30
	public int maxWidth; //Field offset: 0x34
	public int maxHeight; //Field offset: 0x38
	public bool updateAnchors; //Field offset: 0x3C
	private Plane 丁丗丞丝丛业丟丌丁; //Field offset: 0x40
	private Vector3 万丁丌丟丏丄丐东丈; //Field offset: 0x50
	private Vector3 一丏丗万丑丘丏万上; //Field offset: 0x5C
	private int 丗丆丁不丕丒丅丏丕; //Field offset: 0x68
	private int 丏丙丟丅丁丝七丛丁; //Field offset: 0x6C
	private bool 丅丞业丗业下丕丆三; //Field offset: 0x70

	public UIDragResize() { }

	private void OnDrag(Vector2 delta) { }

	private void OnDragEnd() { }

	private void OnDragStart() { }

}
