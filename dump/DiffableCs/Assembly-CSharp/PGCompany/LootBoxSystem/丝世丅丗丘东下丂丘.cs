namespace PGCompany.LootBoxSystem;

[JsonConverter(typeof(丞丝上丗丆下丑专丑))]
[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丝世丅丗丘东下丂丘
{
	[JsonProperty("r")]
	internal string RateId; //Field offset: 0x10
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 AttributeIndex; //Field offset: 0x18
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丈丘上丝丕业七上丗 Type; //Field offset: 0x20
	[JsonProperty("v", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 Value; //Field offset: 0x24

	[JsonIgnore]
	internal 丄丘丒丒丛丙万东万 丄丘丒丒丛丙万东万
	{
		internal get { } //Length: 11
	}

	public 丝世丅丗丘东下丂丘() { }

	internal 丄丘丒丒丛丙万东万 丅三丈东丂丗万丌丞() { }

}
