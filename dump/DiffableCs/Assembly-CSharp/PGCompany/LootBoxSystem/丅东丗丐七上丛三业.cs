namespace PGCompany.LootBoxSystem;

[JsonConverter(typeof(七一丐一东丗丆且与))]
[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丅东丗丐七上丛三业
{
	[JsonProperty("r")]
	internal string RateId; //Field offset: 0x10
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 AttributeIndex; //Field offset: 0x18
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丛丞丏专世丏下不丛 Type; //Field offset: 0x20
	[JsonProperty("v", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 Value; //Field offset: 0x24

	[JsonIgnore]
	internal 丑丘丅丐丈三丅且丒 丑丘丅丐丈三丅且丒
	{
		 get { } //Length: 11
	}

	public 丅东丗丐七上丛三业() { }

	internal 丑丘丅丐丈三丅且丒 三丙不丒万丈丆上业() { }

}
