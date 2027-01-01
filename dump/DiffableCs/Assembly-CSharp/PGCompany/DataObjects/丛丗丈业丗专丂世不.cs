namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::SteamAchievements (207), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丛丗丈业丗专丂世不
{
	internal sealed class 专三且世丙且丐与丘
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
		[DefaultValue(True)]
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x20
		[JsonProperty("s")]
		internal string Stat; //Field offset: 0x28
		[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30

		public 专三且世丙且丐与丘() { }

	}

	[JsonProperty("ts")]
	internal List<专三且世丙且丐与丘> TaskSettings; //Field offset: 0x10

	public 丛丗丈业丗专丂世不() { }

}
