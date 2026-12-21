namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::TutorialTasks (195), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::TutorialTasksB (211), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丗与下丄丘与丂丄丞
{
	public sealed class 丈丑丝七专世丛专丘
	{
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Stage; //Field offset: 0x10
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x18
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Title; //Field offset: 0x20
		[DefaultValue(null)]
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Description; //Field offset: 0x28
		[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x30
		[JsonProperty("ap", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x38
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七七丗丝丝丛不七一 TransitionSettings; //Field offset: 0x40
		[JsonProperty("r", ItemConverterType = typeof(七丐丞丒业一一三世))]
		internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x48

		public 丈丑丝七专世丛专丘() { }

	}

	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丈丑丝七专世丛专丘> TaskSettings; //Field offset: 0x10

	public 丗与下丄丘与丂丄丞() { }

}
