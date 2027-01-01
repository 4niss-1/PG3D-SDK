//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Draggable Camera")]
[RequireComponent(typeof(Camera))]
public class UIDraggableCamera : MonoBehaviour
{
	public Transform rootForBounds; //Field offset: 0x20
	public Vector2 scale; //Field offset: 0x28
	public float scrollWheelFactor; //Field offset: 0x30
	public 丐丗丙丅七专世上上 dragEffect; //Field offset: 0x34
	public bool smoothDragStart; //Field offset: 0x38
	public float momentumAmount; //Field offset: 0x3C
	private Camera 专丂丕丕丁专一上东; //Field offset: 0x40
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0x48
	private bool 且丁丂丗丌与丘丕丙; //Field offset: 0x50
	private Vector2 丁不一丆丗丁丝丐专; //Field offset: 0x54
	private Bounds 三丞上丂东丐世七万; //Field offset: 0x5C
	private float 不东世丂且上一世丗; //Field offset: 0x74
	private UIRoot 业丌业与丛丙丁丂丐; //Field offset: 0x78
	private bool 下丈七一丞三不万丙; //Field offset: 0x80

	public Vector2 世丆东世丌且世东专
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public UIDraggableCamera() { }

	public bool ConstrainToBounds(bool 专丝万丏丏上上丑世) { }

	public void Drag(Vector2 丝丛丑七丝丁丌三世) { }

	public Vector2 get_currentMomentum() { }

	public void Press(bool 七丕业不丒丂且丑丘) { }

	public void Scroll(float 丝丛丑七丝丁丌三世) { }

	public void set_currentMomentum(Vector2 丁丗世下七丒丑丏丒) { }

	private void Start() { }

	private void Update() { }

	private Vector3 丝丌业与丄与丑丗丞() { }

}
