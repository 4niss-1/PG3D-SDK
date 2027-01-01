//Type is in global namespace

public class PlaceableItemSettings
{
	public enum 丏丗丄丞丂丕丗丁丂
	{
		GameObject = 0,
		Material = 1,
	}

	public enum 丙丝丂丝丒丌丒且七
	{
		None = 0,
		ClanFort_Defence = 1,
		ClanFort_Building = 2,
		ClanFort_Decoration = 3,
		ClanTank_Engine = 4,
		ClanTank_MainGun = 5,
		ClanTank_Turret = 6,
		ClanTank_Gadget = 7,
		ClanTank_Decoration = 8,
	}

	private const string CATEGORY_NAME_DECORATION; //Field offset: 0x0
	private const string SUBCATEGORY_NAME_FORT_GUARD; //Field offset: 0x0
	[JsonProperty("sp")]
	public string supercategory; //Field offset: 0x10
	[JsonProperty("ca")]
	public string category; //Field offset: 0x18
	[JsonProperty("sb")]
	public string subcategory; //Field offset: 0x20
	[JsonProperty("ic")]
	public string iconName; //Field offset: 0x28
	[JsonProperty("nk")]
	public string nameLocalizationKey; //Field offset: 0x30
	[JsonProperty("dk")]
	public string descriptionLocalizationKey; //Field offset: 0x38
	[JsonProperty("tp")]
	public 丙丝丂丝丒丌丒且七 itemType; //Field offset: 0x40
	[JsonProperty("cs")]
	public SquareFieldCellSize cellSize; //Field offset: 0x44
	[JsonProperty("ip")]
	public List<丂不万丂东七不丟下> infoProreties; //Field offset: 0x48
	[JsonProperty("se")]
	public List<且与且丌丅专专不丕> inShopEffects; //Field offset: 0x50
	[JsonProperty("n")]
	public string name; //Field offset: 0x58
	public PlaceableItemSettingsSO so; //Field offset: 0x60
	[JsonProperty("sd")]
	public bool showDirection; //Field offset: 0x68
	[JsonProperty("mf")]
	public bool moveableInFortField; //Field offset: 0x69
	[JsonProperty("ut")]
	public 丏丗丄丞丂丕丗丁丂 uploadItemType; //Field offset: 0x6C
	[JsonProperty("un")]
	public List<string> uploadItemNames; //Field offset: 0x70
	[JsonIgnore]
	private Nullable<bool> _isUnknown; //Field offset: 0x78

	[JsonIgnore]
	private 丛丅丘三丑丙丗丆丒 _buildingSettings
	{
		 get { } //Length: 46
	}

	[JsonIgnore]
	private PlaceableItemProperties _properties
	{
		 get { } //Length: 95
	}

	[JsonIgnore]
	private Upgrade _upgradeProperties
	{
		 get { } //Length: 436
	}

	[JsonIgnore]
	public string CategoryLocalizeName
	{
		 get { } //Length: 135
	}

	[JsonIgnore]
	public string CategoryName
	{
		 get { } //Length: 156
	}

	[JsonIgnore]
	internal 丒丘丁丆东三丑丝丌 ClanDivision
	{
		 get { } //Length: 104
	}

	internal float Cooldown
	{
		 get { } //Length: 71
	}

	internal float Damage
	{
		 get { } //Length: 244
	}

	internal float DamagePerSecond
	{
		 get { } //Length: 244
	}

	internal float Durability
	{
		 get { } //Length: 244
	}

	[JsonIgnore]
	internal int Energy
	{
		 get { } //Length: 111
	}

	[JsonIgnore]
	internal float HealthMonster
	{
		 get { } //Length: 762
	}

	public string Id
	{
		 get { } //Length: 129
		 set { } //Length: 148
	}

	[JsonIgnore]
	internal int Index
	{
		 get { } //Length: 35
	}

	[JsonIgnore]
	internal bool IsDecoration
	{
		 get { } //Length: 102
	}

	[JsonIgnore]
	internal bool IsGuard
	{
		 get { } //Length: 80
	}

	[JsonIgnore]
	internal bool IsKnownResources
	{
		 get { } //Length: 286
	}

	[JsonIgnore]
	internal bool IsPurchased
	{
		 get { } //Length: 208
	}

	internal bool IsUnknown
	{
		 get { } //Length: 217
	}

	internal bool IsUpgradable
	{
		 get { } //Length: 105
	}

	[JsonIgnore]
	internal ItemRarity ItemRarity
	{
		 get { } //Length: 104
	}

	[JsonIgnore]
	public Texture ItemTexure
	{
		 get { } //Length: 124
	}

	[JsonIgnore]
	internal int MaxUpgrade
	{
		 get { } //Length: 147
	}

	[JsonIgnore]
	internal int NextNextUpRewardPoints
	{
		 get { } //Length: 325
	}

	[JsonIgnore]
	internal float NextUpDamage
	{
		 get { } //Length: 247
	}

