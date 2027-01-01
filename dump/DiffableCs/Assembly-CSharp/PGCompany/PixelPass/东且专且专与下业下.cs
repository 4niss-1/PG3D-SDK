namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 东且专且专与下业下
{
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丁世丁丈七丆丆丈与> Types; //Field offset: 0x18
	[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 TaskId; //Field offset: 0x20
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 NeededCount; //Field offset: 0x28
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x30

	public 东且专且专与下业下() { }

}
