namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::GMHTournament (201), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丛与与丞丝丑与丅丙
{
	public sealed class 一七丈万丁丛丂丛丘
	{
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Place; //Field offset: 0x10
		[JsonProperty("sc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 ScoreChoice; //Field offset: 0x18
		[JsonProperty("sr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 ScoreRandom; //Field offset: 0x20
		[JsonProperty("sl")]
		internal 丅丂丈丄丆丟专丟万 ScoreLocation; //Field offset: 0x28

		public 一七丈万丁丛丂丛丘() { }

	}

	public sealed class 下丈丂丙丂三丕丂丟
	{
		[JsonProperty("g")]
		internal 丅丐不丈丐下丒丝丈 GameMode; //Field offset: 0x10
		[JsonProperty("sc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 ScoreChoice; //Field offset: 0x14
		[JsonProperty("sr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 ScoreRandom; //Field offset: 0x1C
		[JsonProperty("sl")]
		internal 丅丂丈丄丆丟专丟万 ScoreLocation; //Field offset: 0x24

		public 下丈丂丙丂三丕丂丟() { }

	}

	public sealed class 下丈丆丂东丈丅丆丄
	{
		[JsonProperty("l")]
		internal 丅丂丈丄丆丟专丟万 League; //Field offset: 0x10
		[JsonProperty("g")]
		internal List<丘丘丞丁丗丛丂丆下> GameModeSettings; //Field offset: 0x18

		public 下丈丆丂东丈丅丆丄() { }

	}

	public sealed class 丑万丝丞丆世丗丆丐
	{
		[JsonProperty("mf", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> MigrationFrom; //Field offset: 0x10
		[JsonProperty("mt", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> MigrationTo; //Field offset: 0x18
		[JsonProperty("ffr", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> FirstFightReward; //Field offset: 0x20
		[JsonProperty("ss")]
		internal int StartScores; //Field offset: 0x28
		[JsonProperty("ps")]
		internal int PercentOfScores; //Field offset: 0x2C
		[JsonProperty("v")]
		internal string Version; //Field offset: 0x30
		[JsonProperty("mp")]
		internal int MinShowPercent; //Field offset: 0x38
		[JsonProperty("lp")]
		internal int LeaderboardPlaceForTop; //Field offset: 0x3C
		[JsonProperty("be", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丛丄不万丌丏专东丆> NotificationBannerEnabled; //Field offset: 0x40
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("te", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 TimeBeforeEndBanner; //Field offset: 0x48
		[JsonProperty("ms")]
		internal int MinScore; //Field offset: 0x50

		public 丑万丝丞丆世丗丆丐() { }

	}

	public sealed class 丑三丝下丌丌上七专
	{
		[JsonProperty("n")]
		internal string SeasonName; //Field offset: 0x10
		[JsonProperty("o")]
		internal 丅丂丈丄丆丟专丟万 Order; //Field offset: 0x18
		[JsonProperty("s")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("e")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("gm")]
		internal Dictionary<Int32, List`1<String>> GameModeSettings; //Field offset: 0x30
		[JsonProperty("gml", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Dictionary<Int32, IntInterval> GameModeLevelSettings; //Field offset: 0x38
		[JsonProperty("t")]
		internal List<东丞丕丒专丌不丗丄> TrophyRoad; //Field offset: 0x40
		[JsonProperty("sc")]
		internal List<下丈丆丂东丈丅丆丄> Scores; //Field offset: 0x48
		[JsonProperty("ps")]
		internal List<丗丂万三丛业丌丛丛> Penalties; //Field offset: 0x50
		[JsonProperty("bre")]
		internal int BonusRewardExp; //Field offset: 0x58
		[JsonProperty("br")]
		internal List<七丗丛丁丗与三不万> BonusReward; //Field offset: 0x60

		public 丑三丝下丌丌上七专() { }

	}

	public sealed class 丗丂万三丛业丌丛丛
	{
		[JsonProperty("l")]
		internal 丅丂丈丄丆丟专丟万 League; //Field offset: 0x10
		[JsonProperty("p")]
		internal List<下丈丂丙丂三丕丂丟> PenaltySettingsList; //Field offset: 0x18

		public 丗丂万三丛业丌丛丛() { }

	}

	public sealed class 丘丘丞丁丗丛丂丆下
	{
		[JsonProperty("g")]
		internal 丅丐不丈丐下丒丝丈 GameMode; //Field offset: 0x10
		[JsonProperty("p")]
		internal List<一七丈万丁丛丂丛丘> PlaceSettings; //Field offset: 0x18

		public 丘丘丞丁丗丛丂丆下() { }

	}

	public sealed class 东丞丕丒专丌不丗丄
	{
		[JsonProperty("l")]
		internal 丅丂丈丄丆丟专丟万 League; //Field offset: 0x10
		[JsonProperty("lv")]
		internal 丅丂丈丄丆丟专丟万 Level; //Field offset: 0x18
		[JsonProperty("p")]
		internal 丅丂丈丄丆丟专丟万 Progress; //Field offset: 0x20
		[DefaultValue(null)]
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string CellSize; //Field offset: 0x28
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Title; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Image; //Field offset: 0x38
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("r")]
		internal 七丗丛丁丗与三不万 Reward; //Field offset: 0x40
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("ar")]
		internal 七丗丛丁丗与三不万 AlternateReward; //Field offset: 0x80

		public 东丞丕丒专丌不丗丄() { }

	}

	[JsonProperty("c")]
	internal 丑万丝丞丆世丗丆丐 Common; //Field offset: 0x10
	[JsonProperty("s")]
	internal List<丑三丝下丌丌上七专> Seasons; //Field offset: 0x18

	public 丛与与丞丝丑与丅丙() { }

}
