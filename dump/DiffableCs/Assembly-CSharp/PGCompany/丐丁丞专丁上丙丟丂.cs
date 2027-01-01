namespace PGCompany;

internal sealed class 丐丁丞专丁上丙丟丂
{
	[JsonProperty(PropertyName = "i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
	[JsonProperty(PropertyName = "pt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string PriceTier; //Field offset: 0x18
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty(PropertyName = "pi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅万丟丂丆丙且一丂 PriceItem; //Field offset: 0x20
	[JsonProperty(PropertyName = "st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal DateTime StartTime; //Field offset: 0x60
	[JsonProperty(PropertyName = "et", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal DateTime EndTime; //Field offset: 0x68
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty(PropertyName = "lt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 LifeTime; //Field offset: 0x70
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty(PropertyName = "cd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 Cooldown; //Field offset: 0x78
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty(PropertyName = "cdb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 CooldownOnBuy; //Field offset: 0x80
	[DefaultValue(1)]
	[JsonProperty(PropertyName = "go", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int GuiOrder; //Field offset: 0x88
	[JsonProperty(PropertyName = "bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 BuyLimit; //Field offset: 0x8C
	[JsonProperty(PropertyName = "gri", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 GroupIndex; //Field offset: 0x94
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 Priority; //Field offset: 0x9C
	[JsonProperty(PropertyName = "gui", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 GuiIndex; //Field offset: 0xA4
	[JsonProperty(PropertyName = "guid", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 GuiIndexDouble; //Field offset: 0xAC
	[DefaultValue(三万世丑丅丗与与专::All (1))]
	[JsonProperty(PropertyName = "plt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 三万世丑丅丗与与专 PlatformType; //Field offset: 0xB4
	[JsonProperty(PropertyName = "pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丘业不东丄丂下下丂> Platforms; //Field offset: 0xB8
	[DefaultValue(True)]
	[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEnable; //Field offset: 0xC0
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0xC8
	[JsonProperty(PropertyName = "ar", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal Dictionary<int, 丅万丟丂丆丙且一丂> AlternateRewards; //Field offset: 0xD0
	[JsonProperty(PropertyName = "ma", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丌三丆丙东丄丕世> ModifyAttributeDatas; //Field offset: 0xD8
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty(PropertyName = "lpc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 LobbyPopupCooldown; //Field offset: 0xE0
	[JsonProperty(PropertyName = "igc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IgnoreGlobalAndGroupCooldown; //Field offset: 0xE8
	[JsonProperty(PropertyName = "pp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 PopupPriority; //Field offset: 0xEC
	[DefaultValue(丒丟丈专上丈且丂丕::Default (1))]
	[JsonProperty(PropertyName = "t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丒丟丈专上丈且丂丕 Type; //Field offset: 0xF4
	[JsonProperty(PropertyName = "bo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丝且世丝丐业丏丂丟> BindedOffers; //Field offset: 0xF8
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty(PropertyName = "prt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 OffsetPreviewTime; //Field offset: 0x100
	[JsonProperty(PropertyName = "sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 _showPreview; //Field offset: 0x108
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
	[DefaultValue(丆丕丒万丌丐丝丅一::MainStore (74))]
	[JsonProperty(PropertyName = "occ", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丆丕丒万丌丐丝丅一 ObtainCurrencyCause; //Field offset: 0x120
	[JsonProperty(PropertyName = "pts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丕万世七且丒丟丘丒> PlacesToShow; //Field offset: 0x128
	[JsonProperty(PropertyName = "ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Expression; //Field offset: 0x130
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty(PropertyName = "tr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 TimeRepeat; //Field offset: 0x138
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty(PropertyName = "sueb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 SecondsUntilEndToShowBanner; //Field offset: 0x140
	[JsonProperty(PropertyName = "ag", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool AsAGift; //Field offset: 0x148
	[JsonProperty(PropertyName = "aghn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool AsAGiftHideNick; //Field offset: 0x149
	[JsonProperty(PropertyName = "pso", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool PersonalOnly; //Field offset: 0x14A
	[JsonProperty(PropertyName = "ac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<string> AvailableCountries; //Field offset: 0x150
	[JsonProperty(PropertyName = "uac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<string> UnavailableCountries; //Field offset: 0x158
	[JsonProperty(PropertyName = "fdl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ForDeeplink; //Field offset: 0x160
	[JsonProperty(PropertyName = "soe", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowOnlyIfAvailableByExpression; //Field offset: 0x161
	[JsonProperty(PropertyName = "twid", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int TemporaryWeaponId; //Field offset: 0x164
	[JsonProperty(PropertyName = "cbi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 ChainBalanceId; //Field offset: 0x168

	[JsonIgnore]
	internal bool 与不丝丏丈丑丝丘与
	{
		 get { } //Length: 88
	}

	public 丐丁丞专丁上丙丟丂() { }

	internal bool 专业专丈丘东丝丛世() { }

}
