namespace PGCompany.LootBoxSystem;

[JsonConverter(typeof(丄一丟丒丐丅丛丌丑))]
[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丟七丄丈业世丗七丅
{
	[JsonProperty("ri")]
	internal 丝且世丝丐业丏丂丟 LootRateIndex; //Field offset: 0x10
	[DefaultValue("Default001")]
	[JsonProperty("rg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string LootGroup; //Field offset: 0x18
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丏三一丌丞下丝丘且 Chance; //Field offset: 0x20
	[JsonProperty("r", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
	internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x38
	[DefaultValue(1)]
	[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Order; //Field offset: 0x40
	[DefaultValue(1)]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Priority; //Field offset: 0x44

	public 丟七丄丈业世丗七丅() { }

	public override string ToString() { }

}
