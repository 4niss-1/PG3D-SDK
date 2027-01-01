//Type is in global namespace

internal class 一七业丆丞丘丙丛丑
{
	[JsonProperty("max_cnt")]
	internal int MaxChestsCount; //Field offset: 0x10
	[JsonProperty("drop_q")]
	internal List<丅丄丅一丕丂丝丐丑> DropQueue; //Field offset: 0x18
	[JsonProperty(PropertyName = "drop_m", ItemConverterType = typeof(StringEnumConverter))]
	internal List<三丌业丏专七丘三丕> DropModes; //Field offset: 0x20
	[JsonProperty("modp_c")]
	internal double CoinsForModulePoint; //Field offset: 0x28
	[JsonProperty("shard_mg")]
	internal double CoinsForCraftCurrency; //Field offset: 0x30

	public 一七业丆丞丘丙丛丑() { }

}
