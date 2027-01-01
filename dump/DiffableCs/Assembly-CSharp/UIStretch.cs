//Type is in global namespace

[AddComponentMenu("NGUI/UI/Stretch")]
[ExecuteInEditMode]
public class UIStretch : MonoBehaviour
{
	public enum 丂丂丝丈丙东丆丛丘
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
	public 丂丂丝丈丙东丆丛丘 style; //Field offset: 0x30
	public bool runOnlyOnce; //Field offset: 0x34
	public Vector2 relativeSize; //Field offset: 0x38
	public Vector2 initialSize; //Field offset: 0x40
	public Vector2 borderPadding; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private UIWidget widgetContainer; //Field offset: 0x50
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0x58
	private UIWidget 七世业上丂万丁丆丄; //Field offset: 0x60
	private UISprite 丛三丞丗与丆丒一一; //Field offset: 0x68
	private UIPanel 丁丁丞下丈丁丝丕丒; //Field offset: 0x70
	private UIRoot 业丌业与丛丙丁丂丐; //Field offset: 0x78
	private Animation 丅专丂七丆上丐万丁; //Field offset: 0x80
	private Rect 业丁丄丁丏丗丅丐三; //Field offset: 0x88
	private bool 一丐丟与丑三不下丂; //Field offset: 0x98

	public UIStretch() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 丒丑丝丕丞不七世丛() { }

}
