namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::ContentPool (237), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 一丈且丗丞丌丆丂丟
{
	internal sealed class 三万七与业不丞东丈
	{
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("m")]
		internal 丅丈丑上且丏丒下丂 Mode; //Field offset: 0x10
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("oe")]
		internal 上丞丙丞与丈丞下世 OnExhausted; //Field offset: 0x14
		[JsonProperty("fp")]
		internal string FallbackPoolId; //Field offset: 0x18
		[JsonProperty("ls", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool LockSubstitution; //Field offset: 0x20
		[JsonProperty("it")]
		internal List<上上丏丞与丟上专丐> Items; //Field offset: 0x28

		public 三万七与业不丞东丈() { }

	}

	internal sealed class 上上丏丞与丟上专丐
	{
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("i")]
		internal 丅万丟丂丆丙且一丂 Item; //Field offset: 0x10

		public 上上丏丞与丟上专丐() { }

	}

	[JsonProperty("p")]
	internal Dictionary<string, 三万七与业不丞东丈> Pools; //Field offset: 0x10

	public 一丈且丗丞丌丆丂丟() { }

}
