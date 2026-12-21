namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::MatchmakingV3 (248), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 不业下丛丆丄丑丄丈
{
	public sealed class 丁七丐与丆丌丈丐专
	{
		[JsonProperty("matchesFrom")]
		internal int MatchesFrom; //Field offset: 0x10
		[JsonProperty("matchesTo")]
		internal int MatchesTo; //Field offset: 0x14
		[JsonProperty("correctionRate")]
		internal float CorrectionRate; //Field offset: 0x18

		public 丁七丐与丆丌丈丐专() { }

	}

	public sealed class 丂上丆丕上上丄丅世
	{
		[JsonProperty("weight")]
		internal float Weight; //Field offset: 0x10
		[JsonProperty("norm")]
		internal float Norm; //Field offset: 0x14

		public 丂上丆丕上上丄丅世() { }

	}

	public sealed class 上丟三丄业丁丛丑丟
	{
		[JsonProperty("backfillMinTimeRemainingSec")]
		internal int BackfillMinTimeRemainingSec; //Field offset: 0x10

		public 上丟三丄业丁丛丑丟() { }

	}

	public sealed class 不世丂丂丝丄三七三
	{
		[JsonProperty("pcPlatformCorrection")]
		internal float PcPlatformCorrection; //Field offset: 0x10
		[JsonProperty("searchStages")]
		internal List<世丄丏丐与丆丗丕丌> SearchStages; //Field offset: 0x18

		public 不世丂丂丝丄三七三() { }

	}

	public sealed class 专丝丈丙丏世与东丈
	{
		[JsonProperty("baseMMR")]
		internal int BaseMMR; //Field offset: 0x10
		[JsonProperty("winRate")]
		internal 丂上丆丕上上丄丅世 WinRate; //Field offset: 0x18
		[JsonProperty("kd")]
		internal 丂上丆丕上上丄丅世 Kd; //Field offset: 0x20
		[JsonProperty("startMMR")]
		internal int StartMMR; //Field offset: 0x28
		[JsonProperty("minMMR")]
		internal int MinMMR; //Field offset: 0x2C
		[JsonProperty("maxRoomMMRSpread")]
		internal float MaxRoomMMRSpread; //Field offset: 0x30
		[JsonProperty("experienceProtectionMatches")]
		internal int ExperienceProtectionMatches; //Field offset: 0x34
		[JsonProperty("experienceProtectionRange")]
		internal int ExperienceProtectionRange; //Field offset: 0x38
		[JsonProperty("matchmakingLaunchLevel")]
		internal int MatchmakingLaunchLevel; //Field offset: 0x3C

		public 专丝丈丙丏世与东丈() { }

	}

	public sealed class 世丄丏丐与丆丗丕丌
	{
		[JsonProperty("searchType")]
		internal string SearchType; //Field offset: 0x10
		[JsonProperty("stage")]
		internal int Stage; //Field offset: 0x18
		[JsonProperty("levelDeviation")]
		internal int LevelDeviation; //Field offset: 0x1C
		[JsonProperty("mmrDeviation")]
		internal float MmrDeviation; //Field offset: 0x20
		[JsonProperty("searchTimeSec")]
		internal int SearchTimeSec; //Field offset: 0x24

		public 世丄丏丐与丆丗丕丌() { }

	}

	internal const string 丆且东丆丞丄专丕丟; //Field offset: 0x0
	internal const string 丗丑丟丐专世丐万且; //Field offset: 0x0
	internal const string 丙东丆专与丗丂丘与; //Field offset: 0x0
	internal const int 东丞丗丒丙丐下丁丐; //Field offset: 0x0
	[JsonProperty("configId")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("mmrCalculation")]
	internal 专丝丈丙丏世与东丈 MmrCalculation; //Field offset: 0x18
	[JsonProperty("mmrCorrection")]
	internal List<丁七丐与丆丌丈丐专> MmrCorrection; //Field offset: 0x20
	[JsonProperty("matchmaking")]
	internal 不世丂丂丝丄三七三 Matchmaking; //Field offset: 0x28
	[JsonProperty("matchSettings")]
	internal 上丟三丄业丁丛丑丟 MatchSettings; //Field offset: 0x30

	public 不业下丛丆丄丑丄丈() { }

}
