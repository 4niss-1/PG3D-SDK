//Type is in global namespace

public class GadgetWeaponPanelButton : PGBehaviour
{
	private static GadgetWeaponPanelButton 丟丛且万丗不丆丟丄; //Field offset: 0x0
	public int gadgetId; //Field offset: 0x50
	[HideInInspector]
	public Rect zoneRect; //Field offset: 0x54
	protected bool 丕丏东丈丘丏东丏一; //Field offset: 0x64
	protected bool 丛丗丑丌丛业丌丌与; //Field offset: 0x65
	protected bool 丁丗与丏丞世与丘一; //Field offset: 0x66
	protected TouchPadController 世一不与东丌不丂丛; //Field offset: 0x68
	public Action<bool> onPressed; //Field offset: 0x70
	public Action onClick; //Field offset: 0x78
	protected StateHolder 丟业丗丈丒业一丙丞; //Field offset: 0x80
	protected float 万丗专丄丝一东丘丕; //Field offset: 0x88
	protected UISprite 丒丟丞万丁业万丞七; //Field offset: 0x90
	protected bool 丒丙丟丏与万丂丒一; //Field offset: 0x98
	protected bool 丛东世丟丟丞东上丆; //Field offset: 0x99
	public UISprite duration; //Field offset: 0xA0
	public UISprite cooldown; //Field offset: 0xA8
	public GameObject cooldownEnds; //Field offset: 0xB0
	public GameObject blockGrey; //Field offset: 0xB8
	[SerializeField]
	private UIBasicSprite gadgetIcon; //Field offset: 0xC0
	private 东三专丂与与丂丅丞 万丆且一业上丗专三; //Field offset: 0xC8
	private bool 丑丕丈七万下丑丐世; //Field offset: 0xD0
	private bool 丒丆上丂东丌下丛丙; //Field offset: 0xD1
	private bool 丞丄丏丘丞一七专丁; //Field offset: 0xD2
	private GadgetCategory 万下专三丟丗与丒丗; //Field offset: 0xD4
	public GameObject cantUseGadgetObj; //Field offset: 0xD8
	private int 且三业丒三丂上丈一; //Field offset: 0xE0
	[HideInInspector]
	public bool canShowSniperHint; //Field offset: 0xE4
	private GameObject 一丛丝丟且七专丘丐; //Field offset: 0xE8
	private UIBasicSprite 与丝丝丄一三万丈丆; //Field offset: 0xF0
	private bool 下丌万万丐丁下与与; //Field offset: 0xF8
	private 世业上丟七世丑万世 丞不七丆万万一专丒; //Field offset: 0x100

	public bool 七丕业不丒丂且丑丘
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丄不丞丂七丐丐丗丟
	{
		 get { } //Length: 119
	}

	private UIBasicSprite 上东东丆下丈丁丞丁
	{
		 get { } //Length: 225
	}

	public GadgetWeaponPanelButton() { }

	private void Awake() { }

	public void ButtonUpdate() { }

	public bool CanPress() { }

	public void DeactivateGadgetButton() { }

	public UIBasicSprite get_GadgetIcon() { }

	public bool get_isPressed() { }

	public bool IsActive() { }

	public virtual bool IsVisualBlock() { }

	public virtual void OnClick() { }

	private void OnEnable() { }

	public bool OnPress(bool 丈丗丆丈上丆丕丅且) { }

	public void OnPressed(bool 丏丅丂世下丅丑东丝) { }

	public bool Press(bool 丈丗丆丈上丆丕丅且) { }

	public void Reset() { }

	public void RestartCooldownGadget() { }

	public virtual void SetEnabled(bool 业专丅专丂丙丘丁丐) { }

	public virtual void SetGreenBlink(bool 业专丅专丂丙丘丁丐) { }

	public virtual void SetPressed(bool 丏丅丂世下丅丑东丝) { }

	public virtual void SetRedBlink(bool 业专丅专丂丙丘丁丐) { }

	private void Update() { }

	private UIBasicSprite 七万下丑专丂丟丆丘() { }

	private void 三上下丌丂世世丄丞() { }

	private void 专七丆下丏丏丄丌丙() { }

	private void 丝丏上业丒且上丞丌() { }

}
