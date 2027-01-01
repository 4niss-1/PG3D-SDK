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

	public override void Setup(丅丌与丙丏一丞丙专 丄上一万三与三世七) { }

	public void U_DeleteNotification() { }

	public void U_GoGet() { }

	public void U_SeteupNotification() { }

	private void 丆一专丝丒丗丄世一() { }

	[CompilerGenerated]
	private void 丆丆丝一丝丗丂一东() { }

	[CompilerGenerated]
	private void 与上丛且丝上东丙不(InventoryItemView 丈丘专丁丒万丄丒丝) { }

	[CompilerGenerated]
	private void 丑丌丈下丆丘丁丙丗(ItemListUI 丈丘专丁丒万丄丒丝) { }

	[CompilerGenerated]
	private void 丑世丟万与东丏七与(InventoryItemView 丈丘专丁丒万丄丒丝) { }

	private void 专丝丄丙丈丑下丐专(丄且丆专丆丏与丂丆 不丟丏丑丆丄丝丛丑) { }

	[CompilerGenerated]
	private void 丟七丕丛丗丏业上下() { }

}
