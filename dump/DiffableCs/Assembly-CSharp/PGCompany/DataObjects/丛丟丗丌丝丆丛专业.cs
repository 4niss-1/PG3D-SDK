namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::RegularTasks (196), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::RegularTasksB (212), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丛丟丗丌丝丆丛专业
{
	public sealed class 丅东丐丑丝世丒下丘
	{
		[JsonProperty("sd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime StartDate; //Field offset: 0x10
		[JsonProperty("rdc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 RefreshDayCount; //Field offset: 0x18

		public 丅东丐丑丝世丒下丘() { }

	}

	public sealed class 丈丑丝七专世丛专丘
	{
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Complexity; //Field offset: 0x10
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x18
		[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 TaskId; //Field offset: 0x20
		[JsonProperty("rc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval RangeCount; //Field offset: 0x28
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x30
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Group; //Field offset: 0x38
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 ExpressionGroup; //Field offset: 0x40

		public 丈丑丝七专世丛专丘() { }

	}

	public sealed class 与丈下丙东丝丛丏丁
	{
		[JsonProperty("atc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 AdsTaskNeededCount; //Field offset: 0x10
		[JsonProperty("rt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string RefreshTime; //Field offset: 0x18

		public 与丈下丙东丝丛丏丁() { }

	}

	public sealed class 丘七丅东业世丝万丄
	{
		[JsonProperty("t")]
		internal 丐丂世万业丗丛丁丐 Type; //Field offset: 0x10
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x18
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x20

		public 丘七丅东业世丝万丄() { }

	}

	public sealed class 丛丄七与与丙丒东丏
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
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
		internal 七七丗丝丝丛不七一 TransitionSettings; //Field offset: 0x38

		public 丛丄七与与丙丒东丏() { }

	}

	public sealed class 丞上世丞丁丟丒东业
	{
		[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 ExpressionGroup; //Field offset: 0x10
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x18

		public 丞上世丞丁丟丒东业() { }

	}

	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丛丄七与与丙丒东丏> BaseTaskSettings; //Field offset: 0x10
	[JsonProperty("rts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 与丈下丙东丝丛丏丁 DailyTasksCommonSetting; //Field offset: 0x18
	[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅丂丈丄丆丟专丟万> DailyTasksDaysCount; //Field offset: 0x20
	[JsonProperty("dsr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丘七丅东业世丝万丄> DailyTaskStaticRewardSettings; //Field offset: 0x28
	[JsonProperty("dt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丈丑丝七专世丛专丘> DailyTaskSettings; //Field offset: 0x30
	[JsonProperty("eg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丞上世丞丁丟丒东业> DailyExpressionGroupSettings; //Field offset: 0x38
	[JsonProperty("wts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅东丐丑丝世丒下丘 WeeklyTasksCommonSetting; //Field offset: 0x40
	[JsonProperty("wdc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅丂丈丄丆丟专丟万> WeeklyTasksDaysCount; //Field offset: 0x48
	[JsonProperty("wsr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丘七丅东业世丝万丄> WeeklyTaskStaticRewardSettings; //Field offset: 0x50
	[JsonProperty("wdt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丈丑丝七专世丛专丘> WeeklyTaskSettings; //Field offset: 0x58
	[JsonProperty("weg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丞上世丞丁丟丒东业> WeeklyExpressionGroupSettings; //Field offset: 0x60

	public 丛丟丗丌丝丆丛专业() { }

}
