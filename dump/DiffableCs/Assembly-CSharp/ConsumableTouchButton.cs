//Type is in global namespace

public class ConsumableTouchButton : TouchButton
{
	private static ConsumableTouchButton 丕丛丐七专一不业丘; //Field offset: 0x0
	public UITexture duration; //Field offset: 0x88
	public UITexture cooldown; //Field offset: 0x90
	public GameObject cooldownEnds; //Field offset: 0x98
	[SerializeField]
	private UIBasicSprite consumableIcon; //Field offset: 0xA0
	[SerializeField]
	private 丁丛与丌一丏且专一 type; //Field offset: 0xA8
	[SerializeField]
	private UILabel amountLabel; //Field offset: 0xB0
	[SerializeField]
	private GameObject iconEmpty; //Field offset: 0xB8
	[SerializeField]
	private GameObject iconConsumable; //Field offset: 0xC0
	[SerializeField]
	private GameObject stateUsing; //Field offset: 0xC8
	[SerializeField]
	private GameObject stateBlocked; //Field offset: 0xD0
	[SerializeField]
	private GameObject stateInterrupted; //Field offset: 0xD8
	[SerializeField]
	private UITexture usingProgress; //Field offset: 0xE0
	private bool 一丞七三丌丕丂与丄; //Field offset: 0xE8
	private bool 丒丆上丂东丌下丛丙; //Field offset: 0xE9
	private bool 丞丌业丕丅上世专丟; //Field offset: 0xEA
	private GadgetCategory 万下专三丟丗与丒丗; //Field offset: 0xEC
	public GameObject cantUseConsumableObj; //Field offset: 0xF0
	private int 且三业丒三丂上丈一; //Field offset: 0xF8
	[HideInInspector]
	public bool canShowSniperHint; //Field offset: 0xFC
	private bool 下丌万万丐丁下与与; //Field offset: 0xFD

	private bool 丄万世万丕丐丛丆丝
	{
		 get { } //Length: 90
		 set { } //Length: 147
	}

	public UIBasicSprite 丌七万下且上丑丏专
	{
		 get { } //Length: 119
	}

	public ConsumableTouchButton() { }

	public override void ButtonUpdate() { }

	public override bool CanPress() { }

	public void DeactivateConsumableButton() { }

	public UIBasicSprite get_ConsumableIcon() { }

	public override bool IsActive() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override bool OnPress(bool 丈丗丆丈上丆丕丅且, Vector3 丘丘丒下且七下丄丁) { }

	public override void OnPressed(bool 丏丅丂世下丅丑东丝) { }

	public bool Press(bool 丈丗丆丈上丆丕丅且) { }

	public override void Reset() { }

	private void 万丆丄丈专丝丑业丘(丈丆丈丂且丟丘丆三 丂丈丙丞丌专丏一丌, 丞下与上丞丗丞丙业 丟丝丛上丑不丛丒业) { }

	private bool 丌丁丒专丗丝七三丞() { }

	private void 不且丗丘一丘丅不一(bool 丁丗世下七丒丑丏丒) { }

	internal void 丘丟丆丂业丝世丈丌(Texture 七一丑丘一丒丈丗丅, 东三专丂与与丂丅丞 丝丙不且一七上东丅, GadgetCategory 万下专三丟丗与丒丗) { }

}
