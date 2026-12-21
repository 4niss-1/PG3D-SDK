//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Animation")]
[ExecuteInEditMode]
public class UIPlayAnimation : MonoBehaviour
{
	public static UIPlayAnimation current; //Field offset: 0x0
	public Animation target; //Field offset: 0x20
	public Animator animator; //Field offset: 0x28
	public string clipName; //Field offset: 0x30
	public 不丛与丛丐七丌丂丙 trigger; //Field offset: 0x38
	public 东丂丁丏专且上丙与 playDirection; //Field offset: 0x3C
	public bool resetOnPlay; //Field offset: 0x40
	public bool clearSelection; //Field offset: 0x41
	public 七丑上一丞业丅丏丆 ifDisabledOnPlay; //Field offset: 0x44
	public 三与丗丗丅且万一丞 disableWhenFinished; //Field offset: 0x48
	public List<EventDelegate> onFinished; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x58
	[HideInInspector]
	[SerializeField]
	private string callWhenFinished; //Field offset: 0x60
	private bool 丒专丝不世丞业丐万; //Field offset: 0x68
	private bool 丂丑世与三丁丒丆一; //Field offset: 0x69
	private bool 丞上丅丒丌丗丆业东; //Field offset: 0x6A

	private bool 丞且丈三七万丏丄丄
	{
		private get { } //Length: 17
	}

	public UIPlayAnimation() { }

	private void Awake() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnDoubleClick() { }

	private void OnDrop(GameObject 东丂东下丂与下丂与) { }

	private void OnEnable() { }

	private void OnHover(bool 丙上下丏且上万丗上) { }

	private void OnPress(bool 丘丟七丘一一丏丝业) { }

	private void OnSelect(bool 万不三万丈东丙丏丗) { }

	public void Play(bool 上丗丌万一且丘丝丈) { }

	public void Play(bool 上丗丌万一且丘丝丈, bool 东业世专与丁七三且) { }

	public void PlayForward() { }

	public void PlayReverse() { }

	private void Start() { }

	private bool 丄万丛丛丆丆丛丗丕() { }

	private void 三与专不不一丆丒上() { }

	private void 丌世一丞丅丞丗专世() { }

	private void 且且丈七丑业丗不丝() { }

	private void 丞丟三东丅丛下上丒() { }

}
