namespace PGCompany;

internal class MainStorePromotionInfoUI : StorePromotionInfoUIAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<七丗丛丁丗与三不万> <>9__23_0; //Field offset: 0x8
		public static Predicate<七丗丛丁丗与三不万> <>9__23_1; //Field offset: 0x10
		public static Predicate<七丗丛丁丗与三不万> <>9__23_2; //Field offset: 0x18
		public static Predicate<七丗丛丁丗与三不万> <>9__23_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 且丛丏丒一丆上三丘(七丗丛丁丗与三不万 x) { }

		internal bool 丘丟丒丂专丘丒丘且(七丗丛丁丗与三不万 x) { }

		internal bool 丙业七丘丄一不三丞(七丗丛丁丗与三不万 x) { }

		internal bool 东丞丂上丕上七丐丅(七丗丛丁丗与三不万 x) { }

	}

	internal enum 丂专丒专丆万丆丞丑 : int
	{
		None = 0,
		Adaptive = 1,
		DailyTier = 2,
		Bonuses = 3,
		OffersLobby = 4,
	}

	internal enum 丐丁七丂丙万丁万丒 : int
	{
		None = 0,
		Lobby = 1,
		Weapon = 2,
		Gadget = 3,
		Currency = 4,
	}

	[SerializeField]
	private bool collectViewComponentsAutomatic; //Field offset: 0x88
	private List<SPViewComponentBase> 丐丘丛丄业丑上下丞; //Field offset: 0x90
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
	private IDisposable 不丟上下丄丛丝专丆; //Field offset: 0x100

	public MainStorePromotionInfoUI() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void U_Show_PreviewLobbyPack() { }

	private 丐丁七丂丙万丁万丒 七丁不世丗丄丝丌丕() { }

	private void 丈丐丏且业丁丈丙丒() { }

	private void 上下与丒业丗丏世与() { }

	protected virtual void 丒丝专下专丐丛丛专() { }

	private 丂专丒专丆万丆丞丑 世三丑丐丝丏丘丟一() { }

	internal virtual void 丘丅业丅不丑丟丗丟(丗丕一万三丘丏丄丕 丐不丝东丟七且不业, object 业丑丞世丝丟丞丂丕 = null, 丌下且丁丏丑专下东 丅东下七世丛丞万七 = 0) { }

	private void 丙不丏丈丘三丄七东() { }

}
