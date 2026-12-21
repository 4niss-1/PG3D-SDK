namespace PGCompany.PixelPass;

internal sealed class 丑丑丏丕下丟丕东丗
{
	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 SeasonId; //Field offset: 0x10
	[JsonProperty("sn")]
	internal string SeasonName; //Field offset: 0x18
	[JsonProperty("s")]
	internal DateTime StartDate; //Field offset: 0x20
	[JsonProperty("e")]
	internal DateTime EndDate; //Field offset: 0x28
	[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowPresentation; //Field offset: 0x30
	[JsonProperty("vc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 VideoDailyCount; //Field offset: 0x34
	[JsonProperty(PropertyName = "etr", ItemConverterType = typeof(七丐丞丒业一一三世))]
	internal List<七丗丛丁丗与三不万> EliteTaskRewards; //Field offset: 0x40
	[JsonProperty(PropertyName = "etp", ItemConverterType = typeof(七丐丞丒业一一三世))]
	internal List<七丗丛丁丗与三不万> EliteTaskPreviewed; //Field offset: 0x48
	[JsonProperty(PropertyName = "tp", ItemConverterType = typeof(七丐丞丒业一一三世))]
	internal List<七丗丛丁丗与三不万> TaskPreviewed; //Field offset: 0x50
	[JsonProperty("etf", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 EliteTaskRewardsIsFree; //Field offset: 0x58
	[JsonConverter(typeof(七丐丞丒业一一三世))]
	[JsonProperty("lp")]
	internal 七丗丛丁丗与三不万 LevelPrice; //Field offset: 0x60
	[JsonConverter(typeof(七丐丞丒业一一三世))]
	[JsonProperty("pp")]
	internal 七丗丛丁丗与三不万 PremiumPrice; //Field offset: 0xA0
	[JsonConverter(typeof(七丐丞丒业一一三世))]
	[JsonProperty("po")]
	internal 七丗丛丁丗与三不万 PremiumPriceOld; //Field offset: 0xE0
	[JsonProperty("ps")]
	internal 丅丂丈丄丆丟专丟万 PremiumPriceSale; //Field offset: 0x120
	[JsonConverter(typeof(七丐丞丒业一一三世))]
	[JsonProperty("ppb")]
	internal 七丗丛丁丗与三不万 PremiumPackPrice; //Field offset: 0x128
	[JsonConverter(typeof(七丐丞丒业一一三世))]
	[JsonProperty("ppo")]
	internal 七丗丛丁丗与三不万 PremiumPackPriceOld; //Field offset: 0x168
	[JsonProperty("dpb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 PremiumPackPriceSale; //Field offset: 0x1A8
	[JsonProperty("pbl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 PremiumBuyLevels; //Field offset: 0x1B0
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty("sbpc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 ShowBuyPremiumCooldown; //Field offset: 0x1B8
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty("hc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int HintCooldown; //Field offset: 0x1C0
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty("owc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int OfferWindowCooldown; //Field offset: 0x1C4
	[JsonProperty("bt")]
	internal string BannerType; //Field offset: 0x1C8
	[JsonProperty(PropertyName = "ppi", ItemConverterType = typeof(七丐丞丒业一一三世))]
	internal List<七丗丛丁丗与三不万> PremiumPackBonusItems; //Field offset: 0x1D0
	[JsonProperty("lpr")]
	internal List<不丞三且不丅东丅丁> LevelPriceRanges; //Field offset: 0x1D8
	[JsonProperty("bcp")]
	internal List<Int32> BonusChestPrices; //Field offset: 0x1E0
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty("lsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int LobbyShowBuyPremiumCooldown; //Field offset: 0x1E8
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty("twt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int TokenWarningTime; //Field offset: 0x1EC
	[JsonProperty("tc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TokenConversion; //Field offset: 0x1F0

	public 丑丑丏丕下丟丕东丗() { }

}
