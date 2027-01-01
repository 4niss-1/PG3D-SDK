namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[世丞下丛不且专三丕(ConfigId::TaskBook (50), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class TaskBookConfig
{
	internal class TaskConfig
	{
		[JsonProperty("id")]
		private 丝且世丝丐业丏丂丟 _idContainer; //Field offset: 0x10
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal string Description; //Field offset: 0x18
		[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
		[JsonProperty("ul", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 丝且世丝丐业丏丂丟 UnlockLevel; //Field offset: 0x20
		[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal GameConditionSettings ConditionSettings; //Field offset: 0x28
		[JsonProperty("ap", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 万七万与不丟上与丟 TransitionSettings; //Field offset: 0x38
		[JsonProperty("r", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
		internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x40

		[JsonIgnore]
		internal int Id
		{
			 get { } //Length: 11
			 set { } //Length: 30
		}

		public TaskConfig() { }

		internal int get_Id() { }

		internal void set_Id(int 丁丗世下七丒丑丏丒) { }

	}

	[JsonProperty("tasks")]
	internal Dictionary<string, List<TaskConfig>> Tasks; //Field offset: 0x10

	public TaskBookConfig() { }

}
