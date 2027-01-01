namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::TutorialTasks (195), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::TutorialTasksB (211), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丆丛世丘丐世丟东不
{
	internal sealed class 专三且世丙且丐与丘
	{
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Stage; //Field offset: 0x10
		[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x18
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
		internal 万七万与不丟上与丟 TransitionSettings; //Field offset: 0x40
		[JsonProperty("r", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
		internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x48

		public 专三且世丙且丐与丘() { }

	}

	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<专三且世丙且丐与丘> TaskSettings; //Field offset: 0x10

	public 丆丛世丘丐世丟东不() { }

}
