//Type is in global namespace

internal class 丗丝专丘丄丗丝丗下
{
	[JsonProperty("max_cnt")]
	internal int MaxChestsCount; //Field offset: 0x10
	[JsonProperty("drop_q")]
	internal List<丁丆下丌三业不与丘> DropQueue; //Field offset: 0x18
	[JsonProperty(PropertyName = "drop_m", ItemConverterType = typeof(StringEnumConverter))]
	internal List<丅丐不丈丐下丒丝丈> DropModes; //Field offset: 0x20
	[JsonProperty("modp_c")]
	internal double CoinsForModulePoint; //Field offset: 0x28
	[JsonProperty("shard_mg")]
	internal double CoinsForCraftCurrency; //Field offset: 0x30

	public 丗丝专丘丄丗丝丗下() { }

}
