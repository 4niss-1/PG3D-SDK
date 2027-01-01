namespace PGCompany.LootBoxSystem;

[JsonConverter(typeof(丆七丌与下专世丛丄))]
[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 三丄下丛丕且丏丅万
{
	[JsonProperty("r")]
	internal string RateId; //Field offset: 0x10
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 AttributeIndex; //Field offset: 0x18
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丏下丙万万丈丂丅 Type; //Field offset: 0x20
	[JsonProperty("v", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 Value; //Field offset: 0x24

	[JsonIgnore]
	internal 丑丘丅丐丈三丅且丒 丑丘丅丐丈三丅且丒
	{
		 get { } //Length: 11
	}

	public 三丄下丛丕且丏丅万() { }

	internal 丑丘丅丐丈三丅且丒 三丙不丒万丈丆上业() { }

}
