//Type is in global namespace

public class FireTouchButton : TouchButtonDelayed
{
	private static FireTouchButton 不丞丘上丆丆丙一上; //Field offset: 0x0
	public GameObject bulletIcon; //Field offset: 0xB0
	public GameObject swordIcon; //Field offset: 0xB8
	public GameObject repairIcon; //Field offset: 0xC0
	public UITexture shootTime; //Field offset: 0xC8
	[SerializeField]
	private GameObject animation; //Field offset: 0xD0
	[SerializeField]
	private GameObject gamepadTip; //Field offset: 0xD8
	private UITexture 三丄上丂万下丞丌三; //Field offset: 0xE0
	private StateHolder 丌不丝丟下丅一丄丙; //Field offset: 0xE8
	private bool 丗丛丗丐丕丞东丄业; //Field offset: 0xF0

	public FireTouchButton() { }

	public virtual void ButtonUpdate() { }

	public virtual bool CanPress() { }

	public virtual bool IsActive() { }

	public virtual bool IsVisualBlock() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetMeeleIcon(bool 专丁万丌丙东丄丆下) { }

	public virtual void SetPressed(bool 丌业且丟丕业丏丕丏) { }

	private void Start() { }

	internal bool 七丛丆丅丅一业丞丄() { }

	internal bool 丆丒丅丌丕不丞与丟() { }

	private void 丐丛丘一一丂丁与丝() { }

	private bool 专丞丗三丙丒丌世世() { }

	private void 丗专专丙专丘丕一丛(不丐丕丌丑丕万东丈 丌且丁丘丈丗丅丒丅, 丘且丄丗三万丘丑丗 丑丈丈丂丄丟东丁丄) { }

	private void 丝东丆丝不专丒丈与(ControlGUIState 且专丆丑与丂丟不与) { }

}