	internal float NextUpDamagePerSecond
	{
		 get { } //Length: 247
	}

	[JsonIgnore]
	internal float NextUpDurability
	{
		 get { } //Length: 247
	}

	[JsonIgnore]
	public int NextUpPower
	{
		 get { } //Length: 325
	}

	[JsonIgnore]
	internal int NextUpRewardPoints
	{
		 get { } //Length: 325
	}

	[JsonIgnore]
	public bool Placeable
	{
		 get { } //Length: 166
	}

	[JsonIgnore]
	public int Power
	{
		 get { } //Length: 36
	}

	internal 丕万丑丗丏丟万东丟 PurchasePrice
	{
		 get { } //Length: 513
	}

	[JsonIgnore]
	internal float Radius
	{
		 get { } //Length: 71
	}

	[JsonIgnore]
	public bool Removable
	{
		 get { } //Length: 22
	}

	[JsonIgnore]
	internal 丝且世丝丐业丏丂丟 RewardPoints
	{
		 get { } //Length: 30
	}

	[JsonIgnore]
	internal float SortingWeight
	{
		 get { } //Length: 106
	}

	[JsonIgnore]
	internal float Speed
	{
		 get { } //Length: 71
	}

	[JsonIgnore]
	public string SubategoryLocalizeName
	{
		 get { } //Length: 135
	}

	[JsonIgnore]
	public string SubcategoryName
	{
		 get { } //Length: 156
	}

	[JsonIgnore]
	public string SupercategoryName
	{
		 get { } //Length: 5
	}

	[JsonIgnore]
	public bool Unique
	{
		 get { } //Length: 71
	}

	[JsonIgnore]
	internal int Upgrade
	{
		 get { } //Length: 240
	}

	[JsonIgnore]
	internal 丝且世丝丐业丏丂丟 UpgradeCards
	{
		 get { } //Length: 30
	}

	[JsonIgnore]
	internal int UpgradeTime
	{
		 get { } //Length: 382
	}

	public PlaceableItemSettings() { }

	private 丛丅丘三丑丙丗丆丒 get__buildingSettings() { }

	private PlaceableItemProperties get__properties() { }

	private Upgrade get__upgradeProperties() { }

	public string get_CategoryLocalizeName() { }

	public string get_CategoryName() { }

	internal 丒丘丁丆东三丑丝丌 get_ClanDivision() { }

	internal float get_Cooldown() { }

	internal float get_Damage() { }

	internal float get_DamagePerSecond() { }

	internal float get_Durability() { }

	internal int get_Energy() { }

	internal float get_HealthMonster() { }

	public string get_Id() { }

	internal int get_Index() { }

	internal bool get_IsDecoration() { }

	internal bool get_IsGuard() { }

	internal bool get_IsKnownResources() { }

	internal bool get_IsPurchased() { }

	internal bool get_IsUnknown() { }

	internal bool get_IsUpgradable() { }

	internal ItemRarity get_ItemRarity() { }

	public Texture get_ItemTexure() { }

	internal int get_MaxUpgrade() { }

	internal int get_NextNextUpRewardPoints() { }

	internal float get_NextUpDamage() { }

	internal float get_NextUpDamagePerSecond() { }

	internal float get_NextUpDurability() { }

	public int get_NextUpPower() { }

	internal int get_NextUpRewardPoints() { }

	public bool get_Placeable() { }

	public int get_Power() { }

	internal 丕万丑丗丏丟万东丟 get_PurchasePrice() { }

	internal float get_Radius() { }

	public bool get_Removable() { }

	internal 丝且世丝丐业丏丂丟 get_RewardPoints() { }

	internal float get_SortingWeight() { }

	internal float get_Speed() { }

	public string get_SubategoryLocalizeName() { }

	public string get_SubcategoryName() { }

	public string get_SupercategoryName() { }

	public bool get_Unique() { }

	internal int get_Upgrade() { }

	internal 丝且世丝丐业丏丂丟 get_UpgradeCards() { }

	internal int get_UpgradeTime() { }

	public void set_Id(string 丁丗世下七丒丑丏丒) { }

	public int 丄丒丙丅一七东丗丆() { }

	public int 丅丂丟丈丂一丄丈且(int 一丂东三东三东丈三) { }

	internal 丁万丒东不下丕丞一 丅丑万丄且丁且业丏() { }

	internal 丁万丒东不下丕丞一 万丁丏世丞丕丆丂丅() { }

	internal 丕丐丒丁丑一丛业业 三丝丑丁丆下下与丕() { }

	public Texture 下丒且丗丄丞专丁且() { }

	public string 与世且与三丏丁三丕() { }

	public string 丙下一七与丒丆丟丕() { }

	internal 丁万丒东不下丕丞一 丙与丗丐丘丘丟丛丏() { }

	internal int 丟且丗丂丅专与万丒(int 万万业三世丆丐下三) { }

}
