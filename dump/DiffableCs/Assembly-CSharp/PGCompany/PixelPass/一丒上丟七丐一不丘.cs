namespace PGCompany.PixelPass;

internal sealed class 一丒上丟七丐一不丘
{
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 SeasonId; //Field offset: 0x10
	[JsonProperty("sn")]
	internal string SeasonName; //Field offset: 0x18
	[JsonProperty("s")]
	internal DateTime StartDate; //Field offset: 0x20
	[JsonProperty("e")]
	internal DateTime EndDate; //Field offset: 0x28
	[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowPresentation; //Field offset: 0x30
	[JsonProperty("vc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 VideoDailyCount; //Field offset: 0x34
	[JsonProperty(PropertyName = "etr", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
	internal List<丅万丟丂丆丙且一丂> EliteTaskRewards; //Field offset: 0x40
	[JsonProperty(PropertyName = "etp", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
	internal List<丅万丟丂丆丙且一丂> EliteTaskPreviewed; //Field offset: 0x48
	[JsonProperty(PropertyName = "tp", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
	internal List<丅万丟丂丆丙且一丂> TaskPreviewed; //Field offset: 0x50
	[JsonProperty("etf", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 EliteTaskRewardsIsFree; //Field offset: 0x58
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty("lp")]
	internal 丅万丟丂丆丙且一丂 LevelPrice; //Field offset: 0x60
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty("pp")]
	internal 丅万丟丂丆丙且一丂 PremiumPrice; //Field offset: 0xA0
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty("po")]
	internal 丅万丟丂丆丙且一丂 PremiumPriceOld; //Field offset: 0xE0
	[JsonProperty("ps")]
	internal 丝且世丝丐业丏丂丟 PremiumPriceSale; //Field offset: 0x120
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty("ppb")]
	internal 丅万丟丂丆丙且一丂 PremiumPackPrice; //Field offset: 0x128
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty("ppo")]
	internal 丅万丟丂丆丙且一丂 PremiumPackPriceOld; //Field offset: 0x168
	[JsonProperty("dpb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 PremiumPackPriceSale; //Field offset: 0x1A8
	[JsonProperty("pbl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 PremiumBuyLevels; //Field offset: 0x1B0
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty("sbpc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 ShowBuyPremiumCooldown; //Field offset: 0x1B8
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty("hc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int HintCooldown; //Field offset: 0x1C0
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty("owc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int OfferWindowCooldown; //Field offset: 0x1C4
	[JsonProperty("bt")]
	internal string BannerType; //Field offset: 0x1C8
	[JsonProperty(PropertyName = "ppi", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
	internal List<丅万丟丂丆丙且一丂> PremiumPackBonusItems; //Field offset: 0x1D0
	[JsonProperty("lpr")]
	internal List<丘与七东丘丄丛与一> LevelPriceRanges; //Field offset: 0x1D8
	[JsonProperty("bcp")]
	internal List<int> BonusChestPrices; //Field offset: 0x1E0
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty("lsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int LobbyShowBuyPremiumCooldown; //Field offset: 0x1E8
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty("twt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int TokenWarningTime; //Field offset: 0x1EC
	[JsonProperty("tc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TokenConversion; //Field offset: 0x1F0

	public 一丒上丟七丐一不丘() { }

}
