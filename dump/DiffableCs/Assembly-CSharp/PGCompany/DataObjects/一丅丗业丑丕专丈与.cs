namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::GMHTournament (201), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 一丅丗业丑丕专丈与
{
	internal sealed class 丄万七丄丙丟丂丘丗
	{
		[JsonProperty("l")]
		internal 丝且世丝丐业丏丂丟 League; //Field offset: 0x10
		[JsonProperty("g")]
		internal List<丄业丙万丁与丑丑丏> GameModeSettings; //Field offset: 0x18

		public 丄万七丄丙丟丂丘丗() { }

	}

	internal sealed class 丄业丙万丁与丑丑丏
	{
		[JsonProperty("g")]
		internal 三丌业丏专七丘三丕 GameMode; //Field offset: 0x10
		[JsonProperty("p")]
		internal List<丙丅丌与万与丌丛丆> PlaceSettings; //Field offset: 0x18

		public 丄业丙万丁与丑丑丏() { }

	}

	internal sealed class 丅丄丒万丂丂不丛不
	{
		[JsonProperty("g")]
		internal 三丌业丏专七丘三丕 GameMode; //Field offset: 0x10
		[JsonProperty("sc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 ScoreChoice; //Field offset: 0x14
		[JsonProperty("sr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 ScoreRandom; //Field offset: 0x1C
		[JsonProperty("sl")]
		internal 丝且世丝丐业丏丂丟 ScoreLocation; //Field offset: 0x24

		public 丅丄丒万丂丂不丛不() { }

	}

	internal sealed class 丅三丏业丝不丕丕专
	{
		[JsonProperty("n")]
		internal string SeasonName; //Field offset: 0x10
		[JsonProperty("o")]
		internal 丝且世丝丐业丏丂丟 Order; //Field offset: 0x18
		[JsonProperty("s")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("e")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("gm")]
		internal Dictionary<int, List<string>> GameModeSettings; //Field offset: 0x30
		[JsonProperty("gml", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Dictionary<int, IntInterval> GameModeLevelSettings; //Field offset: 0x38
		[JsonProperty("t")]
		internal List<丏业万世丛丅与上丐> TrophyRoad; //Field offset: 0x40
		[JsonProperty("sc")]
		internal List<丄万七丄丙丟丂丘丗> Scores; //Field offset: 0x48
		[JsonProperty("ps")]
		internal List<专丏丕丘世丒上丙丁> Penalties; //Field offset: 0x50
		[JsonProperty("bre")]
		internal int BonusRewardExp; //Field offset: 0x58
		[JsonProperty("br")]
		internal List<丅万丟丂丆丙且一丂> BonusReward; //Field offset: 0x60

		public 丅三丏业丝不丕丕专() { }

	}

	internal sealed class 不丛丟下专不丏业丘
	{
		[JsonProperty("mf", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> MigrationFrom; //Field offset: 0x10
		[JsonProperty("mt", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> MigrationTo; //Field offset: 0x18
		[JsonProperty("ffr", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> FirstFightReward; //Field offset: 0x20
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
		internal List<丈万丂一丞世丈丅丒> NotificationBannerEnabled; //Field offset: 0x40
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("te", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 TimeBeforeEndBanner; //Field offset: 0x48
		[JsonProperty("ms")]
		internal int MinScore; //Field offset: 0x50

		public 不丛丟下专不丏业丘() { }

	}

	internal sealed class 丏业万世丛丅与上丐
	{
		[JsonProperty("l")]
		internal 丝且世丝丐业丏丂丟 League; //Field offset: 0x10
		[JsonProperty("lv")]
		internal 丝且世丝丐业丏丂丟 Level; //Field offset: 0x18
		[JsonProperty("p")]
		internal 丝且世丝丐业丏丂丟 Progress; //Field offset: 0x20
		[DefaultValue(null)]
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string CellSize; //Field offset: 0x28
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Title; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Image; //Field offset: 0x38
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("r")]
		internal 丅万丟丂丆丙且一丂 Reward; //Field offset: 0x40
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("ar")]
		internal 丅万丟丂丆丙且一丂 AlternateReward; //Field offset: 0x80

		public 丏业万世丛丅与上丐() { }

	}

	internal sealed class 专丏丕丘世丒上丙丁
	{
		[JsonProperty("l")]
		internal 丝且世丝丐业丏丂丟 League; //Field offset: 0x10
		[JsonProperty("p")]
		internal List<丅丄丒万丂丂不丛不> PenaltySettingsList; //Field offset: 0x18

		public 专丏丕丘世丒上丙丁() { }

	}

	internal sealed class 丙丅丌与万与丌丛丆
	{
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Place; //Field offset: 0x10
		[JsonProperty("sc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 ScoreChoice; //Field offset: 0x18
		[JsonProperty("sr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 ScoreRandom; //Field offset: 0x20
		[JsonProperty("sl")]
		internal 丝且世丝丐业丏丂丟 ScoreLocation; //Field offset: 0x28

		public 丙丅丌与万与丌丛丆() { }

	}

	[JsonProperty("c")]
	internal 不丛丟下专不丏业丘 Common; //Field offset: 0x10
	[JsonProperty("s")]
	internal List<丅三丏业丝不丕丕专> Seasons; //Field offset: 0x18

	public 一丅丗业丑丕专丈与() { }

}
