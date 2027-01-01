namespace Rilisoft;

public class BuyCraftDetailsWindow : BuySpecialCurrenciesWindowBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<DetailsIcons> <>9__20_0; //Field offset: 0x8
		public static Func<GameCurrencyData, GameCurrencyData, bool> <>9__25_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 丅丞丑丐丄丙丛丙丟(GameCurrencyData d1, GameCurrencyData d2) { }

		internal void 丞上且丌丛丌丐不世(DetailsIcons x) { }

	}

	[CompilerGenerated]
	private sealed class 丁丏丌一丗七且业丄
	{
		public BuyCraftDetailsWindow <>4__this; //Field offset: 0x10
		public CraftDetailsView view; //Field offset: 0x18

		public 丁丏丌一丗七且业丄() { }

		internal void 丙丅丟丕丕专三与丒() { }

	}

	public enum 丒且丁丘丅丐丝丁丗
	{
		FortCraftItem = 0,
		WeaponCraft = 1,
		RoyalCraft = 2,
		PetCards = 3,
	}

	public enum 丙丝丂丝丒丌丒且七
	{
		None = 0,
		FortItem = 1,
		ClanWeapon = 2,
		EventItem = 3,
		RoyalItem = 4,
		PetCards = 5,
	}

	private static 丙丝丂丝丒丌丒且七 丁万业丒东丒三丕下; //Field offset: 0x0
	private static 丒且丁丘丅丐丝丁丗 三丗专丅丝丄上丕丂; //Field offset: 0x4
	private static BuyCraftDetailsWindow 丆东东丐七丅丑与下; //Field offset: 0x8
	[SerializeField]
	private List<DetailsIcons> _iconVariants; //Field offset: 0x38
	[SerializeField]
	private List<CraftDetailsView> _views; //Field offset: 0x40
	[SerializeField]
	private UILabel header; //Field offset: 0x48
	[SerializeField]
	private List<UILabel> _windowNameLabels; //Field offset: 0x50
	[CompilerGenerated]
	private string <下丘东丝丏丟丘丟丝>k__BackingField; //Field offset: 0x58
	private List<GameCurrencyData> 丟丄且丞业与一丄丁; //Field offset: 0x60

	internal static BuyCraftDetailsWindow 丅丞上丟丄丁世丝东
	{
		 get { } //Length: 79
	}

	public string 丐丛与丒丄三丄丌丙
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public List<CraftDetailsView> 丗丈丟丒世东丐丞丒
	{
		 get { } //Length: 5
	}

	private static BuyCraftDetailsWindow() { }

	public BuyCraftDetailsWindow() { }

	[CompilerGenerated]
	public string get_ItemTag() { }

	public List<CraftDetailsView> get_Views() { }

	public override void U_Hide() { }

	public bool UpdateView() { }

	private void 丂丞专丏万三丞专且(CraftDetailsView 丒丗丏丂丌丌丘丟丌) { }

	private bool 丄世下东丒丌下丛上(GameCurrencyData 七上业丄丙七三丏下) { }

	private void 丆且丈丌丒七七上丁(GameCurrencyData 丅丄丁丝不丂丗不丞, string 丘专丙丟丌下丝丈丂) { }

	private bool 三东丗丟丁丒丛丂丑(GameCurrencyData 丆与丄万丐世丛七丈, GameCurrencyData 且与业丗丙下一丈东) { }

	private List<丅万丟丂丆丙且一丂> 上不不丑东丒丆业上(string 丘专丙丟丌下丝丈丂, int 丙业丛丐东丞丛丅与) { }

	[CompilerGenerated]
	private void 下丐丒丐一丛丁不万(string 丁丗世下七丒丑丏丒) { }

	private Func<GameCurrencyData, GameCurrencyData, bool> 不上东东丙丞丄丂丄(丒且丁丘丅丐丝丁丗 丝丄丅丏丕七丏丙与) { }

	private bool 丏一丘丘专丏丑丄东(GameCurrencyData 丆与丄万丐世丛七丈, GameCurrencyData 且与业丗丙下一丈东) { }

	internal static BuyCraftDetailsWindow 丏丆七不丌上丅与丈() { }

	private List<丅万丟丂丆丙且一丂> 丐丌丅丞丄丂丑丙一(string 丘专丙丟丌下丝丈丂, int 丆专丁丘丌丆丟与丐) { }

	private void 专丗七丁丂丄丘世世(丙丝丂丝丒丌丒且七 丄丝丁下七上丆且丌) { }

	private bool 业丂丒丞丆丂丙上丐(GameCurrencyData 丆与丄万丐世丛七丈, GameCurrencyData 且与业丗丙下一丈东) { }

	private bool 业丌万丝世丌丁业丂(GameCurrencyData 七上业丄丙七三丏下) { }

	private bool 丛丅丅下丆丐丆业丆(string 丈丝与一丈丞丛丟丝, List<GameCurrencyData> 丗万丈丏丝丄丈专专) { }

	internal static bool 丛丅丅下丆丐丆业丆(Transform 丄丙丅丐丘丗丆丙丏, string 丈丝与一丈丞丛丟丝, List<GameCurrencyData> 丗万丈丏丝丄丈专专, 丒且丁丘丅丐丝丁丗 丝丄丅丏丕七丏丙与, 丙丝丂丝丒丌丒且七 丄丝丁下七上丆且丌) { }

}
