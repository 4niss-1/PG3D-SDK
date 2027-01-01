namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丛丌万丘专一丌丟万
{
	[JsonProperty("l")]
	internal 丝且世丝丐业丏丂丟 Level; //Field offset: 0x10
	[DefaultValue(丈且丘专丂丒丞三七::Regular (2))]
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丈且丘专丂丒丞三七 Type; //Field offset: 0x18
	[JsonProperty("p")]
	internal 丝且世丝丐业丏丂丟 NumPage; //Field offset: 0x1C
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 Exp; //Field offset: 0x24
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x30
	[JsonProperty(PropertyName = "ar", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅万丟丂丆丙且一丂> AlternativeRewards; //Field offset: 0x38
	[JsonProperty("f", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 IsFree; //Field offset: 0x40
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsCool; //Field offset: 0x48
	[JsonProperty("vc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsVeryCool; //Field offset: 0x49
	[JsonProperty("sb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 业上丏丄丟丅丂丐丞 ShowOnBuyCard; //Field offset: 0x4C

	public 丛丌万丘专一丌丟万() { }

}
