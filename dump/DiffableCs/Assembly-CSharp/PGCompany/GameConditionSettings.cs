namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
internal class GameConditionSettings
{
	[JsonProperty("type", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丕丗万丆丗丘三世 Type; //Field offset: 0x10
	[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 IntParams; //Field offset: 0x14
	[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
	[JsonProperty("value", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 RequiredValue; //Field offset: 0x1C
	[JsonProperty(PropertyName = "svalue", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string StrRequiredValue; //Field offset: 0x28
	[JsonProperty("nc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 NeededCount; //Field offset: 0x30
	[DefaultValue(CategoryNames::None (9990000))]
	[JsonProperty(PropertyName = "ic", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal CategoryNames ItemCategory; //Field offset: 0x38
	[JsonProperty(PropertyName = "ii", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝且世丝丐业丏丂丟 ItemIndex; //Field offset: 0x3C
	[JsonProperty(PropertyName = "it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal OfferItemType ItemType; //Field offset: 0x44

	public GameConditionSettings() { }

}
