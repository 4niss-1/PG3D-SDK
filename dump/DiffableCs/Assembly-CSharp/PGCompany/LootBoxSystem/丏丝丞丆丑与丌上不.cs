namespace PGCompany.LootBoxSystem;

[JsonConverter(typeof(丌业七丙丞上且丆东))]
[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丏丝丞丆丑与丌上不
{
	[JsonProperty("r")]
	internal string RateId; //Field offset: 0x10
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 AttributeIndex; //Field offset: 0x18
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丏丅世上丛丈丝不 Type; //Field offset: 0x20
	[JsonProperty("v", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 Value; //Field offset: 0x24

	[JsonIgnore]
	internal 丄丘丒丒丛丙万东万 丄丘丒丒丛丙万东万
	{
		internal get { } //Length: 11
	}

	public 丏丝丞丆丑与丌上不() { }

	internal 丄丘丒丒丛丙万东万 丅三丈东丂丗万丌丞() { }

}
