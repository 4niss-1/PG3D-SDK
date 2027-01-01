namespace PGCompany;

internal sealed class 丒丅三丈丒丕丈三丑
{
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
	[JsonProperty(PropertyName = "sl", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丝且世丝丐业丏丂丟 StartLimit; //Field offset: 0x18
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty(PropertyName = "cd", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丝且世丝丐业丏丂丟 Cooldown; //Field offset: 0x20
	[JsonProperty(PropertyName = "ca", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal List<丅丑丌丄万丌丅丁丈> ConditionAttributeDatas; //Field offset: 0x28
	[JsonProperty(PropertyName = "ci", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal List<丙专上东与业丏丆世> ConditionItemDatas; //Field offset: 0x30
	[JsonProperty(PropertyName = "sc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool SkipCooldownOnBuy; //Field offset: 0x38
	[JsonProperty(PropertyName = "pa", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丝且世丝丐业丏丂丟 PopupAmount; //Field offset: 0x3C
	[JsonConverter(typeof(丝不上上丌七下七世))]
	[JsonProperty(PropertyName = "pc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丝且世丝丐业丏丂丟 PopupCooldown; //Field offset: 0x44
	[JsonProperty(PropertyName = "al", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丝且世丝丐业丏丂丟 ActiveLimit; //Field offset: 0x4C

	public 丒丅三丈丒丕丈三丑() { }

}
