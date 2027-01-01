//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Play Animation")]
[ExecuteInEditMode]
public class UIPlayAnimation : MonoBehaviour
{
	public static UIPlayAnimation current; //Field offset: 0x0
	public Animation target; //Field offset: 0x20
	public Animator animator; //Field offset: 0x28
	public string clipName; //Field offset: 0x30
	public 丒丂丁丙东丂东丑丘 trigger; //Field offset: 0x38
	public 丌丅丒七丏丙丁下丒 playDirection; //Field offset: 0x3C
	public bool resetOnPlay; //Field offset: 0x40
	public bool clearSelection; //Field offset: 0x41
	public 下丆丕万丐丈与东世 ifDisabledOnPlay; //Field offset: 0x44
	public 万与专丐丒丐七不上 disableWhenFinished; //Field offset: 0x48
	public List<EventDelegate> onFinished; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x58
	[HideInInspector]
	[SerializeField]
	private string callWhenFinished; //Field offset: 0x60
	private bool 一丐丟与丑三不下丂; //Field offset: 0x68
	private bool 专七与一丕丂丆丞万; //Field offset: 0x69
	private bool 丂不且不万上丗且丛; //Field offset: 0x6A

	private bool 丄丂丝专七丟且丑丈
	{
		 get { } //Length: 17
	}

	public UIPlayAnimation() { }

	private void Awake() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnDoubleClick() { }

	private void OnDrop(GameObject 七丙丛丕丘七且丒不) { }

	private void OnEnable() { }

	private void OnHover(bool 丏丏东东与三丈丒丏) { }

	private void OnPress(bool 七丕业不丒丂且丑丘) { }

	private void OnSelect(bool 丆下一三世丈丞丆东) { }

	public void Play(bool 丞丈专与专丄下一万) { }

	public void Play(bool 丞丈专与专丄下一万, bool 丗丅下且且丗丆丅三) { }

	public void PlayForward() { }

	public void PlayReverse() { }

	private void Start() { }

	private void 丁丒东丐丞丄丂丗一() { }

	private bool 丁丟丛丛业业丆丈丑() { }

	private void 丌丞且丈丅丛丂七丕() { }

	private void 世丌丘丒业丛丆丞丝() { }

	private void 丞丂丄一丙丘丂丁丐() { }

}
