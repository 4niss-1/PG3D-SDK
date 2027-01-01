namespace PGCompany.LootBoxSystem;

[JsonConverter(typeof(丈三丕万丁丛丈丛与))]
[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 七丝丘丟东业丁丟丞
{
	[JsonProperty("i")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("in")]
	internal 丝且世丝丐业丏丂丟 LootBoxIndex; //Field offset: 0x18
	[JsonProperty("ri")]
	internal 丝且世丝丐业丏丂丟 LootRateIndex; //Field offset: 0x20
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[丈丐专丝丝丟七丅三(1)]
	internal 丝且世丝丐业丏丂丟 Count; //Field offset: 0x28
	[JsonProperty("ch", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丏三一丌丞下丝丘且 Chance; //Field offset: 0x30
	[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 LootGroup; //Field offset: 0x44
	[DefaultValue(1)]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Priority; //Field offset: 0x4C

	public 七丝丘丟东业丁丟丞() { }

}
