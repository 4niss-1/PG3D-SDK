namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
internal class GameConditionSettings
{
	[JsonProperty("type", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丈不万专不丗丗丙三 Type; //Field offset: 0x10
	[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 IntParams; //Field offset: 0x14
	[JsonConverter(typeof(三上丆丌丙三丙丛万))]
	[JsonProperty("value", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 RequiredValue; //Field offset: 0x1C
	[JsonProperty(PropertyName = "svalue", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string StrRequiredValue; //Field offset: 0x28
	[JsonProperty("nc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 NeededCount; //Field offset: 0x30
	[DefaultValue(CategoryNames::None (9990000))]
	[JsonProperty(PropertyName = "ic", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal CategoryNames ItemCategory; //Field offset: 0x38
	[JsonProperty(PropertyName = "ii", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 ItemIndex; //Field offset: 0x3C
	[JsonProperty(PropertyName = "it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal OfferItemType ItemType; //Field offset: 0x44

	public GameConditionSettings() { }

}
