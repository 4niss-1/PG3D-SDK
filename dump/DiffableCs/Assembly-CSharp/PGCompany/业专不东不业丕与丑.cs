namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[世丞下丛不且专三丕(ConfigId::ChangeLog (117), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 业专不东不业丕与丑
{
	[JsonObject(MemberSerialization::OptIn (1))]
	internal class 七丈丂且丛专丂丕三
	{
		[JsonProperty("vb")]
		internal string VersionForBanner; //Field offset: 0x10
		[JsonConverter(typeof(IsoDateTimeConverter))]
		[JsonProperty("ds")]
		internal DateTime DateStart; //Field offset: 0x18
		[JsonConverter(typeof(IsoDateTimeConverter))]
		[JsonProperty("de")]
		internal DateTime DateEnd; //Field offset: 0x20
		[JsonProperty("vr")]
		internal string VersionForReward; //Field offset: 0x28
		[JsonProperty("r")]
		internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x30
		[JsonProperty("mt")]
		internal string MainTexture; //Field offset: 0x38
		[JsonProperty("kt")]
		internal string KeyTitle; //Field offset: 0x40
		[JsonProperty("kb")]
		internal string KeyBody; //Field offset: 0x48
		[JsonProperty("kr")]
		internal string KeyTextReward; //Field offset: 0x50

		public 七丈丂且丛专丂丕三() { }

	}

	[JsonProperty("as")]
	internal List<七丈丂且丛专丂丕三> AllSettings; //Field offset: 0x10
	[JsonProperty("ol")]
	internal 丝且世丝丐业丏丂丟 OpenLevel; //Field offset: 0x18
	[JsonProperty("tl")]
	internal 丝且世丝丐业丏丂丟 TimeLife; //Field offset: 0x20

	public 业专不东不业丕与丑() { }

}
