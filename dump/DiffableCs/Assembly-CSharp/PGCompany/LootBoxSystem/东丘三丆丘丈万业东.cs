namespace PGCompany.LootBoxSystem;

[JsonConverter(typeof(丐丁丏七丁丕上东丏))]
[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 东丘三丆丘丈万业东
{
	[JsonProperty("i")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("in")]
	internal 丅丂丈丄丆丟专丟万 LootBoxIndex; //Field offset: 0x18
	[JsonProperty("ri")]
	internal 丅丂丈丄丆丟专丟万 LootRateIndex; //Field offset: 0x20
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[世且丑万不不丗丝丈(1)]
	internal 丅丂丈丄丆丟专丟万 Count; //Field offset: 0x28
	[JsonProperty("ch", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 万丛世且丄丗丗东丆 Chance; //Field offset: 0x30
	[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 LootGroup; //Field offset: 0x44
	[DefaultValue(1)]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Priority; //Field offset: 0x4C

	public 东丘三丆丘丈万业东() { }

}
