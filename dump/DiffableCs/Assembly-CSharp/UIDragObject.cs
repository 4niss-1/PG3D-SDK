//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag Object")]
[ExecuteInEditMode]
public class UIDragObject : MonoBehaviour
{
	public enum 丐丗丙丅七专世上上
	{
		None = 0,
		Momentum = 1,
		MomentumAndSpring = 2,
	}

	public Transform target; //Field offset: 0x20
	public UIPanel panelRegion; //Field offset: 0x28
	public Vector3 scrollMomentum; //Field offset: 0x30
	public bool restrictWithinPanel; //Field offset: 0x3C
	public UIRect contentRect; //Field offset: 0x40
	public 丐丗丙丅七专世上上 dragEffect; //Field offset: 0x48
	public float momentumAmount; //Field offset: 0x4C
	[SerializeField]
	protected Vector3 scale; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private float scrollWheelFactor; //Field offset: 0x5C
	private Plane 丆丐丌丟下丂三丕丙; //Field offset: 0x60
	private Vector3 与丛丌一万世丄丌三; //Field offset: 0x70
	private Vector3 丞丟专业万万丗丈不; //Field offset: 0x7C
	private Vector3 丁不一丆丗丁丝丐专; //Field offset: 0x88
	private Vector3 不东世丂且上一世丗; //Field offset: 0x94
	private Bounds 三丞上丂东丐世七万; //Field offset: 0xA0
	private int 丟不丏下丟丗丆丂东; //Field offset: 0xB8
	private bool 一丐丟与丑三不下丂; //Field offset: 0xBC
	private bool 且丁丂丗丌与丘丕丙; //Field offset: 0xBD

	public Vector3 丄且丄丅专不万丐丈
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public UIDragObject() { }

	public void CancelMovement() { }

	public void CancelSpring() { }

	public Vector3 get_dragMovement() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnDrag(Vector2 丝丛丑七丝丁丌三世) { }

	private void OnEnable() { }

	private void OnPress(bool 丅丒上丆丈丂业不丘) { }

	private void OnScroll(float 丝丛丑七丝丁丌三世) { }

	public void set_dragMovement(Vector3 丁丗世下七丒丑丏丒) { }

	private void 一七丁丐丅七三三三(Vector3 丁专一丐丙丒丂业业) { }

	private void 一不丈万不丟丄丛丛() { }

	private void 丅丏世丒丗下丂东丝() { }

}
