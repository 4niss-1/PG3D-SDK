//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Tween")]
[ExecuteInEditMode]
public class UIPlayTween : MonoBehaviour
{
	public static UIPlayTween current; //Field offset: 0x0
	public GameObject tweenTarget; //Field offset: 0x20
	public int tweenGroup; //Field offset: 0x28
	public 不丛与丛丐七丌丂丙 trigger; //Field offset: 0x2C
	public 东丂丁丏专且上丙与 playDirection; //Field offset: 0x30
	public bool resetOnPlay; //Field offset: 0x34
	public bool resetIfDisabled; //Field offset: 0x35
	public 七丑上一丞业丅丏丆 ifDisabledOnPlay; //Field offset: 0x38
	public 三与丗丗丅且万一丞 disableWhenFinished; //Field offset: 0x3C
	public bool includeChildren; //Field offset: 0x40
	public List<EventDelegate> onFinished; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private string callWhenFinished; //Field offset: 0x58
	private UITweener[] 东丆丒且与丌丗下丗; //Field offset: 0x60
	private bool 丒专丝不世丞业丐万; //Field offset: 0x68
	private int 上丗丏专丌业丟专丞; //Field offset: 0x6C
	private bool 丂丑世与三丁丒丆一; //Field offset: 0x70
	private UIToggle 丁丝业丗丌丂丑专专; //Field offset: 0x78

	public UIPlayTween() { }

	private void Awake() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnDoubleClick() { }

	private void OnEnable() { }

	private void OnHover(bool 丙上下丏且上万丗上) { }

	private void OnPress(bool 丘丟七丘一一丏丝业) { }

	private void OnSelect(bool 万不三万丈东丙丏丗) { }

	public void Play(bool 上丗丌万一且丘丝丈) { }

	private void Start() { }

	private void Update() { }

	private void 三与专不不一丆丒上() { }

	private void 丌世一丞丅丞丗专世() { }

	private void 且且丈七丑业丗不丝() { }

	private void 丞丟三东丅丛下上丒() { }

}
