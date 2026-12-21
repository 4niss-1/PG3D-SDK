namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[与丆一丟丌丑丄三丕(ConfigId::TaskBook (50), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class TaskBookConfig
{
	public class TaskConfig
	{
		[JsonProperty("id")]
		private 丅丂丈丄丆丟专丟万 _idContainer; //Field offset: 0x10
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal string Description; //Field offset: 0x18
		[JsonConverter(typeof(三上丆丌丙三丙丛万))]
		[JsonProperty("ul", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 丅丂丈丄丆丟专丟万 UnlockLevel; //Field offset: 0x20
		[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal GameConditionSettings ConditionSettings; //Field offset: 0x28
		[JsonProperty("ap", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 七七丗丝丝丛不七一 TransitionSettings; //Field offset: 0x38
		[JsonProperty("r", ItemConverterType = typeof(七丐丞丒业一一三世))]
		internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x40

		[JsonIgnore]
		internal int Id
		{
			internal get { } //Length: 11
			internal set { } //Length: 30
		}

		public TaskConfig() { }

		internal int get_Id() { }

		internal void set_Id(int 丒丂丐丘丂三丅丐丕) { }

	}

	[JsonProperty("tasks")]
	internal Dictionary<String, List`1<TaskConfig>> Tasks; //Field offset: 0x10

	public TaskBookConfig() { }

}
