namespace PGCompany;

internal class InventoryItemView : MonoBehaviour, 丟丛一丙丁上丗丛丕<一丟丙与丝丛不丈且>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UISprite> <>9__128_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 三丈一三丅丛丞丞丌(UISprite x) { }

	}

	[CompilerGenerated]
	private sealed class 丄丈下丁丆丕不丅丏
	{
		public InventoryItemView <>4__this; //Field offset: 0x10
		public UIBasicSprite target; //Field offset: 0x18
		public 一丟丙与丝丛不丈且 context; //Field offset: 0x20

		public 丄丈下丁丆丕不丅丏() { }

		internal void 世且丝丙丗丙专业丄(Texture texture) { }

	}

	[CompilerGenerated]
	private sealed class 下与丂下不东丒丘世
	{
		public 丈丅三丂丙丂丗丕七 inventoryItem; //Field offset: 0x10
		public InventoryItemView <>4__this; //Field offset: 0x18

		public 下与丂下不东丒丘世() { }

		internal void 丞丐丕上世丕丛丂世(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丌丕丞丈一丑一世七
	{
		public 丄下丞丟业丆下丑一 lootBoxItem; //Field offset: 0x10

		public 丌丕丞丈一丑一世七() { }

		internal void 三丘丐丏业丕丄丐丈(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 不丘与东丂丏丒上与
	{
		public string name; //Field offset: 0x10

		public 不丘与东丂丏丒上与() { }

		internal void 丟专业业丏不三丙七(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 不丞丂丌上丌丞世东
	{
		public string textCount; //Field offset: 0x10

		public 不丞丂丌上丌丞世东() { }

		internal void 丅丛且丏丐专上丂丏(UILabel x) { }

		internal void 丌一世丈且丅不丗丏(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丏且专东丆丝丑丄世
	{
		public string text; //Field offset: 0x10

		public 丏且专东丆丝丑丄世() { }

		internal void 丘丝且且丈业丛丕丟(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丏丟业丆丟且且东丘
	{
		public string textCount; //Field offset: 0x10

		public 丏丟业丆丟且且东丘() { }

		internal void 一丛且与东不专世丒(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丑丁丄七丂丕丌三不
	{
		public OfferItem offerItem; //Field offset: 0x10

		public 丑丁丄七丂丕丌三不() { }

		internal void 丛丅东丟丙丕丅且丄(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丘丑丙丅丞且丏丆丆
	{
		public 丈丅三丂丙丂丗丕七 module; //Field offset: 0x10

		public 丘丑丙丅丞且丏丆丆() { }

		internal bool 丗下丆丕世与世上万(一丟丙与丝丛不丈且 x) { }

	}

	[CompilerGenerated]
	private static Action<InventoryItemView> 丝丙业丙万丐丒丗丙; //Field offset: 0x0
	[CompilerGenerated]
	private Action<InventoryItemView> 丞丄丛丆丟东丛一丙; //Field offset: 0x20
	[Header("common")]
	public UIWidget Widget; //Field offset: 0x28
	[SerializeField]
	private GameObject commonContainer; //Field offset: 0x30
	[SerializeField]
	private BaseArmoryCell _armoryCell; //Field offset: 0x38
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x40
	[SerializeField]
	private UIBasicSprite _icon; //Field offset: 0x48
	[SerializeField]
	private List<UILabel> _nameLabels; //Field offset: 0x50
	[SerializeField]
	private bool _showCategoryForModules; //Field offset: 0x58
	[SerializeField]
	private List<UILabel> _descriptionLabels; //Field offset: 0x60
	[SerializeField]
	private GameObject _countContainer; //Field offset: 0x68
	[SerializeField]
	private List<UILabel> _itemCountLabels; //Field offset: 0x70
	[SerializeField]
	private UILabel _itemTypeAndRarityLabel; //Field offset: 0x78
	[SerializeField]
	private GameObject _countSingleContainer; //Field offset: 0x80
	[SerializeField]
	private List<UILabel> _itemCountSingleLabels; //Field offset: 0x88
	[SerializeField]
	private UILabel _itemSecondsLabel; //Field offset: 0x90
	[SerializeField]
	private TimerUI _itemTimeUI; //Field offset: 0x98
	[SerializeField]
	private List<GameObject> _purchasedGO; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> _notPurchasedGO; //Field offset: 0xA8
	[SerializeField]
	private InventoryItemInfoView _itemInfoView; //Field offset: 0xB0
	[SerializeField]
	private InventoryItemInfoViewArsenal _itemInfoViewArsenal; //Field offset: 0xB8
	[SerializeField]
	private WidgetLayout _upStarsContainer; //Field offset: 0xC0
	[SerializeField]
	private UISprite _upStar; //Field offset: 0xC8
	[Header("Rarity")]
	[SerializeField]
	private List<UIWidget> rarityColor; //Field offset: 0xD0
	[SerializeField]
	private List<RarityColorEntry> newRarityColorEntries; //Field offset: 0xD8
	[SerializeField]
	private GameObject _unCommonRarityContainer; //Field offset: 0xE0
	[SerializeField]
	private GameObject _commonRarityContainer; //Field offset: 0xE8
	[SerializeField]
	private GameObject _rareRarityContainer; //Field offset: 0xF0
	[SerializeField]
	private GameObject _epicRarityContainer; //Field offset: 0xF8
	[SerializeField]
	private GameObject _legendaryRarityContainer; //Field offset: 0x100
	[SerializeField]
	private GameObject _mythicRarityContainer; //Field offset: 0x108
	[Header("module")]
	[SerializeField]
	private GameObject moduleContainer; //Field offset: 0x110
	[SerializeField]
	private UILabel countLabel; //Field offset: 0x118
	[SerializeField]
	private GameObject canUpgrade; //Field offset: 0x120
	[SerializeField]
	private UILabel levelLabel; //Field offset: 0x128
	[SerializeField]
	private UISprite typeSprite; //Field offset: 0x130
	[SerializeField]
	private UISprite propertySprite; //Field offset: 0x138
	[SerializeField]
	private UISprite categorySprite; //Field offset: 0x140
	[SerializeField]
	private UIBasicSprite categorySpriteBG; //Field offset: 0x148
	[SerializeField]
	private GameObject newLabel; //Field offset: 0x150
	[Header("moduleChest")]
	[SerializeField]
	private GameObject moduleChestContainer; //Field offset: 0x158
	[SerializeField]
	private UILabel timerLabel; //Field offset: 0x160
	[SerializeField]
	private UILabel maxTimeLabel; //Field offset: 0x168
	[SerializeField]
	private UILabel modulesCountLabel; //Field offset: 0x170
	[SerializeField]
	private GameObject dafaultState; //Field offset: 0x178
	[SerializeField]
	private GameObject openingState; //Field offset: 0x180
	[SerializeField]
	private GameObject opendState; //Field offset: 0x188
	[SerializeField]
	private GameObject noTimeState; //Field offset: 0x190
	[Header("weapon")]
	[SerializeField]
	private GameObject _weaponContainer; //Field offset: 0x198
	[SerializeField]
	private UILabel _weaponLevel; //Field offset: 0x1A0
	[SerializeField]
	private UIWidget _weaponLevelBG; //Field offset: 0x1A8
	[Header("gadget")]
	[SerializeField]
	private GameObject _gadgetContainer; //Field offset: 0x1B0
	[Header("division")]
	[SerializeField]
	private GameObject _divisionContainer; //Field offset: 0x1B8
	[SerializeField]
	private UISprite _divisionSprite; //Field offset: 0x1C0
	[SerializeField]
	private bool _useMiniIcon; //Field offset: 0x1C8
	[Header("CommonSettings")]
	[SerializeField]
	private GameObject enableIfParts; //Field offset: 0x1D0
	[SerializeField]
	private GameObject bisableIfParts; //Field offset: 0x1D8
	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x1E0
	[SerializeField]
	private ItemCountView itemCountView; //Field offset: 0x1E8
	[SerializeField]
	private ItemCraftBarView itemCraftBarView; //Field offset: 0x1F0
	[SerializeField]
	private ItemMeshView itemMeshView; //Field offset: 0x1F8
	[SerializeField]
	private ItemCoolnessView itemCoolnessView; //Field offset: 0x200
	[SerializeField]
	internal RewardParticlesSource rewardParticlesSource; //Field offset: 0x208
	private List<ItemViewComponent> 丐丘丛丄业丑上下丞; //Field offset: 0x210
	[SerializeField]
	internal SimpleTweenePlayer simpleTweenePlayer; //Field offset: 0x218
	[Header("pet")]
	[SerializeField]
	private UIBasicSprite _petBackgorund; //Field offset: 0x220
	[SerializeField]
	private UIBasicSprite _petIcon; //Field offset: 0x228
	[Header("weapon skin")]
	[SerializeField]
	private GameObject _weaponForSkinContainer; //Field offset: 0x230
	[SerializeField]
	private UILabel _weaponForSkinNameLabel; //Field offset: 0x238
	[Header("OneLabelPrice")]
	[SerializeField]
	private UILabel _oneLabelPrice; //Field offset: 0x240
	[SerializeField]
	private string _oneLabelPriceText; //Field offset: 0x248
	[CompilerGenerated]
	private 一丟丙与丝丛不丈且 <丏丐丙专丘丂上丒万>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private 七丗丛丁丗与三不万 <丛专丄丆丈上世七丟>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private int <丝丏不丐丕丕丏丝丛>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private ItemRarity <丄丁丄丐丒专三丑下>k__BackingField; //Field offset: 0x29C
	[CompilerGenerated]
	private bool <丏丈丘专丕七丑丑丏>k__BackingField; //Field offset: 0x2A0
	private List<UISprite> 下丆与丑丟且一丌丟; //Field offset: 0x2A8

	internal static event Action<InventoryItemView> 丝丙业丙万丐丒丗丙
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal event Action<InventoryItemView> 丞丄丛丆丟东丛一丙
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal UIBasicSprite 丂丒与丆丐丛丐丆丞
	{
		internal get { } //Length: 5
	}

	public private 七丗丛丁丗与三不万 七丗丛丁丗与三不万
	{
		[CompilerGenerated]
		 get { } //Length: 47
		[CompilerGenerated]
		private set { } //Length: 57
	}

	internal bool 丏丒不七丂丕丏东专
	{
		internal get { } //Length: 8
	}

	internal int 丑丙丙丞丕与丅与一
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal WidgetLayout 丒一丆丈万丐丑丗丛
	{
		internal get { } //Length: 8
	}

	internal UIBasicSprite 世丕丁七丞丑丗丐丒
	{
		internal get { } //Length: 5
	}

	internal bool 丙丆丞且丅且丝专丙
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public List<UILabel> 丙不丛与丘不丝丟世
	{
		 get { } //Length: 5
	}

	public private override 一丟丙与丝丛不丈且 业三下丁不丌丏且东
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal ItemRarity 丞丑下一丒七丙丁下
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public InventoryItemView() { }

	[CompilerGenerated]
	public override 一丟丙与丝丛不丈且 get_Context() { }

	[CompilerGenerated]
	public 七丗丛丁丗与三不万 get_ItemParams() { }

	public List<UILabel> get_NameLabels() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Setup(丝丂万丆丘东下丘丅 丅且下丛一丏世丗不) { }

	public void Setup(丈丛业一业与丅丘三 丙七丛七丞一业万丄) { }

	public override void Setup(一丟丙与丝丛不丈且 丅且下丛一丏世丗不) { }

	public void Setup(七丗丛丁丗与三不万 丂丐与丑下丒丁世丆) { }

	public void Setup(一丟丙与丝丛不丈且 丂丛且丒且丈上不东, 七丗丛丁丗与三不万 丂丐与丑下丒丁世丆) { }

	public void Setup(OfferItem 与且一丞丌丞丗且万) { }

	public void U_ShowItemInfo() { }

	[CompilerGenerated]
	internal void 一业丐丘丏丄专丅丒(Action<InventoryItemView> 丒丂丐丘丂三丅丐丕) { }

	private void 丁丘专丗丒下不一七(与丒丟三丆不不丙丗 世丗丐不业专丘万丒) { }

	[CompilerGenerated]
	private void 七与一丘丐业业丘上(ItemRarity 丒丂丐丘丂三丅丐丕) { }

	private void 七丗丂一丄世丏丅丂() { }

	[CompilerGenerated]
	private void 七丕丈丑三与不三丒(UILabel 且三业与丅一丐丒丝) { }

	[CompilerGenerated]
	internal static void 丅丁丒世丆丆下丗丑(Action<InventoryItemView> 丒丂丐丘丂三丅丐丕) { }

	private void 丅丕丏丂丑丘三一万() { }

	[CompilerGenerated]
	private void 丆丟丏业丛专丆丟三(七丗丛丁丗与三不万 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal ItemRarity 万一丑三丅丐七丅丝() { }

	[CompilerGenerated]
	private void 丈业业专丅丛东丄下(int 丒丂丐丘丂三丅丐丕) { }

	internal static Texture 上丛丂与丈三七丙丛(ItemRarity 东丏丆丏丄与丅丟丑) { }

	private void 下丏丙丙丑丂丐丝丈(七丗丛丁丗与三不万 丂丐与丑下丒丁世丆) { }

	internal UIBasicSprite 下专丆丙丟丑丈丁且() { }

	private void 下东丈丄丏七一丟且() { }

	internal UIBasicSprite 丌丁丂丗丂丁三丐东() { }

	[CompilerGenerated]
	internal bool 丌丅丘丄丐丌与丅与() { }

	private void 不丁业与世丒不丅丛(int 一下丞丅丘东丟丞上, int 丕丅丅下世丙三丗丄) { }

	private void 不丐丂丕业丏且七业(int 世丟下丝万丆丂且与, int 丟与万万一且丆丒丒) { }

	private void 与丛丈万丅丙世一丅() { }

	[CompilerGenerated]
	internal void 与丞一丁与丌与上丁(Action<InventoryItemView> 丒丂丐丘丂三丅丐丕) { }

	private string 丏万丐世专七世不丁(bool 丈丌丝丏丟丁丟一丑) { }

	private void 丏与丂下一丟丌与丂(int 与业业丛丙三丏七丟) { }

	private Texture 丐丘丑世丝丝丐丐丕(一丟丙与丝丛不丈且 丅且下丛一丏世丗不) { }

	private void 丑丘世专丙下丌丌丌(丗丑丝丗丕与下丒万 丙与七丘丙业丈万丄) { }

	private void 丒丏业丟不三丛丂丞() { }

	private void 丒丗世丌丟丌丆丆丁(七丗丛丁丗与三不万 丂丐与丑下丒丁世丆) { }

	[CompilerGenerated]
	internal int 丗一不丁丆丞三丙三() { }

	private void 丗丟丘丌丘丟三下丂(七丗丛丁丗与三不万 丂丐与丑下丒丁世丆) { }

	[CompilerGenerated]
	private void 且丂丑业丈丌业丅七(UILabel 且三业与丅一丐丒丝) { }

	private void 且七丌万丕丑丘丌七() { }

	internal bool 世丈丕丈丟丂且专上() { }

	private void 丘与七且且丄业丄丙(ItemRarity 丕丆丐专丅一专上专) { }

	[CompilerGenerated]
	internal static void 丘丗丗丕丞下专专业(Action<InventoryItemView> 丒丂丐丘丂三丅丐丕) { }

	private void 业丙专丅丕丟丏丑丌() { }

	private bool 丛上与丏丂丗丘万一(一丟丙与丝丛不丈且 丙丑三丅丅专丕丒业) { }

	internal WidgetLayout 丛丕世丅丌丑下丘不() { }

	private void 丝丙丈丗丅丑丞三丘(七丌万不七丕丌且丈 世七不世丕三丐世丐) { }

	[CompilerGenerated]
	internal void 丝丙丛丛七丐丑七万(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丝丛万一一专丛丐一(一丟丙与丝丛不丈且 丒丂丐丘丂三丅丐丕) { }

	internal void 丟丂东丛万丌丛七丅(ItemRarity 丕丆丐专丅一专上专) { }

}
