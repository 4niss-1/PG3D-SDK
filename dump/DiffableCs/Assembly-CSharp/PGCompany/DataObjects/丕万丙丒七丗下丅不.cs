namespace PGCompany.DataObjects;

internal sealed class 丕万丙丒七丗下丅不
{
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
	[JsonProperty("tag")]
	internal string TagDisplay; //Field offset: 0x18
	[JsonProperty(PropertyName = "m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Map; //Field offset: 0x20
	[JsonProperty(PropertyName = "gm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 三丌业丏专七丘三丕 GameMode; //Field offset: 0x28
	[JsonProperty(PropertyName = "l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string LocKey; //Field offset: 0x30
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅万丟丂丆丙且一丂 RewardFromMap; //Field offset: 0x38

	public 丕万丙丒七丗下丅不() { }

}
