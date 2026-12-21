namespace PGCompany;

internal sealed class 一下不不丘丂丅不且
{
	[JsonProperty(PropertyName = "i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
	[JsonProperty(PropertyName = "pt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string PriceTier; //Field offset: 0x18
	[JsonConverter(typeof(七丐丞丒业一一三世))]
	[JsonProperty(PropertyName = "pi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 七丗丛丁丗与三不万 PriceItem; //Field offset: 0x20
	[JsonProperty(PropertyName = "st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal DateTime StartTime; //Field offset: 0x60
	[JsonProperty(PropertyName = "et", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal DateTime EndTime; //Field offset: 0x68
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty(PropertyName = "lt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 LifeTime; //Field offset: 0x70
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty(PropertyName = "cd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 Cooldown; //Field offset: 0x78
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty(PropertyName = "cdb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 CooldownOnBuy; //Field offset: 0x80
	[DefaultValue(1)]
	[JsonProperty(PropertyName = "go", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int GuiOrder; //Field offset: 0x88
	[JsonProperty(PropertyName = "bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 BuyLimit; //Field offset: 0x8C
	[JsonProperty(PropertyName = "gri", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 GroupIndex; //Field offset: 0x94
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 Priority; //Field offset: 0x9C
	[JsonProperty(PropertyName = "gui", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 GuiIndex; //Field offset: 0xA4
	[JsonProperty(PropertyName = "guid", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 GuiIndexDouble; //Field offset: 0xAC
	[DefaultValue(丘三丛三丙丄丂七东::All (1))]
	[JsonProperty(PropertyName = "plt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丘三丛三丙丄丂七东 PlatformType; //Field offset: 0xB4
	[JsonProperty(PropertyName = "pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<三下且丑丁世丞丙丕> Platforms; //Field offset: 0xB8
	[DefaultValue(True)]
	[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEnable; //Field offset: 0xC0
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0xC8
	[JsonProperty(PropertyName = "ar", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal Dictionary<Int32, 七丗丛丁丗与三不万> AlternateRewards; //Field offset: 0xD0
	[JsonProperty(PropertyName = "ma", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丒丛丝与七丑丈东丙> ModifyAttributeDatas; //Field offset: 0xD8
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty(PropertyName = "lpc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 LobbyPopupCooldown; //Field offset: 0xE0
	[JsonProperty(PropertyName = "igc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IgnoreGlobalAndGroupCooldown; //Field offset: 0xE8
	[JsonProperty(PropertyName = "pp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 PopupPriority; //Field offset: 0xEC
	[DefaultValue(七万不业丅丏七三丛::Default (1))]
	[JsonProperty(PropertyName = "t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 七万不业丅丏七三丛 Type; //Field offset: 0xF4
	[JsonProperty(PropertyName = "bo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅丂丈丄丆丟专丟万> BindedOffers; //Field offset: 0xF8
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty(PropertyName = "prt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 OffsetPreviewTime; //Field offset: 0x100
	[JsonProperty(PropertyName = "sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 _showPreview; //Field offset: 0x108
	[DefaultValue(True)]
	[JsonProperty(PropertyName = "pos", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool PopupOnStart; //Field offset: 0x110
	[DefaultValue(True)]
	[JsonProperty(PropertyName = "emb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool EnableMiniBanner; //Field offset: 0x111
	[JsonProperty(PropertyName = "omb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int OrderMiniBanner; //Field offset: 0x114
	[JsonProperty(PropertyName = "ap", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string AnalyticsPrefix; //Field offset: 0x118
	[DefaultValue(下丅丏下丕丌一丐世::MainStore (74))]
	[JsonProperty(PropertyName = "occ", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 下丅丏下丕丌一丐世 ObtainCurrencyCause; //Field offset: 0x120
	[JsonProperty(PropertyName = "pts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丌丘东东与丙不东专> PlacesToShow; //Field offset: 0x128
	[JsonProperty(PropertyName = "ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Expression; //Field offset: 0x130
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty(PropertyName = "tr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 TimeRepeat; //Field offset: 0x138
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty(PropertyName = "sueb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 SecondsUntilEndToShowBanner; //Field offset: 0x140
	[JsonProperty(PropertyName = "ag", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool AsAGift; //Field offset: 0x148
	[JsonProperty(PropertyName = "aghn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool AsAGiftHideNick; //Field offset: 0x149
	[JsonProperty(PropertyName = "pso", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool PersonalOnly; //Field offset: 0x14A
	[JsonProperty(PropertyName = "ac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> AvailableCountries; //Field offset: 0x150
	[JsonProperty(PropertyName = "uac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> UnavailableCountries; //Field offset: 0x158
	[JsonProperty(PropertyName = "fdl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ForDeeplink; //Field offset: 0x160
	[JsonProperty(PropertyName = "soe", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowOnlyIfAvailableByExpression; //Field offset: 0x161
	[JsonProperty(PropertyName = "twid", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int TemporaryWeaponId; //Field offset: 0x164
	[JsonProperty(PropertyName = "cbi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 ChainBalanceId; //Field offset: 0x168

	[JsonIgnore]
	internal bool 丂丐丞丆上丛丑万丟
	{
		internal get { } //Length: 88
	}

	public 一下不不丘丂丅不且() { }

	internal bool 丆丝丑三丂丄丟丕丞() { }

}
