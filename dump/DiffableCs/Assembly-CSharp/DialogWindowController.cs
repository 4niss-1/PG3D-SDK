//Type is in global namespace

public class DialogWindowController : MonoBehaviour
{
	public static bool StateEnable; //Field offset: 0x0
	private IDisposable 三丟七东丝上东上丟; //Field offset: 0x20
	private bool 丞丘丌业世丛丛丞七; //Field offset: 0x28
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
	private Action 丟业业东丄丕丌丆丁; //Field offset: 0x58
	[CompilerGenerated]
	private Action 且丆丗丛丒丗三丙丛; //Field offset: 0x60

	public event Action 且丆丗丛丒丗三丙丛
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丟业业东丄丕丌丆丁
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	protected bool 业专丘丅丐丟东丑丛
	{
		 get { } //Length: 5
		 set { } //Length: 152
	}

	public DialogWindowController() { }

	[CompilerGenerated]
	public void add_OnCancelAction(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnOkAction(Action 丁丗世下七丒丑丏丒) { }

	private void Awake() { }

	public void CloseWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnCancelAction(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnOkAction(Action 丁丗世下七丒丑丏丒) { }

	public virtual void TryShowDialog(string 世业东丏三七丂丂丈 = null) { }

	protected virtual void 丁万丏丌丒丝丛丅上() { }

	protected virtual void 七丐丆丝丞丒丛丐丞(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	protected void 下丕丒丝丙丂丌丈丐(bool 丁丗世下七丒丑丏丒) { }

	protected bool 丑不与上丟一丙丈丁() { }

	protected void 丒世世与专丂丝万丂() { }

	protected virtual void 丕丟万上三丘丅丂丏(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	protected virtual void 丙与下丒丝丁专丈丂(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	protected void 丙丏丆丐丐丅与丌七() { }

}
