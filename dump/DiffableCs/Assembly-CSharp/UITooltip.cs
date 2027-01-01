//Type is in global namespace

[AddComponentMenu("NGUI/UI/Tooltip")]
public class UITooltip : MonoBehaviour
{
	protected static UITooltip 丅万丈丗丌下专丏丙; //Field offset: 0x0
	public Camera uiCamera; //Field offset: 0x20
	public UILabel text; //Field offset: 0x28
	public GameObject tooltipRoot; //Field offset: 0x30
	public UISprite background; //Field offset: 0x38
	public float appearSpeed; //Field offset: 0x40
	public bool scalingTransitions; //Field offset: 0x44
	protected GameObject 丅丟与丄丄丅丗不丄; //Field offset: 0x48
	protected Transform 丑上丁丞专丏下丘丝; //Field offset: 0x50
	protected float 丘丏一世且丏丏世丙; //Field offset: 0x58
	protected float 业一东业世上丑丏专; //Field offset: 0x5C
	protected Vector3 丑丄丘专丙丛丏丟丟; //Field offset: 0x60
	protected Vector3 丌丑且丈丈丙丛不丟; //Field offset: 0x6C
	protected UIWidget[] 不专与与万专丏丆丈; //Field offset: 0x78

	public static bool 与下一丟丌下丂丆业
	{
		 get { } //Length: 160
	}

	public UITooltip() { }

	private void Awake() { }

	public static bool get_isVisible() { }

	public static void Hide() { }

	private void OnDestroy() { }

	public static void Show(string 丄七丏丝万万丈三且) { }

	[Obsolete("Use UITooltip.Show instead")]
	public static void ShowText(string 丄七丏丝万万丈三且) { }

	protected virtual void Start() { }

	protected virtual void Update() { }

	protected virtual void 丆丅三三丂一丑丛丛(float 丝丁万丒七丄丈七丙) { }

	protected virtual void 丟丅丏下不丈丆丌丁(string 且丆丏七丄一丈丐丄) { }

}
