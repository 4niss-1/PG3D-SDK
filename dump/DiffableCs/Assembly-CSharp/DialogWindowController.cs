//Type is in global namespace

public class DialogWindowController : MonoBehaviour
{
	public static bool StateEnable; //Field offset: 0x0
	private IDisposable 一丑下丒丆丅丘丄丈; //Field offset: 0x20
	private bool 一丆丑三上丂丌丒丝; //Field offset: 0x28
	[SerializeField]
	protected GameObject backCollider; //Field offset: 0x30
	[SerializeField]
	protected UIButton cancelButton; //Field offset: 0x38
	[SerializeField]
	private GameObject loadingCircle; //Field offset: 0x40
	[SerializeField]
	protected UILabel messageLabel; //Field offset: 0x48
	[SerializeField]
	protected UIButton okButton; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丏一丛上且丘丆丞专; //Field offset: 0x58
	[CompilerGenerated]
	private Action 上丆业专不且丂万丁; //Field offset: 0x60

	public event Action 上丆业专不且丂万丁
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丏一丛上且丘丆丞专
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	protected bool 东丌丄丁不丆丘丟丄
	{
		 get { } //Length: 5
		 set { } //Length: 152
	}

	public DialogWindowController() { }

	[CompilerGenerated]
	public void add_OnCancelAction(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_OnOkAction(Action 丒丂丐丘丂三丅丐丕) { }

	private void Awake() { }

	public void CloseWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnCancelAction(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_OnOkAction(Action 丒丂丐丘丂三丅丐丕) { }

	public override void TryShowDialog(string 与丏丂万一丌不万丂 = null) { }

	protected void 丂世丁丝业三不东三() { }

	protected override void 万与丄丝丂与三丆丆() { }

	protected void 丐不丅丂不丗丌下业() { }

	protected void 丑不丌丝上一丂下丌(bool 丒丂丐丘丂三丅丐丕) { }

	protected bool 丑丑东与上丏下下专() { }

	protected override void 丗业丅业丒七业专世(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	protected override void 丕丛丅不与丌一专丛(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	protected override void 丝丂丕丆丂丈业丐丄(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

}
