//Type is in global namespace

public class ConsumableTouchButton : TouchButton
{
	private static ConsumableTouchButton 丑丈丗下三丏丁丞丐; //Field offset: 0x0
	public UITexture duration; //Field offset: 0x88
	public UITexture cooldown; //Field offset: 0x90
	public GameObject cooldownEnds; //Field offset: 0x98
	[SerializeField]
	private UIBasicSprite consumableIcon; //Field offset: 0xA0
	[SerializeField]
	private 丕丐与丘丄七丏一丄 type; //Field offset: 0xA8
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
	private bool 丐上丐世丒丐世丆业; //Field offset: 0xE8
	private bool 丆丗与丁丝上丏丒与; //Field offset: 0xE9
	private bool 一三上东丟丅且丏丁; //Field offset: 0xEA
	private GadgetCategory 丌丌下一丒不丒丌业; //Field offset: 0xEC
	public GameObject cantUseConsumableObj; //Field offset: 0xF0
	private int 丛丄业丅丏万一万一; //Field offset: 0xF8
	[HideInInspector]
	public bool canShowSniperHint; //Field offset: 0xFC
	private bool 丗丛丗丐丕丞东丄业; //Field offset: 0xFD

	private bool 丌三一丞丝丝世三丝
	{
		private get { } //Length: 90
		private set { } //Length: 147
	}

	public UIBasicSprite 专丙丝丟丑一丟世丝
	{
		 get { } //Length: 119
	}

	public ConsumableTouchButton() { }

	public virtual void ButtonUpdate() { }

	public virtual bool CanPress() { }

	public void DeactivateConsumableButton() { }

	public UIBasicSprite get_ConsumableIcon() { }

	public virtual bool IsActive() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual bool OnPress(bool 丌丁丅专丁丐丏丒丈, Vector3 七万丁丞丒丒丘丛万) { }

	public virtual void OnPressed(bool 丌业且丟丕业丏丕丏) { }

	public bool Press(bool 丌丁丅专丁丐丏丒丈) { }

	public virtual void Reset() { }

	private bool 丐丘且三丝丆丁丄丄() { }

	private void 丗专专丙专丘丕一丛(不丐丕丌丑丕万东丈 丌且丁丘丈丗丅丒丅, 丘且丄丗三万丘丑丗 丑丈丈丂丄丟东丁丄) { }

	private void 丙且丑丑东丒丌与丅(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丞丈一丟丆丐一三三(Texture 丛丆丝下业世丏丒专, 万丕三下丞丛世丄丑 丏丟丈不下一丏三丘, GadgetCategory 丌丌下一丒不丒丌业) { }

}
