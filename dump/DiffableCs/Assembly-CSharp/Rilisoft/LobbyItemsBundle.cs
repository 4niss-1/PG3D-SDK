namespace Rilisoft;

public class LobbyItemsBundle
{
	internal const string BANDLE_ID_MY; //Field offset: 0x0
	internal const string BUNDLE_ID_WINTER; //Field offset: 0x0
	internal const string BUNDLE_INAPP_ACTION_KEY; //Field offset: 0x0
	private List<丈丌丗丟万丄丐丛丗> _items; //Field offset: 0x10
	[CompilerGenerated]
	private 丘东丏不丟七丌一一 <CoinsReward>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private 丘东丏不丟七丌一一 <GemsReward>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ItemRecord <WeaponReward>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private decimal <ContentRealPrice>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private decimal <ContentGemsPrice>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private decimal <Profit>k__BackingField; //Field offset: 0x50
	[SerializeField]
	private string _id; //Field offset: 0x60
	[SerializeField]
	private string _localizationKey; //Field offset: 0x68
	[SerializeField]
	private string _locDescriptionKey; //Field offset: 0x70
	[SerializeField]
	private int _sortOrder; //Field offset: 0x78
	[SerializeField]
	private string _bindedEventName; //Field offset: 0x80

	public bool Available
	{
		 get { } //Length: 125
	}

	public string BindedEventName
	{
		 get { } //Length: 8
	}

	internal 丘东丏不丟七丌一一 BuyPrice
	{
		internal get { } //Length: 289
	}

	internal 丘东丏不丟七丌一一 CoinsReward
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private int CoinsRewardBase
	{
		private get { } //Length: 231
	}

	internal decimal ContentGemsPrice
	{
		[CompilerGenerated]
		internal get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal decimal ContentRealPrice
	{
		[CompilerGenerated]
		internal get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal IEnumerable<丈丌丗丟万丄丐丛丗> ExistsItems
	{
		internal get { } //Length: 237
	}

	internal 丘东丏不丟七丌一一 GemsReward
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private int GemsRewardBase
	{
		private get { } //Length: 231
	}

	public string Id
	{
		 get { } //Length: 5
	}

	internal bool IsMyBandle
	{
		internal get { } //Length: 61
	}

	internal IEnumerable<丈丌丗丟万丄丐丛丗> Items
	{
		internal get { } //Length: 254
	}

	public List<String> ItemsIds
	{
		 get { } //Length: 284
	}

	public string LocalizationLey
	{
		 get { } //Length: 5
	}

	public string LocDescriptionLey
	{
		 get { } //Length: 5
	}

	internal 东与丛丞丆丌丄丅专 MarketProduct
	{
		internal get { } //Length: 647
	}

	internal IEnumerable<丈丌丗丟万丄丐丛丗> NotExistsItems
	{
		internal get { } //Length: 237
	}

	internal decimal Profit
	{
		[CompilerGenerated]
		internal get { } //Length: 11
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int SortOrder
	{
		 get { } //Length: 4
	}

	private List<String> WeaponPrefabNames
	{
		private get { } //Length: 284
	}

	internal ItemRecord WeaponReward
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LobbyItemsBundle() { }

	public bool get_Available() { }

	public string get_BindedEventName() { }

	internal 丘东丏不丟七丌一一 get_BuyPrice() { }

	[CompilerGenerated]
	internal 丘东丏不丟七丌一一 get_CoinsReward() { }

	private int get_CoinsRewardBase() { }

	[CompilerGenerated]
	internal decimal get_ContentGemsPrice() { }

	[CompilerGenerated]
	internal decimal get_ContentRealPrice() { }

	internal IEnumerable<丈丌丗丟万丄丐丛丗> get_ExistsItems() { }

	[CompilerGenerated]
	internal 丘东丏不丟七丌一一 get_GemsReward() { }

	private int get_GemsRewardBase() { }

	public string get_Id() { }

	internal bool get_IsMyBandle() { }

	internal IEnumerable<丈丌丗丟万丄丐丛丗> get_Items() { }

	public List<String> get_ItemsIds() { }

	public string get_LocalizationLey() { }

	public string get_LocDescriptionLey() { }

	internal 东与丛丞丆丌丄丅专 get_MarketProduct() { }

	internal IEnumerable<丈丌丗丟万丄丐丛丗> get_NotExistsItems() { }

	[CompilerGenerated]
	internal decimal get_Profit() { }

	public int get_SortOrder() { }

	private List<String> get_WeaponPrefabNames() { }

	[CompilerGenerated]
	internal ItemRecord get_WeaponReward() { }

	[CompilerGenerated]
	private void set_CoinsReward(丘东丏不丟七丌一一 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void set_ContentGemsPrice(decimal 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void set_ContentRealPrice(decimal 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void set_GemsReward(丘东丏不丟七丌一一 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void set_Profit(decimal 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void set_WeaponReward(ItemRecord 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private bool 丄丙丆丗丗丏丝不丛(丈丌丗丟万丄丐丛丗 一丌万丈丝丗不丕丞) { }

	[CompilerGenerated]
	private bool 三丐三一丛丆且丟业(丈丌丗丟万丄丐丛丗 一丌万丈丝丗不丕丞) { }

	[CompilerGenerated]
	private bool 丏丌丘上业丗丆丑三(丈丌丗丟万丄丐丛丗 一丌万丈丝丗不丕丞) { }

	public void 丐一与专丐丂丗丁丌() { }

	internal void 且七七三丟丄丅东丌() { }

	internal string 丘且东丌丕丛丂与一() { }

	private decimal 丘业丘丛丆三下上一(decimal 丕业丕丄三丏丗七专) { }

	private void 丝丕丏丅丘丑东丕丆() { }

	private List<七丗丛丁丗与三不万> 丞七不丂丕专下不丈() { }

}
