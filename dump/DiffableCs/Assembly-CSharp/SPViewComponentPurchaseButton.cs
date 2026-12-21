//Type is in global namespace

internal sealed class SPViewComponentPurchaseButton : SPViewComponentBase
{
	[SerializeField]
	private GameObject enableIfPurchased; //Field offset: 0x58
	[SerializeField]
	private GameObject enableIfFree; //Field offset: 0x60
	[SerializeField]
	private GameObject enableIfWatch; //Field offset: 0x68
	[SerializeField]
	private GameObject enableIfView; //Field offset: 0x70
	[SerializeField]
	private GameObject enableIfInvalidServerTime; //Field offset: 0x78
	[SerializeField]
	private GameObject enableIfRealPrice; //Field offset: 0x80
	[SerializeField]
	private GameObject enableIfItemPrice; //Field offset: 0x88
	[SerializeField]
	private GameObject timerContainer; //Field offset: 0x90
	[SerializeField]
	private TimerUI timer; //Field offset: 0x98
	[SerializeField]
	private GameObject noServerTime; //Field offset: 0xA0
	[SerializeField]
	private GameObject giftButton; //Field offset: 0xA8
	[SerializeField]
	private GameObject giftAndBuyButton; //Field offset: 0xB0
	[SerializeField]
	private GameObject lockedByAttribute; //Field offset: 0xB8
	[SerializeField]
	private GameObject locked; //Field offset: 0xC0
	[SerializeField]
	private GameObject notifHolder; //Field offset: 0xC8
	[SerializeField]
	private TimerUI notifTimer; //Field offset: 0xD0
	[SerializeField]
	private GameObject notifSubButton; //Field offset: 0xD8
	[SerializeField]
	private GameObject notifUnsubButton; //Field offset: 0xE0
	public List<UILabel> purchaseButtonLabels; //Field offset: 0xE8
	public List<InventoryItemView> priceView; //Field offset: 0xF0
	public List<InventoryItemView> priceViewAlwaysShow; //Field offset: 0xF8
	public List<ItemListUI> priceListViews; //Field offset: 0x100
	[SerializeField]
	private WidgetLayoutConstrainedFixed layoutConstrainedFixed; //Field offset: 0x108

	public SPViewComponentPurchaseButton() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void Setup(丗丕一万三丘丏丄丕 丐不丝东丟七且不业) { }

	public void U_DeleteNotification() { }

	public void U_GoGet() { }

	public void U_SeteupNotification() { }

	private void 上世且丝不丅且丑三(丕上丂丑丗丈且丝丘 丅丐丝与一丌丛丑丒) { }

	[CompilerGenerated]
	private void 下丑丁万且三世丑丗() { }

	[CompilerGenerated]
	private void 与七与丙下丒丝东东(InventoryItemView 且三业与丅一丐丒丝) { }

	[CompilerGenerated]
	private void 与不丗七一丟丐东丁() { }

	private void 丒丝专下专丐丛丛专() { }

	[CompilerGenerated]
	private void 丗丆丆世丗丙丗万丏(InventoryItemView 且三业与丅一丐丒丝) { }

	[CompilerGenerated]
	private void 丞三丙丘下丟万丛万(ItemListUI 且三业与丅一丐丒丝) { }

}
