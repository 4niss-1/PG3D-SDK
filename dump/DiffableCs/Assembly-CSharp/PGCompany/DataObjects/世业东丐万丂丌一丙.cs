namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::ContentPool (237), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 世业东丐万丂丌一丙
{
	public sealed class 一丝丌丟上丛丏丞丂
	{
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("i")]
		internal 七丗丛丁丗与三不万 Item; //Field offset: 0x10

		public 一丝丌丟上丛丏丞丂() { }

	}

	public sealed class 丈丄世且丆丆丗下丞
	{
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("m")]
		internal 丟三丒万三丌丂三丙 Mode; //Field offset: 0x10
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("oe")]
		internal 丞丁不丙下且万丂丅 OnExhausted; //Field offset: 0x14
		[JsonProperty("fp")]
		internal string FallbackPoolId; //Field offset: 0x18
		[JsonProperty("ls", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool LockSubstitution; //Field offset: 0x20
		[JsonProperty("it")]
		internal List<一丝丌丟上丛丏丞丂> Items; //Field offset: 0x28

		public 丈丄世且丆丆丗下丞() { }

	}

	[JsonProperty("p")]
	internal Dictionary<String, 丈丄世且丆丆丗下丞> Pools; //Field offset: 0x10

	public 世业东丐万丂丌一丙() { }

}
