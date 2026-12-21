namespace Rilisoft;

public class BuyCraftDetailsWindow : BuySpecialCurrenciesWindowBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<DetailsIcons> <>9__20_0; //Field offset: 0x8
		public static Func<GameCurrencyData, GameCurrencyData, Boolean> <>9__25_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 一丌丏一万东与丁丌(GameCurrencyData d1, GameCurrencyData d2) { }

		internal void 丗丝丙与丌丄丝丕丐(DetailsIcons x) { }

	}

	internal enum 一丟丐专世世一三不 : int
	{
		FortCraftItem = 0,
		WeaponCraft = 1,
		RoyalCraft = 2,
		PetCards = 3,
	}

	[CompilerGenerated]
	private sealed class 上且丞丁万专丛丝上
	{
		public BuyCraftDetailsWindow <>4__this; //Field offset: 0x10
		public CraftDetailsView view; //Field offset: 0x18

		public 上且丞丁万专丛丝上() { }

		internal void 丐丅不丆上与丞丈上() { }

	}

	internal enum 丟丁丅丈且丐万丗丅 : int
	{
		None = 0,
		FortItem = 1,
		ClanWeapon = 2,
		EventItem = 3,
		RoyalItem = 4,
		PetCards = 5,
	}

	private static 丟丁丅丈且丐万丗丅 万丑丙丗万丌丂丁三; //Field offset: 0x0
	private static 一丟丐专世世一三不 丕丅丁丛东东丕上专; //Field offset: 0x4
	private static BuyCraftDetailsWindow 专丏丒丏三下丌丂一; //Field offset: 0x8
	[SerializeField]
	private List<DetailsIcons> _iconVariants; //Field offset: 0x38
	[SerializeField]
	private List<CraftDetailsView> _views; //Field offset: 0x40
	[SerializeField]
	private UILabel header; //Field offset: 0x48
	[SerializeField]
	private List<UILabel> _windowNameLabels; //Field offset: 0x50
	[CompilerGenerated]
	private string <上丂丟上丟丝丘不上>k__BackingField; //Field offset: 0x58
	private List<GameCurrencyData> 丐丗丌丕丕业丌丛且; //Field offset: 0x60

	public List<CraftDetailsView> 丆丞丝一七丕丞上丂
	{
		 get { } //Length: 5
	}

	public private string 丏丅丟丝丑下专丁丌
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal static BuyCraftDetailsWindow 丏且且丌丝业与丑上
	{
		internal get { } //Length: 79
	}

	private static BuyCraftDetailsWindow() { }

	public BuyCraftDetailsWindow() { }

	[CompilerGenerated]
	public string get_ItemTag() { }

	public List<CraftDetailsView> get_Views() { }

	public virtual void U_Hide() { }

	public bool UpdateView() { }

	private bool 丆上丁丛丐丛万丕丈(GameCurrencyData 业丑丞世丝丟丞丂丕) { }

	private bool 丆丛与丛丂业丞丟丞(GameCurrencyData 不丒丁丟丒业丘丌丒, GameCurrencyData 万丅丆丛丛丑世世丌) { }

	internal static BuyCraftDetailsWindow 三一丗丞业丅业丗专() { }

	private void 三七丝万丙丒丞业丅(丟丁丅丈且丐万丗丅 一万丌丟一丐下丈万) { }

	private bool 下一且丘东丌丏丌丄(GameCurrencyData 业丑丞世丝丟丞丂丕) { }

	internal static bool 下丘丕万丕丒丁丏三(Transform 丑不丗东丛丂丛下丛, string 七丛丁丏世丒丂下丑, List<GameCurrencyData> 丂一丅丙丕上丂东业, 一丟丐专世世一三不 丟丈业一东世上七丐, 丟丁丅丈且丐万丗丅 一万丌丟一丐下丈万) { }

	private bool 下丘丕万丕丒丁丏三(string 七丛丁丏世丒丂下丑, List<GameCurrencyData> 丂一丅丙丕上丂东业) { }

	private void 下丙万三丛一丄与丛(GameCurrencyData 丁丗三丘丄丅上丌与, string 丅丅丈东三丈且东世) { }

	private Func<GameCurrencyData, GameCurrencyData, Boolean> 与丙丟丝业与丅丁业(一丟丐专世世一三不 丟丈业一东世上七丐) { }

	private void 丒丆丁世不丞丅丄丞(CraftDetailsView 三下丈丟一丁丘丕丌) { }

	private List<七丗丛丁丗与三不万> 专与丌且上且丈丗一(string 丅丅丈东三丈且东世, int 丑一丕丕与万丙丂专) { }

	private bool 丛上东丕丁丅丕业与(GameCurrencyData 不丒丁丟丒业丘丌丒, GameCurrencyData 万丅丆丛丛丑世世丌) { }

	[CompilerGenerated]
	private void 丝丆丄丞丏下丛三专(string 丒丂丐丘丂三丅丐丕) { }

	private bool 丟丒世丒丏丐世丌丂(GameCurrencyData 不丒丁丟丒业丘丌丒, GameCurrencyData 万丅丆丛丛丑世世丌) { }

	private List<七丗丛丁丗与三不万> 丟丞丏丗丕专丟丄丅(string 丅丅丈东三丈且东世, int 丈丞丟丌丐丙丌丗丘) { }

}
