namespace PGCompany;

internal class MainStorePromotionInfoUI : StorePromotionInfoUIAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<丅万丟丂丆丙且一丂> <>9__23_0; //Field offset: 0x8
		public static Predicate<丅万丟丂丆丙且一丂> <>9__23_1; //Field offset: 0x10
		public static Predicate<丅万丟丂丆丙且一丂> <>9__23_2; //Field offset: 0x18
		public static Predicate<丅万丟丂丆丙且一丂> <>9__23_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 丗上东丅上不专丂万(丅万丟丂丆丙且一丂 x) { }

		internal bool 且丗万万丒丐世三丙(丅万丟丂丆丙且一丂 x) { }

		internal bool 丕丈丂丙上业不丒丘(丅万丟丂丆丙且一丂 x) { }

		internal bool 丞丐专下丞丌丆丟丌(丅万丟丂丆丙且一丂 x) { }

	}

	public enum 三丂丅丒万丗与丁七
	{
		None = 0,
		Adaptive = 1,
		DailyTier = 2,
		Bonuses = 3,
		OffersLobby = 4,
	}

	public enum 三丞丟丘丙与与专世
	{
		None = 0,
		Lobby = 1,
		Weapon = 2,
		Gadget = 3,
		Currency = 4,
	}

	[SerializeField]
	private bool collectViewComponentsAutomatic; //Field offset: 0x88
	private List<SPViewComponentBase> 丏丕丂丙与丕丆丞丝; //Field offset: 0x90
	public GuiApplyersGroup guiApplyersGroup; //Field offset: 0x98
	[SerializeField]
	private MainStorePromotionView promotionView; //Field offset: 0xA0
	[SerializeField]
	private List<UIBasicSprite> pixelManTextures; //Field offset: 0xA8
	[SerializeField]
	private GameObject contentNoneView; //Field offset: 0xB0
	[SerializeField]
	private GameObject contentLobbyView; //Field offset: 0xB8
	[SerializeField]
	private GameObject contentWeaponView; //Field offset: 0xC0
	[SerializeField]
	private GameObject contentGadgetView; //Field offset: 0xC8
	[SerializeField]
	private GameObject contentCurrencyView; //Field offset: 0xD0
	[SerializeField]
	private GameObject sectionDefaultView; //Field offset: 0xD8
	[SerializeField]
	private GameObject sectionAdaptiveView; //Field offset: 0xE0
	[SerializeField]
	private GameObject sectionDailyTierView; //Field offset: 0xE8
	[SerializeField]
	private GameObject sectionBonusesView; //Field offset: 0xF0
	[SerializeField]
	private GameObject sectionOffersLobbyView; //Field offset: 0xF8
	private IDisposable 东下丁丞万丁丒七一; //Field offset: 0x100

	public MainStorePromotionInfoUI() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_Show_PreviewLobbyPack() { }

	internal override void 丅丞与业世七丂万丂(丅丌与丙丏一丞丙专 丄上一万三与三世七, object 七上业丄丙七三丏下 = null, 业丁丕丐丟丘万万丏 万七丆丛丅世且万不 = 0) { }

	protected override void 丆一专丝丒丗丄世一() { }

	private void 丈下丒丆不丂丙一且() { }

	private void 不丌与七丝丂丟丆丙() { }

	private 三丞丟丘丙与与专世 丗下丁且丞与世丅业() { }

	private 三丂丅丒万丗与丁七 业丅丑一三丙专丘丂() { }

	private void 丞不丈七七与丗丑丘() { }

}
