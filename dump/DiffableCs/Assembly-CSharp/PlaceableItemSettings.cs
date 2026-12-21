//Type is in global namespace

public class PlaceableItemSettings
{
	internal enum 万丂三与业世业丐专 : int
	{
		GameObject = 0,
		Material = 1,
	}

	internal enum 丟丁丅丈且丐万丗丅 : int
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
	public 丟丁丅丈且丐万丗丅 itemType; //Field offset: 0x40
	[JsonProperty("cs")]
	public SquareFieldCellSize cellSize; //Field offset: 0x44
	[JsonProperty("ip")]
	public List<世丆丕丞不丘丑丗业> infoProreties; //Field offset: 0x48
	[JsonProperty("se")]
	public List<丟丐丐东三丙丏丛丗> inShopEffects; //Field offset: 0x50
	[JsonProperty("n")]
	public string name; //Field offset: 0x58
	public PlaceableItemSettingsSO so; //Field offset: 0x60
	[JsonProperty("sd")]
	public bool showDirection; //Field offset: 0x68
	[JsonProperty("mf")]
	public bool moveableInFortField; //Field offset: 0x69
	[JsonProperty("ut")]
	public 万丂三与业世业丐专 uploadItemType; //Field offset: 0x6C
	[JsonProperty("un")]
	public List<String> uploadItemNames; //Field offset: 0x70
	[JsonIgnore]
	private Nullable<Boolean> _isUnknown; //Field offset: 0x78

	[JsonIgnore]
	private 丅丐丏世一一丛业东 _buildingSettings
	{
		private get { } //Length: 46
	}

	[JsonIgnore]
	private PlaceableItemProperties _properties
	{
		private get { } //Length: 95
	}

	[JsonIgnore]
	private Upgrade _upgradeProperties
	{
		private get { } //Length: 436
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
	internal 与丒丟三丆不不丙丗 ClanDivision
	{
		internal get { } //Length: 104
	}

	internal float Cooldown
	{
		internal get { } //Length: 71
	}

	internal float Damage
	{
		internal get { } //Length: 244
	}

	internal float DamagePerSecond
	{
		internal get { } //Length: 244
	}

	internal float Durability
	{
		internal get { } //Length: 244
	}

	[JsonIgnore]
	internal int Energy
	{
		internal get { } //Length: 111
	}

	[JsonIgnore]
	internal float HealthMonster
	{
		internal get { } //Length: 762
	}

	public string Id
	{
		 get { } //Length: 129
		 set { } //Length: 148
	}

	[JsonIgnore]
	internal int Index
	{
		internal get { } //Length: 35
	}

	[JsonIgnore]
	internal bool IsDecoration
	{
		internal get { } //Length: 102
	}

	[JsonIgnore]
	internal bool IsGuard
	{
		internal get { } //Length: 80
	}

	[JsonIgnore]
	internal bool IsKnownResources
	{
		internal get { } //Length: 286
	}

	[JsonIgnore]
	internal bool IsPurchased
	{
		internal get { } //Length: 208
	}

	internal bool IsUnknown
	{
		internal get { } //Length: 217
	}

	internal bool IsUpgradable
	{
		internal get { } //Length: 105
	}

	[JsonIgnore]
	internal ItemRarity ItemRarity
	{
		internal get { } //Length: 104
	}

	[JsonIgnore]
	public Texture ItemTexure
	{
		 get { } //Length: 124
	}

	[JsonIgnore]
	internal int MaxUpgrade
	{
		internal get { } //Length: 147
	}

	[JsonIgnore]
	internal int NextNextUpRewardPoints
	{
		internal get { } //Length: 325
	}

	[JsonIgnore]
	internal float NextUpDamage
	{
		internal get { } //Length: 247
	}

	internal float NextUpDamagePerSecond
	{
		internal get { } //Length: 247
	}

	[JsonIgnore]
	internal float NextUpDurability
	{
		internal get { } //Length: 247
	}

	[JsonIgnore]
	public int NextUpPower
	{
		 get { } //Length: 325
	}

	[JsonIgnore]
	internal int NextUpRewardPoints
	{
		internal get { } //Length: 325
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

	internal 丘东丏不丟七丌一一 PurchasePrice
	{
		internal get { } //Length: 513
	}

	[JsonIgnore]
	internal float Radius
	{
		internal get { } //Length: 71
	}

	[JsonIgnore]
	public bool Removable
	{
		 get { } //Length: 22
	}

	[JsonIgnore]
	internal 丅丂丈丄丆丟专丟万 RewardPoints
	{
		internal get { } //Length: 30
	}

	[JsonIgnore]
	internal float SortingWeight
	{
		internal get { } //Length: 106
	}

	[JsonIgnore]
	internal float Speed
	{
		internal get { } //Length: 71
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
		internal get { } //Length: 240
	}

	[JsonIgnore]
	internal 丅丂丈丄丆丟专丟万 UpgradeCards
	{
		internal get { } //Length: 30
	}

	[JsonIgnore]
	internal int UpgradeTime
	{
		internal get { } //Length: 382
	}

	public PlaceableItemSettings() { }

	private 丅丐丏世一一丛业东 get__buildingSettings() { }

	private PlaceableItemProperties get__properties() { }

	private Upgrade get__upgradeProperties() { }

	public string get_CategoryLocalizeName() { }

	public string get_CategoryName() { }

	internal 与丒丟三丆不不丙丗 get_ClanDivision() { }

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

	internal 丘东丏不丟七丌一一 get_PurchasePrice() { }

	internal float get_Radius() { }

	public bool get_Removable() { }

	internal 丅丂丈丄丆丟专丟万 get_RewardPoints() { }

	internal float get_SortingWeight() { }

	internal float get_Speed() { }

	public string get_SubategoryLocalizeName() { }

	public string get_SubcategoryName() { }

	public string get_SupercategoryName() { }

	public bool get_Unique() { }

	internal int get_Upgrade() { }

	internal 丅丂丈丄丆丟专丟万 get_UpgradeCards() { }

	internal int get_UpgradeTime() { }

	public void set_Id(string 丒丂丐丘丂三丅丐丕) { }

	internal 丘不业丄且上东业丅 丁丙丝丌丝丟业东上() { }

	public string 万丙丏且丝不一丘丟() { }

	internal 丘不业丄且上东业丅 丈丝七世丆丘三丐且() { }

	public Texture 下丄丙丗丈业丗丅丝() { }

	public int 下上且且丌丏上下世(int 丂丝丒一丂丝丕丐丑) { }

	internal 丘不业丄且上东业丅 不丒丌丒专且丛东业() { }

	public string 与丁丗万丌丕下与七() { }

	public int 丕丅丞下万与丄不丈() { }

	internal int 业丘丅丛丏丕不业丘(int 丗丘丈丌丗丛丗丒丌) { }

	internal 七与丟下万丘丘丌丙 业丞丆丒丁下丆丐丏() { }

}
