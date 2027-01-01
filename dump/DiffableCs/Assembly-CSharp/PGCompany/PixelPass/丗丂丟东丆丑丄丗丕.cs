namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丗丂丟东丆丑丄丗丕
{
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
	[JsonProperty("sd")]
	internal 丝且世丝丐业丏丂丟 StartDay; //Field offset: 0x18
	[JsonProperty("ti")]
	internal 丝且世丝丐业丏丂丟 TaskId; //Field offset: 0x20
	[DefaultValue(丁世丁丈七丆丆丈与::Daily (1))]
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁世丁丈七丆丆丈与 Type; //Field offset: 0x28
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 NeededCount; //Field offset: 0x2C
	[JsonProperty("f", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 IsFree; //Field offset: 0x34
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 Ads; //Field offset: 0x3C
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x48

	public 丗丂丟东丆丑丄丗丕() { }

}
