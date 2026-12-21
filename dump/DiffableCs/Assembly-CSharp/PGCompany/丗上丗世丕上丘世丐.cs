namespace PGCompany;

internal sealed class 丗上丗世丕上丘世丐
{
	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
	[JsonProperty(PropertyName = "sl", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丅丂丈丄丆丟专丟万 StartLimit; //Field offset: 0x18
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty(PropertyName = "cd", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丅丂丈丄丆丟专丟万 Cooldown; //Field offset: 0x20
	[JsonProperty(PropertyName = "ca", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal List<丞世世丑七丗专丙下> ConditionAttributeDatas; //Field offset: 0x28
	[JsonProperty(PropertyName = "ci", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal List<东万专丄丈丄东上丏> ConditionItemDatas; //Field offset: 0x30
	[JsonProperty(PropertyName = "sc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool SkipCooldownOnBuy; //Field offset: 0x38
	[JsonProperty(PropertyName = "pa", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丅丂丈丄丆丟专丟万 PopupAmount; //Field offset: 0x3C
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty(PropertyName = "pc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丅丂丈丄丆丟专丟万 PopupCooldown; //Field offset: 0x44
	[JsonProperty(PropertyName = "al", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丅丂丈丄丆丟专丟万 ActiveLimit; //Field offset: 0x4C

	public 丗上丗世丕上丘世丐() { }

}
