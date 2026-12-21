namespace PGCompany.LootBoxSystem;

[JsonConverter(typeof(下下丌丛万丙专与丌))]
[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 东三丐一一丞且丙且
{
	[JsonProperty("ri")]
	internal 丅丂丈丄丆丟专丟万 LootRateIndex; //Field offset: 0x10
	[DefaultValue("Default001")]
	[JsonProperty("rg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string LootGroup; //Field offset: 0x18
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 万丛世且丄丗丗东丆 Chance; //Field offset: 0x20
	[JsonProperty("r", ItemConverterType = typeof(七丐丞丒业一一三世))]
	internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x38
	[DefaultValue(1)]
	[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Order; //Field offset: 0x40
	[DefaultValue(1)]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int Priority; //Field offset: 0x44

	public 东三丐一一丞且丙且() { }

	public virtual string ToString() { }

}
