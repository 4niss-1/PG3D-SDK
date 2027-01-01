namespace PGCompany.DataObjects;

public sealed class 东下且丁丌丕不丈且
{
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 Priority; //Field offset: 0x18
	[JsonProperty("ie", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEnable; //Field offset: 0x20
	[DefaultValue(null)]
	[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Label; //Field offset: 0x28
	[DefaultValue(null)]
	[JsonProperty("pt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string PriceTier; //Field offset: 0x30
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty(PropertyName = "pi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅万丟丂丆丙且一丂 PriceItem; //Field offset: 0x38
	[JsonProperty("st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal DateTime StartTime; //Field offset: 0x78
	[JsonProperty("et", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal DateTime EndTime; //Field offset: 0x80
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 Cooldown; //Field offset: 0x88
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty("lt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 SubscriptionLifetime; //Field offset: 0x90
	[JsonProperty("r", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅万丟丂丆丙且一丂> ItemRewardOnBuy; //Field offset: 0x98
	[JsonProperty("rd", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅万丟丂丆丙且一丂> ItemsRewardDaily; //Field offset: 0xA0
	[JsonProperty("irse", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsResubscribeEnable; //Field offset: 0xA8
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty("rsot", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 ResubscriptionOfferTime; //Field offset: 0xAC
	[JsonProperty("irsb", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅万丟丂丆丙且一丂> ItemResubscribeBonus; //Field offset: 0xB8
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty("lpc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 LobbyPopupCooldown; //Field offset: 0xC0
	[JsonProperty("gog", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 GameOfferGui; //Field offset: 0xC8
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty("crc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 CollectRewardCooldown; //Field offset: 0xD0
	[DefaultValue(null)]
	[JsonProperty("exp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Expression; //Field offset: 0xD8
	[JsonProperty("gdrb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool GiveDailyRewardOnBuy; //Field offset: 0xE0
	[JsonProperty("tw", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 TemporaryWeaponId; //Field offset: 0xE4
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty("lcd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 LastChanceDuration; //Field offset: 0xEC
	[JsonProperty("pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 PurchaseLimit; //Field offset: 0xF4

	public 东下且丁丌丕不丈且() { }

}
