//Type is in global namespace

[AddComponentMenu("NGUI/UI/Stretch")]
[ExecuteInEditMode]
public class UIStretch : MonoBehaviour
{
	internal enum 丙东一七丐丘与东专 : int
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		Both = 3,
		BasedOnHeight = 4,
		FillKeepingRatio = 5,
		FitInternalKeepingRatio = 6,
	}

	public Camera uiCamera; //Field offset: 0x20
	public GameObject container; //Field offset: 0x28
	public 丙东一七丐丘与东专 style; //Field offset: 0x30
	public bool runOnlyOnce; //Field offset: 0x34
	public Vector2 relativeSize; //Field offset: 0x38
	public Vector2 initialSize; //Field offset: 0x40
	public Vector2 borderPadding; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private UIWidget widgetContainer; //Field offset: 0x50
	private Transform 业专丑万丘丂丑世七; //Field offset: 0x58
	private UIWidget 丟专丞丆与丌丄且且; //Field offset: 0x60
	private UISprite 丗丗丄丈丝丄与专且; //Field offset: 0x68
	private UIPanel 三丌七一且与丝万丛; //Field offset: 0x70
	private UIRoot 丁专丛且丐东三丒丝; //Field offset: 0x78
	private Animation 丏丄丆下万丑丁丟丗; //Field offset: 0x80
	private Rect 不世丐与且丏丄世丘; //Field offset: 0x88
	private bool 丒专丝不世丞业丐万; //Field offset: 0x98

	public UIStretch() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 丌与世三七丅丒丗丒() { }

}
