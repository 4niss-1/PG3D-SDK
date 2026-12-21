//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Drag Object")]
[ExecuteInEditMode]
public class UIDragObject : MonoBehaviour
{
	internal enum 丐丆不丟丛丗丂丌专 : int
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
	public 丐丆不丟丛丗丂丌专 dragEffect; //Field offset: 0x48
	public float momentumAmount; //Field offset: 0x4C
	[SerializeField]
	protected Vector3 scale; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private float scrollWheelFactor; //Field offset: 0x5C
	private Plane 丁丗丞丝丛业丟丌丁; //Field offset: 0x60
	private Vector3 丞丞丞丆下不万丙丟; //Field offset: 0x70
	private Vector3 专丌丁三丒丝丑世丁; //Field offset: 0x7C
	private Vector3 一丄丑丑丒丌不万丛; //Field offset: 0x88
	private Vector3 丅丌丄不丑丆专七丘; //Field offset: 0x94
	private Bounds 专丈丛丟丈东不丆丌; //Field offset: 0xA0
	private int 三与丏且三下上三丙; //Field offset: 0xB8
	private bool 丒专丝不世丞业丐万; //Field offset: 0xBC
	private bool 丕丗业丄丛专丟丕丆; //Field offset: 0xBD

	public Vector3 丗丘东丛丞丂与万丁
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

	private void OnDrag(Vector2 世丙丅丙业丛七丆上) { }

	private void OnEnable() { }

	private void OnPress(bool 东丕与丒丅不丟丈上) { }

	private void OnScroll(float 世丙丅丙业丛七丆上) { }

	public void set_dragMovement(Vector3 丒丂丐丘丂三丅丐丕) { }

	private void 丌丂丄丄丙丗丆丝专() { }

	private void 丗丞丝与一东丂七丂(Vector3 丂丏且丐一丙丕丒专) { }

	private void 且丆丐上丘丙丝专丘() { }

}
