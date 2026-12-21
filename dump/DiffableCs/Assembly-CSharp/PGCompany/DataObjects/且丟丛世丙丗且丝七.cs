namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::Campaign (172), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 且丟丛世丙丗且丝七
{
	public class 下丒上丘丛丝丞丗丕
	{
		[JsonProperty("l")]
		internal 丅丂丈丄丆丟专丟万 Level; //Field offset: 0x10
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("r1")]
		internal 七丗丛丁丗与三不万 Reward1; //Field offset: 0x18
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("r2")]
		internal 七丗丛丁丗与三不万 Reward2; //Field offset: 0x58
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("r3")]
		internal 七丗丛丁丗与三不万 Reward3; //Field offset: 0x98
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("a1")]
		internal 七丗丛丁丗与三不万 AlternativeReward1; //Field offset: 0xD8
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("a2")]
		internal 七丗丛丁丗与三不万 AlternativeReward2; //Field offset: 0x118
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("a3")]
		internal 七丗丛丁丗与三不万 AlternativeReward3; //Field offset: 0x158

		public 下丒上丘丛丝丞丗丕() { }

		internal 七丗丛丁丗与三不万 专丕东丗丅丕一七万(int 丑且丑丛丗丐丛丘丂) { }

		internal 七丗丛丁丗与三不万 且一丆东丒且世一与(int 丑且丑丛丗丐丛丘丂) { }

	}

	public class 专丆丒丒丑丒丁且丐
	{
		[JsonProperty("d")]
		internal 业不丌业丟丒丅丏下 Difficulty; //Field offset: 0x10
		[JsonProperty("dmg")]
		internal float MobDMGCoeff; //Field offset: 0x14
		[JsonProperty("hp")]
		internal float MobHPCoeff; //Field offset: 0x18
		[JsonProperty("sp")]
		internal float MobSpeedCoeff; //Field offset: 0x1C

		public 专丆丒丒丑丒丁且丐() { }

	}

	public class 丕丗丌丞万丞丗下丅
	{
		[JsonProperty("d")]
		internal 业不丌业丟丒丅丏下 Difficulty; //Field offset: 0x10
		[JsonProperty("mn")]
		internal 丅丂丈丄丆丟专丟万 Min; //Field offset: 0x14
		[JsonProperty("mx")]
		internal 丅丂丈丄丆丟专丟万 Max; //Field offset: 0x1C
		[JsonProperty("c")]
		internal string Color; //Field offset: 0x28

		public 丕丗丌丞万丞丗下丅() { }

		public virtual string ToString() { }

	}

	public class 业且丂丙丟丐丕丁丒
	{
		[JsonProperty("l")]
		internal 丅丂丈丄丆丟专丟万 LevelIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal string Title; //Field offset: 0x18
		[JsonProperty("d")]
		internal string Description; //Field offset: 0x20
		[JsonProperty("me")]
		internal 丅丂丈丄丆丟专丟万 MaxEfficiency; //Field offset: 0x28
		[JsonProperty(PropertyName = "re", ItemConverterType = typeof(七丐丞丒业一一三世))]
		internal List<七丗丛丁丗与三不万> RecommendedEquipment; //Field offset: 0x30

		public 业且丂丙丟丐丕丁丒() { }

	}

	[JsonProperty("sws")]
	internal List<业且丂丙丟丐丕丁丒> StartWindowSettings; //Field offset: 0x10
	[JsonProperty("lds")]
	internal List<丕丗丌丞万丞丗下丅> LevelDiffSettings; //Field offset: 0x18
	[JsonProperty("ds")]
	internal List<专丆丒丒丑丒丁且丐> DifficultSettings; //Field offset: 0x20
	[JsonProperty("srs")]
	internal List<下丒上丘丛丝丞丗丕> StarsRewardsSettings; //Field offset: 0x28

	public 且丟丛世丙丗且丝七() { }

}
