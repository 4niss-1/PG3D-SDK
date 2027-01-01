namespace PGCompany.DataObjects;

internal sealed class 一丂丕世专七丂丐丁
{
	[JsonProperty("tr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TimeRefresh; //Field offset: 0x10
	[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 Level; //Field offset: 0x18
	[JsonProperty("ip", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅万丟丂丆丙且一丂> ItemParams; //Field offset: 0x20

	public 一丂丕世专七丂丐丁() { }

}
