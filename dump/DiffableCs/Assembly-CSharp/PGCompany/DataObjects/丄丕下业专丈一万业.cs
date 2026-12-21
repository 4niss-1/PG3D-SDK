namespace PGCompany.DataObjects;

internal sealed class 丄丕下业专丈一万业
{
	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
	[JsonProperty("tag")]
	internal string TagDisplay; //Field offset: 0x18
	[JsonProperty(PropertyName = "m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Map; //Field offset: 0x20
	[JsonProperty(PropertyName = "gm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丐不丈丐下丒丝丈 GameMode; //Field offset: 0x28
	[JsonProperty(PropertyName = "l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string LocKey; //Field offset: 0x30
	[JsonConverter(typeof(七丐丞丒业一一三世))]
	[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 七丗丛丁丗与三不万 RewardFromMap; //Field offset: 0x38

	public 丄丕下业专丈一万业() { }

}
