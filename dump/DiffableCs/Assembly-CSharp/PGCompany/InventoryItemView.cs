namespace PGCompany;

internal class InventoryItemView : MonoBehaviour, 丄丅三丁丆丐专一丌<下丅上丐丆丁丄丒丗>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UISprite> <>9__128_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丏丆不七业丝丌丒三(UISprite x) { }

	}

	[CompilerGenerated]
	private sealed class 一不东东下丐丄丗下
	{
		public string textCount; //Field offset: 0x10

		public 一不东东下丐丄丗下() { }

		internal void 丌上七丙业七丞万不(UILabel x) { }

		internal void 丑专丒三丒丌一专丆(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丂丕丐丄丛业丘上丌
	{
		public string name; //Field offset: 0x10

		public 丂丕丐丄丛业丘上丌() { }

		internal void 丝专丞东丛专丘丕七(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丄万丅丟丞丌丈丅丒
	{
		public 丒七丄丌丙丐丄丞丘 inventoryItem; //Field offset: 0x10
		public InventoryItemView <>4__this; //Field offset: 0x18

		public 丄万丅丟丞丌丈丅丒() { }

		internal void 丕丄丗丗丑丛丛丏丕(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丐丌且丒丙丆世丐丒
	{
		public OfferItem offerItem; //Field offset: 0x10

		public 丐丌且丒丙丆世丐丒() { }

		internal void 丙丅丌丆世世丘七业(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 专丅丏丆且丁丄世业
	{
		public string textCount; //Field offset: 0x10

		public 专丅丏丆且丁丄世业() { }

		internal void 三丘丄东丌丈丘与专(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 世丏丈世上丏下专上
	{
		public 丒七丄丌丙丐丄丞丘 module; //Field offset: 0x10

		public 世丏丈世上丏下专上() { }

		internal bool 世与上且丙丝丅不丏(下丅上丐丆丁丄丒丗 x) { }

	}

	[CompilerGenerated]
	private sealed class 丙丘丙丄丟下丙一丕
	{
		public InventoryItemView <>4__this; //Field offset: 0x10
		public UIBasicSprite target; //Field offset: 0x18
		public 下丅上丐丆丁丄丒丗 context; //Field offset: 0x20

		public 丙丘丙丄丟下丙一丕() { }

		internal void 丝丒三丒且丝业丟丏(Texture texture) { }

	}

	[CompilerGenerated]
	private sealed class 东丗丈东专丛上万丌
	{
		public string text; //Field offset: 0x10

		public 东丗丈东专丛上万丌() { }

		internal void 丝丙丑丁丐丑丟不丒(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丟丟丛丐丂丗丂一万
	{
		public 丙丆东且世三丈专丗 lootBoxItem; //Field offset: 0x10

		public 丟丟丛丐丂丗丂一万() { }

		internal void 丕专万丏丌丘丌丟三(UILabel x) { }

	}

	[CompilerGenerated]
	private static Action<InventoryItemView> 上世丗七业万丏丐一; //Field offset: 0x0
	[CompilerGenerated]
	private Action<InventoryItemView> 丟万丞丁丘与且丆丁; //Field offset: 0x20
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
	private List<ItemViewComponent> 丏丕丂丙与丕丆丞丝; //Field offset: 0x210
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
	private 下丅上丐丆丁丄丒丗 <世丐丗丁丛一下丝上>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private 丅万丟丂丆丙且一丂 <丑丈丆上丙不丆与丒>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private int <丂专不七丒丅与专丄>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private ItemRarity <丙丌一丐世丅丁东丂>k__BackingField; //Field offset: 0x29C
	[CompilerGenerated]
	private bool <丏丄三世丏三丗万丆>k__BackingField; //Field offset: 0x2A0
	private List<UISprite> 丕丌东丁丞丝丛丗丗; //Field offset: 0x2A8

	internal static event Action<InventoryItemView> 上世丗七业万丏丐一
	{
		[CompilerGenerated]
		 add { } //Length: 215
		[CompilerGenerated]
		 remove { } //Length: 215
	}

	internal event Action<InventoryItemView> 丟万丞丁丘与且丆丁
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal ItemRarity 七丄东丟丁不丕丟丆
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public 下丅上丐丆丁丄丒丗 丄一万三不东丒丂东
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public 丅万丟丂丆丙且一丂 丅万丟丂丆丙且一丂
	{
		[CompilerGenerated]
		 get { } //Length: 47
		[CompilerGenerated]
		private set { } //Length: 57
	}

	internal int 业丈世丞业丞丘丁下
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal UIBasicSprite 丛丟东世丈三不上丘
	{
		 get { } //Length: 5
	}

	internal WidgetLayout 东三万丐业七万与丑
	{
		 get { } //Length: 8
	}

	internal UIBasicSprite 东下与三业万丆丂下
	{
		 get { } //Length: 5
	}

	public List<UILabel> 丝专专七丒业丕万丆
	{
		 get { } //Length: 5
	}

	internal bool 丞丄一世丙不丂丈丌
	{
		 get { } //Length: 8
	}

	internal bool 丟丐丒丆丆七丞丝一
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public InventoryItemView() { }

	[CompilerGenerated]
	public 下丅上丐丆丁丄丒丗 get_Context() { }

	[CompilerGenerated]
	public 丅万丟丂丆丙且一丂 get_ItemParams() { }

	public List<UILabel> get_NameLabels() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Setup(下丅上丐丆丁丄丒丗 丂一丈七丈丂且丂丑, 丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

	public void Setup(丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

	public void Setup(下丅上丐丆丁丄丒丗 丒专丐不丌丄丙丆丂) { }

	public void Setup(上丐三与下丕丛丈丘 丝三专丟万丑业丘丑) { }

	public void Setup(丆丗三下丗丕一丄丌 丒专丐不丌丄丙丆丂) { }

	public void Setup(OfferItem 丞上丒丛丟丄丛丅且) { }

	public void U_ShowItemInfo() { }

	private void 一丌七东不丁一万丅(与且业下丐丟丝丁丘 丘一与业丟三丛世丐) { }

	private string 丁丄与丒七丅丁业三(bool 与丁三丘世丘业丞丗) { }

	private bool 丁丒丐丐丙丄丄七三(下丅上丐丆丁丄丒丗 且丑丕丙万丝丑七丄) { }

	private void 丁丗上万丄丝丂丙一(int 丄丌丝丒东世丙业丂, int 万且与东丂丙丈丕专) { }

	[CompilerGenerated]
	internal void 丂丒专业丁丅万一丗(Action<InventoryItemView> 丁丗世下七丒丑丏丒) { }

	internal UIBasicSprite 丄丈上万丞世万丄丘() { }

	[CompilerGenerated]
	private void 万丘丕丒上丑丞丄东(ItemRarity 丁丗世下七丒丑丏丒) { }

	private void 三丄丌丗丂万且丗东() { }

	internal bool 三丌丒不丂丆丘下丐() { }

	[CompilerGenerated]
	private void 上丁丛丁七丟丂丘东(int 丁丗世下七丒丑丏丒) { }

	private void 下七丞丄不丒上丞业(丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

	private void 下丏上丁丒一丐业丞(ItemRarity 专丆万丘业世丌专与) { }

	private Texture 丌丞丒东且丂东下丁(下丅上丐丆丁丄丒丗 丒专丐不丌丄丙丆丂) { }

	[CompilerGenerated]
	internal void 与丌丌丐且丏丆丆下(Action<InventoryItemView> 丁丗世下七丒丑丏丒) { }

	internal static Texture 丐且丂下丄丒且与丄(ItemRarity 业丁丒七丗专丄三且) { }

	[CompilerGenerated]
	private void 丒丅丈丟丛丞丆丆丞(UILabel 丈丘专丁丒万丄丒丝) { }

	private void 丒万丁丆一丕丞下丛(丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

	[CompilerGenerated]
	private void 丒世万一丘上万丏丟(丅万丟丂丆丙且一丂 丁丗世下七丒丑丏丒) { }

	private void 专丒七不丘丘丞丅丝(int 上业与丏业下七丅万) { }

	private void 且丁世业上丞一丗专() { }

	[CompilerGenerated]
	internal bool 且丗三丗丂专丐丗且() { }

	internal void 且丘丌一业丘万与丏(ItemRarity 专丆万丘业世丌专与) { }

	[CompilerGenerated]
	internal void 丕丁丂一与东丏丙丗(bool 丁丗世下七丒丑丏丒) { }

	private void 世七丕丑丗万业七丝(丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

	private void 丘丛且丄丘世东丅丈(丒丘丁丆东三丑丝丌 不上不三且丅业丆丅) { }

	internal UIBasicSprite 丙一丅丘丐丙丘七专() { }

	private void 丙丈业丂不不丏万专(int 丘丙丝与专丆东丞丘, int 丒丑丙丒一丁丄世不) { }

	[CompilerGenerated]
	private void 丙下丒丞下且东丐丘(UILabel 丈丘专丁丒万丄丒丝) { }

	[CompilerGenerated]
	internal static void 业与且世丅东丑万万(Action<InventoryItemView> 丁丗世下七丒丑丏丒) { }

	private void 业丛丛丟丐丏丗丝丆() { }

	[CompilerGenerated]
	internal int 丛下与世丞丂丈丕东() { }

	private void 丛丘丗丂丗丘世与下() { }

	private void 丝下上丁丞业丄专丌(丑丘东丒世丑丑下丗 丌丙丛专丒专不东丛) { }

	internal WidgetLayout 丝世丕且丙丟世丐丈() { }

	private void 丞丈且丛丞丄丅丞不() { }

	[CompilerGenerated]
	internal static void 丞丒丗丅丐丐丝丈业(Action<InventoryItemView> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丞丕万下丅丘丐一东(下丅上丐丆丁丄丒丗 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal ItemRarity 丞丝专丗丆丄下丁丂() { }

	private void 丟不丂丅丈与与丛丈() { }

	private void 丟丐丂丗上丙丄丅丒() { }

}
