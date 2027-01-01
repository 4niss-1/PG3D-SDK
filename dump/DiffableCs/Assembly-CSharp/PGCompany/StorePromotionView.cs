namespace PGCompany;

internal class StorePromotionView : PromotionViewAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<业丞丑丏丄丐下与丕> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 不丏丑业一丙丁下丈(业丞丑丏丄丐下与丕 p) { }

	}

	[CompilerGenerated]
	private sealed class 丈丗东专丟不丐一丝
	{
		public 丅万丟丂丆丙且一丂 spendItem; //Field offset: 0x10

		public 丈丗东专丟不丐一丝() { }

		internal bool 丞丅丄万丝专三丟上(丅万丟丂丆丙且一丂 it) { }

	}

	[CompilerGenerated]
	private sealed class 三丄上丄丈世丟丟丝
	{
		public 专丟七世丞丙丈不丐 obtainSpec; //Field offset: 0x10

		public 三丄上丄丈世丟丟丝() { }

		internal bool 一丕丙上七丑世丘三(丅万丟丂丆丙且一丂 it) { }

	}

	private static Dictionary<OfferItemType, string> 丑丂丕丘三上丒丞丝; //Field offset: 0x0
	[CompilerGenerated]
	private Action<丅丌与丙丏一丞丙专, object> 丟丁丘丕丗丙丑丅丏; //Field offset: 0x60
	[SerializeField]
	protected UILabel _titleLabel; //Field offset: 0x68
	[SerializeField]
	protected UILabel _descriptionLabel; //Field offset: 0x70
	[SerializeField]
	private UIBasicSprite _mainTexture; //Field offset: 0x78
	[SerializeField]
	protected UILabel _countLabel; //Field offset: 0x80
	[SerializeField]
	protected InventoryItemView _priceUI; //Field offset: 0x88
	[SerializeField]
	protected InventoryItemView _itemView; //Field offset: 0x90
	[SerializeField]
	protected GameObject _infoButtonContainer; //Field offset: 0x98
	[SerializeField]
	protected GameObject _saleContainer; //Field offset: 0xA0
	[SerializeField]
	protected GameObject _enableIfCanBuy; //Field offset: 0xA8
	[SerializeField]
	protected UILabel _saleLabel; //Field offset: 0xB0
	[Header("Details")]
	[SerializeField]
	protected GameObject _detailsContainer; //Field offset: 0xB8
	[SerializeField]
	protected UILabel _detailsCountLabel; //Field offset: 0xC0
	[SerializeField]
	protected UILabel _detailsDescriptionLabel; //Field offset: 0xC8
	[SerializeField]
	protected UISprite _detailsSprite; //Field offset: 0xD0
	[SerializeField]
	protected GameObject _enoughToCraft; //Field offset: 0xD8
	[SerializeField]
	internal GameObject clanRankValue; //Field offset: 0xE0
	[SerializeField]
	internal UILabel clanRankExpLabel; //Field offset: 0xE8
	[SerializeField]
	private UILabel _timeLabel; //Field offset: 0xF0
	[SerializeField]
	private UILabel _coefLable; //Field offset: 0xF8
	[SerializeField]
	private TimerUI _timerUi; //Field offset: 0x100
	[SerializeField]
	private List<SPViewComponentBase> viewComponents; //Field offset: 0x108

	internal event Action<丅丌与丙丏一丞丙专, object> 丟丁丘丕丗丙丑丅丏
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	private static StorePromotionView() { }

	public StorePromotionView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override void Setup(丅丌与丙丏一丞丙专 丄上一万三与三世七) { }

	public override void TryPurchase() { }

	public void U_ClickOnInfo() { }

	public void U_ClickOnMultiInfo() { }

	public virtual void U_Purchase() { }

	internal override void 七专丕丗丛丝丗七丙() { }

	internal override bool 丆一专丝丒丗丄世一() { }

	private void 丆上丐丅丌丞下丞丝() { }

	private void 万丑丑三万专丂丐丞(专丟七世丞丙丈不丐 丛东不丘丆丘丛丒丑) { }

	private void 三不不东世丄丐与且(下丅上丐丆丁丄丒丗 丂一丈七丈丂且丂丑) { }

	internal override void 上丂丄且丗丘丄丁丆() { }

	internal override void 丐丅上与丌丈丁三一() { }

	private void 丐丆七一丙三丅业丌() { }

	private void 专专丗丑七丒世一不() { }

	[CompilerGenerated]
	internal void 丗丝丄丗丗且丙业且(Action<丅丌与丙丏一丞丙专, object> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丝与万丙丞丝丆丆一(Action<丅丌与丙丏一丞丙专, object> 丁丗世下七丒丑丏丒) { }

	private void 丝丑不七丙下丟三万(丅万丟丂丆丙且一丂 世丐与丘万与与七丑) { }

}
