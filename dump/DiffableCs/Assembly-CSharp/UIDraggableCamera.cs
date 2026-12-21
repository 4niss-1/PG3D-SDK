//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Draggable Camera")]
[RequireComponent(typeof(Camera))]
public class UIDraggableCamera : MonoBehaviour
{
	public Transform rootForBounds; //Field offset: 0x20
	public Vector2 scale; //Field offset: 0x28
	public float scrollWheelFactor; //Field offset: 0x30
	public 丐丆不丟丛丗丂丌专 dragEffect; //Field offset: 0x34
	public bool smoothDragStart; //Field offset: 0x38
	public float momentumAmount; //Field offset: 0x3C
	private Camera 丅业丂不丄丌丐丞三; //Field offset: 0x40
	private Transform 业专丑万丘丂丑世七; //Field offset: 0x48
	private bool 丕丗业丄丛专丟丕丆; //Field offset: 0x50
	private Vector2 一丄丑丑丒丌不万丛; //Field offset: 0x54
	private Bounds 专丈丛丟丈东不丆丌; //Field offset: 0x5C
	private float 丅丌丄不丑丆专七丘; //Field offset: 0x74
	private UIRoot 丁专丛且丐东三丒丝; //Field offset: 0x78
	private bool 业七专丂丒上丏且丏; //Field offset: 0x80

	public Vector2 丒不东不万世七丞丛
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public UIDraggableCamera() { }

	public bool ConstrainToBounds(bool 丐丛东东丗丁丟上东) { }

	public void Drag(Vector2 世丙丅丙业丛七丆上) { }

	public Vector2 get_currentMomentum() { }

	public void Press(bool 丘丟七丘一一丏丝业) { }

	public void Scroll(float 世丙丅丙业丛七丆上) { }

	public void set_currentMomentum(Vector2 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	private void Update() { }

	private Vector3 丅丛七丒丁丙东丁丙() { }

}
