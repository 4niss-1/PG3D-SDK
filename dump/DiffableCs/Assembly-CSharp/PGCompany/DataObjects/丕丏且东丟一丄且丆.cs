namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::AdsForB (155), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::Ads (1), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 丕丏且东丟一丄且丆
{
	internal class 丄丏专丟丅丌丟东丑
	{
		[JsonProperty("min", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> minDay; //Field offset: 0x10
		[JsonProperty("max", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> maxDay; //Field offset: 0x18
		[JsonProperty("minG", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> minInGameMinutes; //Field offset: 0x20
		[JsonProperty("maxG", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> maxInGameMinutes; //Field offset: 0x28
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> paying; //Field offset: 0x30
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> countries; //Field offset: 0x38

		public 丄丏专丟丅丌丟东丑() { }

	}

	internal class 丅丄丈丈丐丌丐一一
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> enabled; //Field offset: 0x10
		[JsonProperty("er", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> enabledInRotation; //Field offset: 0x12
		[JsonProperty("eb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> enabledBunner; //Field offset: 0x14
		[JsonProperty("ei", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> enabledIcon; //Field offset: 0x16
		[JsonProperty("ev", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> enabledInVideoInterface; //Field offset: 0x18
		[JsonProperty("u", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> unlockLevel; //Field offset: 0x1C
		[JsonProperty("np", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> nonPaidPeriod; //Field offset: 0x24
		[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> priorityInRotation; //Field offset: 0x2C
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<float> delayMinutes; //Field offset: 0x38
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 reward; //Field offset: 0x40
		[JsonProperty("mv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<int> multipliersValue; //Field offset: 0x80
		[JsonProperty("mss", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<double> multipliersStartTime; //Field offset: 0x88
		[JsonProperty("mse", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<double> multipliersEndTime; //Field offset: 0x90
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<string, 丅丄丈丈丐丌丐一一> overrides; //Field offset: 0x98

		public 丅丄丈丈丐丌丐一一() { }

		internal void 丐丌上丌丗一丁东东(丅丄丈丈丐丌丐一一 丙与丝丟且丞丈丈丁) { }

	}

	internal class 丅不丄上丏丞一丗丏
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> enabled; //Field offset: 0x10
		[JsonProperty("ev", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> enabledWithVip; //Field offset: 0x12
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> simplifiedInterface; //Field offset: 0x14
		[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<int> rewards; //Field offset: 0x18
		[JsonProperty("ri", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> rewardsInItemParams; //Field offset: 0x20
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<float> rewardedVideoDelayMinutes; //Field offset: 0x28
		[JsonProperty("ds", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<float> delayBetweenSeriesInHours; //Field offset: 0x30
		[JsonProperty("mc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> maxShowCount; //Field offset: 0x38
		[JsonProperty("ml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> minShowLevel; //Field offset: 0x40
		[JsonProperty("dm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<float> delayAfterMaxCountMinutes; //Field offset: 0x48
		[JsonProperty("bm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<double> boostDurationInMinutes; //Field offset: 0x50
		[JsonProperty("dbm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<double> delayBeforeBoostInMinutes; //Field offset: 0x58
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<string, 丅不丄上丏丞一丗丏> overrides; //Field offset: 0x60
		[JsonProperty("dvd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> disableRewardedVideoDelay; //Field offset: 0x68

		public 丅不丄上丏丞一丗丏() { }

	}

	internal class 上丂不世丈一丑万丙
	{
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂东丈丄与业丑丙七 Type; //Field offset: 0x10
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Enable; //Field offset: 0x14
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x18
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Style; //Field offset: 0x20
		[JsonProperty("tt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TextTitle; //Field offset: 0x28
		[JsonProperty("bc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BannerCooldown; //Field offset: 0x30

		public 上丂不世丈一丑万丙() { }

	}

	internal class 上世丅上七七丘丞一
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> enabled; //Field offset: 0x10
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<float> delaySeconds; //Field offset: 0x14
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<float> minInGameTimePerDayMinutes; //Field offset: 0x1C
		[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> impressionMaxCountPerDay; //Field offset: 0x24
		[JsonProperty("w", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> waveMinCount; //Field offset: 0x2C
		[JsonProperty("q", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> quit; //Field offset: 0x34
		[JsonProperty("k", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> death; //Field offset: 0x36
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<string, 上世丅上七七丘丞一> overrides; //Field offset: 0x38

		public 上世丅上七七丘丞一() { }

	}

	internal class 上业丆与不丞丏世丂
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> enabled; //Field offset: 0x10
		[DefaultValue(null)]
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> disableDevices; //Field offset: 0x18
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<float> timeoutBetweenShowInMinutes; //Field offset: 0x20
		[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> minLevel; //Field offset: 0x28
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<string, 上业丆与不丞丏世丂> overrides; //Field offset: 0x30
		[JsonProperty("x", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> excludeList; //Field offset: 0x38

		public 上业丆与不丞丏世丂() { }

	}

	internal class 与七万一丌丞丈丅专
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> enabled; //Field offset: 0x10
		[JsonProperty("minl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> minLevel; //Field offset: 0x14
		[JsonProperty("maxl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> maxLevel; //Field offset: 0x1C
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> imageUrls; //Field offset: 0x28
		[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> redirectUrls; //Field offset: 0x30
		[JsonProperty("f", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> showFrequency; //Field offset: 0x38
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> MaxShowCountDuringSessionKey; //Field offset: 0x40
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<string, 与七万一丌丞丈丅专> overrides; //Field offset: 0x48
		[JsonProperty("n", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> videoPaths; //Field offset: 0x50
		[JsonProperty("z", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> timerForSkip; //Field offset: 0x58

		public 与七万一丌丞丈丅专() { }

	}

	internal class 与上丁丕丗一丐丐业
	{
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> enabled; //Field offset: 0x10
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> disableDevices; //Field offset: 0x18
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<float> timeoutWaitSeconds; //Field offset: 0x20
		[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<float> delayBetweenSeriesInHours; //Field offset: 0x28
		[JsonProperty("nl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<int> maxLevelToStartNoviceSeries; //Field offset: 0x30
		[JsonProperty("tri", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<float> rewardedInterstitialtimeoutBetweenShowInMinutes; //Field offset: 0x38
		[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Dictionary<string, 与上丁丕丗一丐丐业> overrides; //Field offset: 0x40

		public 与上丁丕丗一丐丐业() { }

	}

	internal class 丙丛丂一丏与丟丛丟
	{
		[JsonProperty("st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime Start; //Field offset: 0x10
		[JsonProperty("ed", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime End; //Field offset: 0x18
		[JsonProperty("pni", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PlacementNameIos; //Field offset: 0x20
		[JsonProperty("pna", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PlacementNameAndroid; //Field offset: 0x28
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int ItemIndex; //Field offset: 0x30

		public 丙丛丂一丏与丟丛丟() { }

	}

	internal class 丝丒丂东世三世丝丙
	{
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int RewardId; //Field offset: 0x10
		[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Label; //Field offset: 0x18
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TriggerPoint; //Field offset: 0x20
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PrefabName; //Field offset: 0x28
		[JsonProperty("tt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TextTitle; //Field offset: 0x30
		[JsonProperty("ri", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string RewardImage; //Field offset: 0x38
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool enabled; //Field offset: 0x40
		[JsonProperty("ev", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool enabledWithVip; //Field offset: 0x41
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string CohortName; //Field offset: 0x48
		[JsonProperty("ml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int minShowLevel; //Field offset: 0x50
		[JsonProperty("w", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int RewardTimeoutWaitSeconds; //Field offset: 0x54
		[JsonProperty("ce", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ConditionExpression; //Field offset: 0x58
		[JsonProperty("r", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x60
		[JsonProperty("bs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal float TriggerPointimeoutBetweenShowInMinutes; //Field offset: 0x68

		public 丝丒丂东世三世丝丙() { }

	}

	[JsonProperty("s")]
	internal Dictionary<string, 丄丏专丟丅丌丟东丑> playerStates; //Field offset: 0x10
	[JsonProperty("i")]
	internal 上业丆与不丞丏世丂 interstitials; //Field offset: 0x18
	[JsonProperty("fi")]
	internal 与七万一丌丞丈丅专 FakeInterstitialses; //Field offset: 0x20
	[JsonProperty("ip")]
	internal Dictionary<string, 上世丅上七七丘丞一> interstitialPoints; //Field offset: 0x28
	[JsonProperty("v")]
	internal 与上丁丕丗一丐丐业 rewardedVideoSettings; //Field offset: 0x30
	[JsonProperty("vp")]
	internal Dictionary<string, 丅不丄上丏丞一丗丏> rewardedVideoPoints; //Field offset: 0x38
	[JsonProperty("ow")]
	internal 丅丄丈丈丐丌丐一一 offerWallSettings; //Field offset: 0x40
	[JsonProperty("tpd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal float TriggerPointDelay; //Field offset: 0x48
	[JsonProperty("ri")]
	internal List<丝丒丂东世三世丝丙> rewardedInterstitialPoints; //Field offset: 0x50
	[JsonProperty("ows")]
	internal List<上丂不世丈一丑万丙> offerWallViewSettings; //Field offset: 0x58
	[JsonProperty("owps")]
	internal List<丙丛丂一丏与丟丛丟> offerWallPlacementSchedule; //Field offset: 0x60

	public 丕丏且东丟一丄且丆() { }

}
