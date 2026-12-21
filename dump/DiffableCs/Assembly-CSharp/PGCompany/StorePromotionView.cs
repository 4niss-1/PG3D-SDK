namespace PGCompany;

internal class StorePromotionView : PromotionViewAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<丅七丑业与一丟一三> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 一东丁上东丘丈丂丝(丅七丑业与一丟一三 p) { }

	}

	[CompilerGenerated]
	private sealed class 下七万下丟丅丞丘丂
	{
		public 七丗丛丁丗与三不万 spendItem; //Field offset: 0x10

		public 下七万下丟丅丞丘丂() { }

		internal bool 丞万丗专丏丁丕丞丒(七丗丛丁丗与三不万 it) { }

	}

	[CompilerGenerated]
	private sealed class 丘东上丄丘丄丆丞丐
	{
		public 且丒丘丈上下一上丙 obtainSpec; //Field offset: 0x10

		public 丘东上丄丘丄丆丞丐() { }

		internal bool 丑丞七三下丐丄专丅(七丗丛丁丗与三不万 it) { }

	}

	private static Dictionary<OfferItemType, String> 不丝丕不与丂与丈不; //Field offset: 0x0
	[CompilerGenerated]
	private Action<丗丕一万三丘丏丄丕, Object> 丛丘丝丞七丆丅东丒; //Field offset: 0x60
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

	internal event Action<丗丕一万三丘丏丄丕, Object> 丛丘丝丞七丆丅东丒
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	private static StorePromotionView() { }

	public StorePromotionView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void Setup(丗丕一万三丘丏丄丕 丐不丝东丟七且不业) { }

	public virtual void TryPurchase() { }

	public void U_ClickOnInfo() { }

	public void U_ClickOnMultiInfo() { }

	public override void U_Purchase() { }

	[CompilerGenerated]
	internal void 一下丑丘下丕丐丗丟(Action<丗丕一万三丘丏丄丕, Object> 丒丂丐丘丂三丅丐丕) { }

	internal virtual void 丁丛丙丐丙丗丂丌丟() { }

	private void 上一丛丙丏上业三丂(且丒丘丈上下一上丙 丌丈丗丏丕三专丄专) { }

	private void 丌上丁丄丑丂三东丘(一丟丙与丝丛不丈且 丂丛且丒且丈上不东) { }

	private void 丌东上丙东丟丟不一() { }

	private void 丏丛丈世丏丞不丛丞(七丗丛丁丗与三不万 与丏丟丑七丞丗一不) { }

	internal virtual bool 丒丝专下专丐丛丛专() { }

	private void 丕丝丄丞丂丒不东世() { }

	internal virtual void 丘三丙丑且世丒丙丛() { }

	[CompilerGenerated]
	internal void 丙三丞丅七专丙业万(Action<丗丕一万三丘丏丄丕, Object> 丒丂丐丘丂三丅丐丕) { }

	private void 丙丛丈丅下丝丆丌丆() { }

	internal virtual void 东丆上上与丕专上丁() { }

}
