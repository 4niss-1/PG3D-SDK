namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::Campaign (172), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丐丞丘丈丙丁丄丞下
{
	internal class 丂且丕且丕丆丄丞七
	{
		[JsonProperty("d")]
		internal 丅丈丐丝丛且七丄丘 Difficulty; //Field offset: 0x10
		[JsonProperty("dmg")]
		internal float MobDMGCoeff; //Field offset: 0x14
		[JsonProperty("hp")]
		internal float MobHPCoeff; //Field offset: 0x18
		[JsonProperty("sp")]
		internal float MobSpeedCoeff; //Field offset: 0x1C

		public 丂且丕且丕丆丄丞七() { }

	}

	internal class 丅业且丞丏丛丑丄丁
	{
		[JsonProperty("l")]
		internal 丝且世丝丐业丏丂丟 Level; //Field offset: 0x10
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("r1")]
		internal 丅万丟丂丆丙且一丂 Reward1; //Field offset: 0x18
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("r2")]
		internal 丅万丟丂丆丙且一丂 Reward2; //Field offset: 0x58
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("r3")]
		internal 丅万丟丂丆丙且一丂 Reward3; //Field offset: 0x98
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("a1")]
		internal 丅万丟丂丆丙且一丂 AlternativeReward1; //Field offset: 0xD8
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("a2")]
		internal 丅万丟丂丆丙且一丂 AlternativeReward2; //Field offset: 0x118
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("a3")]
		internal 丅万丟丂丆丙且一丂 AlternativeReward3; //Field offset: 0x158

		public 丅业且丞丏丛丑丄丁() { }

		internal 丅万丟丂丆丙且一丂 丝丘丞丌丈丁丈专丘(int 专东丘丙丂东一丄丘) { }

		internal 丅万丟丂丆丙且一丂 丞丗东丄丂丝三且东(int 专东丘丙丂东一丄丘) { }

	}

	internal class 丙丄与一丟丟丑丁丌
	{
		[JsonProperty("l")]
		internal 丝且世丝丐业丏丂丟 LevelIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal string Title; //Field offset: 0x18
		[JsonProperty("d")]
		internal string Description; //Field offset: 0x20
		[JsonProperty("me")]
		internal 丝且世丝丐业丏丂丟 MaxEfficiency; //Field offset: 0x28
		[JsonProperty(PropertyName = "re", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
		internal List<丅万丟丂丆丙且一丂> RecommendedEquipment; //Field offset: 0x30

		public 丙丄与一丟丟丑丁丌() { }

	}

	internal class 丙与丐世三丕一丛万
	{
		[JsonProperty("d")]
		internal 丅丈丐丝丛且七丄丘 Difficulty; //Field offset: 0x10
		[JsonProperty("mn")]
		internal 丝且世丝丐业丏丂丟 Min; //Field offset: 0x14
		[JsonProperty("mx")]
		internal 丝且世丝丐业丏丂丟 Max; //Field offset: 0x1C
		[JsonProperty("c")]
		internal string Color; //Field offset: 0x28

		public 丙与丐世三丕一丛万() { }

		public override string ToString() { }

	}

	[JsonProperty("sws")]
	internal List<丙丄与一丟丟丑丁丌> StartWindowSettings; //Field offset: 0x10
	[JsonProperty("lds")]
	internal List<丙与丐世三丕一丛万> LevelDiffSettings; //Field offset: 0x18
	[JsonProperty("ds")]
	internal List<丂且丕且丕丆丄丞七> DifficultSettings; //Field offset: 0x20
	[JsonProperty("srs")]
	internal List<丅业且丞丏丛丑丄丁> StarsRewardsSettings; //Field offset: 0x28

	public 丐丞丘丈丙丁丄丞下() { }

}
