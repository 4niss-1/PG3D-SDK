//Type is in global namespace

[AddComponentMenu("NGUI/UI/Anchor")]
[ExecuteInEditMode]
public class UIAnchor : MonoBehaviour
{
	public enum 下丅上丆丁专丈丕丈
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
	public 下丅上丆丁专丈丕丈 side; //Field offset: 0x30
	public bool runOnlyOnce; //Field offset: 0x34
	public Vector2 relativeOffset; //Field offset: 0x38
	public Vector2 pixelOffset; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private UIWidget widgetContainer; //Field offset: 0x48
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0x50
	private Animation 丅专丂七丆上丐万丁; //Field offset: 0x58
	private Rect 业丁丄丁丏丗丅丐三; //Field offset: 0x60
	private UIRoot 业丌业与丛丙丁丂丐; //Field offset: 0x70
	private bool 一丐丟与丑三不下丂; //Field offset: 0x78

	public UIAnchor() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 丒丑丝丕丞不七世丛() { }

}
