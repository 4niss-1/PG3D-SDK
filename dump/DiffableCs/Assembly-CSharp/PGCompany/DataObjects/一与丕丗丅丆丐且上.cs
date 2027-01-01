namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::MatchmakingV3 (248), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 一与丕丗丅丆丐且上
{
	internal sealed class 丂丏且丏世丏丑丄丐
	{
		[JsonProperty("backfillMinTimeRemainingSec")]
		internal int BackfillMinTimeRemainingSec; //Field offset: 0x10

		public 丂丏且丏世丏丑丄丐() { }

	}

	internal sealed class 七丐丗下世七不丑丗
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

		public 七丐丗下世七不丑丗() { }

	}

	internal sealed class 丒丗丈与丒丝世丏一
	{
		[JsonProperty("baseMMR")]
		internal int BaseMMR; //Field offset: 0x10
		[JsonProperty("winRate")]
		internal 专丗上下不丘丆丌与 WinRate; //Field offset: 0x18
		[JsonProperty("kd")]
		internal 专丗上下不丘丆丌与 Kd; //Field offset: 0x20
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

		public 丒丗丈与丒丝世丏一() { }

	}

	internal sealed class 专丗上下不丘丆丌与
	{
		[JsonProperty("weight")]
		internal float Weight; //Field offset: 0x10
		[JsonProperty("norm")]
		internal float Norm; //Field offset: 0x14

		public 专丗上下不丘丆丌与() { }

	}

	internal sealed class 丙丗丟丈丐与一且与
	{
		[JsonProperty("pcPlatformCorrection")]
		internal float PcPlatformCorrection; //Field offset: 0x10
		[JsonProperty("searchStages")]
		internal List<七丐丗下世七不丑丗> SearchStages; //Field offset: 0x18

		public 丙丗丟丈丐与一且与() { }

	}

	internal sealed class 丝丏丙东丒东丂丁七
	{
		[JsonProperty("matchesFrom")]
		internal int MatchesFrom; //Field offset: 0x10
		[JsonProperty("matchesTo")]
		internal int MatchesTo; //Field offset: 0x14
		[JsonProperty("correctionRate")]
		internal float CorrectionRate; //Field offset: 0x18

		public 丝丏丙东丒东丂丁七() { }

	}

	internal const string 且丄七丏丕丛万丟丘; //Field offset: 0x0
	internal const string 一丘丞世七丝丑万丝; //Field offset: 0x0
	internal const string 东丂丘丕业丆世专丅; //Field offset: 0x0
	internal const int 不上上丛下丑丙业七; //Field offset: 0x0
	[JsonProperty("configId")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("mmrCalculation")]
	internal 丒丗丈与丒丝世丏一 MmrCalculation; //Field offset: 0x18
	[JsonProperty("mmrCorrection")]
	internal List<丝丏丙东丒东丂丁七> MmrCorrection; //Field offset: 0x20
	[JsonProperty("matchmaking")]
	internal 丙丗丟丈丐与一且与 Matchmaking; //Field offset: 0x28
	[JsonProperty("matchSettings")]
	internal 丂丏且丏世丏丑丄丐 MatchSettings; //Field offset: 0x30

	public 一与丕丗丅丆丐且上() { }

}
