namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[世丞下丛不且专三丕(ConfigId::Tournament_1 (37), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::Tournament_0 (36), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丝丞下丁丂不丗一丞
{
	[JsonObject(MemberSerialization::OptIn (1))]
	internal sealed class 丈一丕丂丈丙万专丌
	{
		[JsonProperty("a")]
		internal 丝且世丝丐业丏丂丟 AttributeIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal 丛丞丏专世丏下不丛 Type; //Field offset: 0x18
		[JsonProperty("v")]
		internal 丝且世丝丐业丏丂丟 Value; //Field offset: 0x1C

		[JsonIgnore]
		internal 丑丘丅丐丈三丅且丒 丑丘丅丐丈三丅且丒
		{
			 get { } //Length: 11
		}

		public 丈一丕丂丈丙万专丌() { }

		internal 丑丘丅丐丈三丅且丒 三丙不丒万丈丆上业() { }

	}

	[JsonObject(MemberSerialization::OptIn (1))]
	internal sealed class 丌世丙丘丘丙不丕丝
	{
		[JsonProperty("id")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
		[JsonProperty("r")]
		internal RatingLeague Rating; //Field offset: 0x18
		[JsonProperty("i")]
		internal string Info; //Field offset: 0x20
		[JsonProperty("t")]
		internal 丝且世丝丐业丏丂丟 TotalPlayer; //Field offset: 0x28
		[JsonProperty("ds")]
		internal 丝且世丝丐业丏丂丟 DropScore; //Field offset: 0x30
		[JsonProperty("dt")]
		internal 丝且世丝丐业丏丂丟 DropThreshold; //Field offset: 0x38
		[JsonProperty("lt")]
		internal 丝且世丝丐业丏丂丟 LiftThreshold; //Field offset: 0x40

		public 丌世丙丘丘丙不丕丝() { }

	}

	[JsonObject(MemberSerialization::OptIn (1))]
	internal sealed class 业丕丑丟与丏丑丈七
	{
		[JsonProperty("l")]
		internal 丝且世丝丐业丏丂丟 LeagueId; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丝且世丝丐业丏丂丟 Place; //Field offset: 0x18
		[JsonProperty("r")]
		internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x20
		[JsonProperty("a")]
		internal List<丈一丕丂丈丙万专丌> AttributeDatas; //Field offset: 0x28

		public 业丕丑丟与丏丑丈七() { }

	}

	[JsonProperty("l")]
	internal List<丌世丙丘丘丙不丕丝> LeaguesSettings; //Field offset: 0x10
	[JsonProperty("r")]
	internal List<业丕丑丟与丏丑丈七> RewardsSettings; //Field offset: 0x18

	public 丝丞下丁丂不丗一丞() { }

}
