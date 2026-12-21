namespace PGCompany.ShopSystem;

internal class 丕丘丞世丕丑丄七万
{
	[JsonProperty("i")]
	internal int Id; //Field offset: 0x10
	[JsonProperty("t")]
	internal string ShopTab; //Field offset: 0x18
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(七丐丞丒业一一三世))]
	internal List<七丗丛丁丗与三不万> ItemReward; //Field offset: 0x20
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(七丐丞丒业一一三世))]
	internal List<七丗丛丁丗与三不万> ItemPrice; //Field offset: 0x28
	[JsonProperty("ca", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丕七东丟丄且丗万东))]
	internal List<丞世世丑七丗专丙下> ConditionAttr; //Field offset: 0x30
	[JsonProperty("o")]
	internal int Order; //Field offset: 0x38
	[JsonProperty("im", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string Image; //Field offset: 0x40
	[JsonProperty("hb", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool HideBuyed; //Field offset: 0x48
	[JsonProperty("hl", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool HideLocked; //Field offset: 0x49
	[JsonProperty("cd", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丅丂丈丄丆丟专丟万 Cooldown; //Field offset: 0x4C
	[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int ShopOfferGui; //Field offset: 0x54

	public 丕丘丞世丕丑丄七万() { }

}
