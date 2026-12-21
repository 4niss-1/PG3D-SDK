namespace PGCompany;

[与丆一丟丌丑丄三丕(ConfigId::PersonalOffers (267), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丘一丆丌丕万丘一丆
{
	public sealed class 丆丂丕丄且丘且丒三
	{
		[JsonProperty("i")]
		internal int Id; //Field offset: 0x10
		[JsonProperty(PropertyName = "n", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Name; //Field offset: 0x18
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnable; //Field offset: 0x20
		[JsonProperty(PropertyName = "ca", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string ConditionAttr; //Field offset: 0x28

		public 丆丂丕丄且丘且丒三() { }

	}

	public sealed class 丏专丙与东一丏三丗
	{
		[JsonProperty("cd")]
		internal int Cooldown; //Field offset: 0x10
		[JsonProperty("cdb")]
		internal int CooldownOnBuy; //Field offset: 0x14
		[JsonProperty("ml")]
		internal int MinLevel; //Field offset: 0x18

		public 丏专丙与东一丏三丗() { }

	}

	public sealed class 丟不丅世丘丐业与万
	{
		[JsonProperty("g")]
		internal int Group; //Field offset: 0x10
		[JsonProperty("o")]
		internal int Order; //Field offset: 0x14
		[JsonProperty("p")]
		internal int GameOffer; //Field offset: 0x18
		[JsonProperty("lt")]
		internal int Lifetime; //Field offset: 0x1C
		[JsonProperty(PropertyName = "cd", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Cooldown; //Field offset: 0x20
		[JsonProperty(PropertyName = "cdb", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> CooldownOnBuy; //Field offset: 0x28

		public 丟不丅世丘丐业与万() { }

	}

	internal const int 与丁万下丞业丑丒丘; //Field offset: 0x0
	internal const int 丂丂且丑上七万丈丌; //Field offset: 0x0
	internal const int 丘专丝一业丏丗丆丘; //Field offset: 0x0
	internal const int 丗丈丁丙三三七丈丂; //Field offset: 0x0
	internal static readonly Int32[] 丗丐三丆丙丞且丐丟; //Field offset: 0x0
	[JsonProperty(PropertyName = "gr", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<丆丂丕丄且丘且丒三> Groups; //Field offset: 0x10
	[JsonProperty(PropertyName = "of", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<丟不丅世丘丐业与万> Offers; //Field offset: 0x18
	[JsonProperty(PropertyName = "st", NullValueHandling = NullValueHandling::Ignore (1))]
	internal 丏专丙与东一丏三丗 Settings; //Field offset: 0x20

	private static 丘一丆丌丕万丘一丆() { }

	public 丘一丆丌丕万丘一丆() { }

}
