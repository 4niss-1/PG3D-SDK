namespace PGCompany.ShopSystem;

internal class 不丟与丕下丛丞东丌
{
	[JsonProperty("i")]
	internal int Id; //Field offset: 0x10
	[JsonProperty("t")]
	internal string ShopTab; //Field offset: 0x18
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
	internal List<丅万丟丂丆丙且一丂> ItemReward; //Field offset: 0x20
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
	internal List<丅万丟丂丆丙且一丂> ItemPrice; //Field offset: 0x28
	[JsonProperty("ca", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丈丛与丝丆业丑且且))]
	internal List<丅丑丌丄万丌丅丁丈> ConditionAttr; //Field offset: 0x30
	[JsonProperty("o")]
	internal int Order; //Field offset: 0x38
	[JsonProperty("im", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string Image; //Field offset: 0x40
	[JsonProperty("hb", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool HideBuyed; //Field offset: 0x48
	[JsonProperty("hl", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool HideLocked; //Field offset: 0x49
	[JsonProperty("cd", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丝且世丝丐业丏丂丟 Cooldown; //Field offset: 0x4C
	[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int ShopOfferGui; //Field offset: 0x54

	public 不丟与丕下丛丞东丌() { }

}
