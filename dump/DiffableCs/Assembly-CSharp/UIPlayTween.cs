//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Tween")]
[ExecuteInEditMode]
public class UIPlayTween : MonoBehaviour
{
	public static UIPlayTween current; //Field offset: 0x0
	public GameObject tweenTarget; //Field offset: 0x20
	public int tweenGroup; //Field offset: 0x28
	public 丒丂丁丙东丂东丑丘 trigger; //Field offset: 0x2C
	public 丌丅丒七丏丙丁下丒 playDirection; //Field offset: 0x30
	public bool resetOnPlay; //Field offset: 0x34
	public bool resetIfDisabled; //Field offset: 0x35
	public 下丆丕万丐丈与东世 ifDisabledOnPlay; //Field offset: 0x38
	public 万与专丐丒丐七不上 disableWhenFinished; //Field offset: 0x3C
	public bool includeChildren; //Field offset: 0x40
	public List<EventDelegate> onFinished; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private string callWhenFinished; //Field offset: 0x58
	private UITweener[] 丛东丙世丐丗丆丟丂; //Field offset: 0x60
	private bool 一丐丟与丑三不下丂; //Field offset: 0x68
	private int 三丗丈业东下一丅丞; //Field offset: 0x6C
	private bool 专七与一丕丂丆丞万; //Field offset: 0x70
	private UIToggle 丄丏且与丆丗丙专丏; //Field offset: 0x78

	public UIPlayTween() { }

	private void Awake() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnDoubleClick() { }

	private void OnEnable() { }

	private void OnHover(bool 丏丏东东与三丈丒丏) { }

	private void OnPress(bool 七丕业不丒丂且丑丘) { }

	private void OnSelect(bool 丆下一三世丈丞丆东) { }

	public void Play(bool 丞丈专与专丄下一万) { }

	private void Start() { }

	private void Update() { }

	private void 丁丒东丐丞丄丂丗一() { }

	private void 丌丞且丈丅丛丂七丕() { }

	private void 世丌丘丒业丛丆丞丝() { }

	private void 丞丂丄一丙丘丂丁丐() { }

}
