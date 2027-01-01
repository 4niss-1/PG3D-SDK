namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::RegularTasks (196), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::RegularTasksB (212), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丙丏丁丄丆东且一世
{
	internal sealed class 丅世业丙丞不丂一丆
	{
		[JsonProperty("sd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime StartDate; //Field offset: 0x10
		[JsonProperty("rdc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 RefreshDayCount; //Field offset: 0x18

		public 丅世业丙丞不丂一丆() { }

	}

	internal sealed class 专三且世丙且丐与丘
	{
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Complexity; //Field offset: 0x10
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x18
		[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 TaskId; //Field offset: 0x20
		[JsonProperty("rc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval RangeCount; //Field offset: 0x28
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x30
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Group; //Field offset: 0x38
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 ExpressionGroup; //Field offset: 0x40

		public 专三且世丙且丐与丘() { }

	}

	internal sealed class 且丂丒丝东业丆下丘
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Title; //Field offset: 0x18
		[DefaultValue(null)]
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Description; //Field offset: 0x20
		[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x28
		[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万七万与不丟上与丟 TransitionSettings; //Field offset: 0x38

		public 且丂丒丝东业丆下丘() { }

	}

	internal sealed class 丛丌丁七丅丙世丄丌
	{
		[JsonProperty("t")]
		internal 不业丝丄一丒下丄丄 Type; //Field offset: 0x10
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x18
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x20

		public 丛丌丁七丅丙世丄丌() { }

	}

	internal sealed class 丝丘三与丗丞丗丗且
	{
		[JsonProperty("atc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 AdsTaskNeededCount; //Field offset: 0x10
		[JsonProperty("rt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string RefreshTime; //Field offset: 0x18

		public 丝丘三与丗丞丗丗且() { }

	}

	internal sealed class 丟丒丐东业丌丘与丟
	{
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 ExpressionGroup; //Field offset: 0x10
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x18

		public 丟丒丐东业丌丘与丟() { }

	}

	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<且丂丒丝东业丆下丘> BaseTaskSettings; //Field offset: 0x10
	[JsonProperty("rts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丝丘三与丗丞丗丗且 DailyTasksCommonSetting; //Field offset: 0x18
	[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丝且世丝丐业丏丂丟> DailyTasksDaysCount; //Field offset: 0x20
	[JsonProperty("dsr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丛丌丁七丅丙世丄丌> DailyTaskStaticRewardSettings; //Field offset: 0x28
	[JsonProperty("dt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<专三且世丙且丐与丘> DailyTaskSettings; //Field offset: 0x30
	[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丟丒丐东业丌丘与丟> DailyExpressionGroupSettings; //Field offset: 0x38
	[JsonProperty("wts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅世业丙丞不丂一丆 WeeklyTasksCommonSetting; //Field offset: 0x40
	[JsonProperty("wdc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丝且世丝丐业丏丂丟> WeeklyTasksDaysCount; //Field offset: 0x48
	[JsonProperty("wsr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丛丌丁七丅丙世丄丌> WeeklyTaskStaticRewardSettings; //Field offset: 0x50
	[JsonProperty("wdt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<专三且世丙且丐与丘> WeeklyTaskSettings; //Field offset: 0x58
	[JsonProperty("weg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丟丒丐东业丌丘与丟> WeeklyExpressionGroupSettings; //Field offset: 0x60

	public 丙丏丁丄丆东且一世() { }

}
