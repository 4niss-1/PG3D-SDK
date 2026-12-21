//Type is in global namespace

[AddComponentMenu("NGUI/UI/Anchor")]
[ExecuteInEditMode]
public class UIAnchor : MonoBehaviour
{
	internal enum 业七丙丈丑三丞丌上 : int
	{
		BottomLeft = 0,
		Left = 1,
		TopLeft = 2,
		Top = 3,
		TopRight = 4,
		Right = 5,
		BottomRight = 6,
		Bottom = 7,
		Center = 8,
	}

	public Camera uiCamera; //Field offset: 0x20
	public GameObject container; //Field offset: 0x28
	public 业七丙丈丑三丞丌上 side; //Field offset: 0x30
	public bool runOnlyOnce; //Field offset: 0x34
	public Vector2 relativeOffset; //Field offset: 0x38
	public Vector2 pixelOffset; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private UIWidget widgetContainer; //Field offset: 0x48
	private Transform 业专丑万丘丂丑世七; //Field offset: 0x50
	private Animation 丏丄丆下万丑丁丟丗; //Field offset: 0x58
	private Rect 不世丐与且丏丄世丘; //Field offset: 0x60
	private UIRoot 丁专丛且丐东三丒丝; //Field offset: 0x70
	private bool 丒专丝不世丞业丐万; //Field offset: 0x78

	public UIAnchor() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 丌与世三七丅丒丗丒() { }

}
