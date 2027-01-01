namespace PGCompany;

[世丞下丛不且专三丕(ConfigId::PersonalOffers (267), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 且丁丏丂与下丐丆丞
{
	internal sealed class 丅七丏丂不丙丌万业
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
		internal Nullable<int> Cooldown; //Field offset: 0x20
		[JsonProperty(PropertyName = "cdb", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> CooldownOnBuy; //Field offset: 0x28

		public 丅七丏丂不丙丌万业() { }

	}

	internal sealed class 丑丕三下丛下一七丟
	{
		[JsonProperty("i")]
		internal int Id; //Field offset: 0x10
		[JsonProperty(PropertyName = "n", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Name; //Field offset: 0x18
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnable; //Field offset: 0x20
		[JsonProperty(PropertyName = "ca", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string ConditionAttr; //Field offset: 0x28

		public 丑丕三下丛下一七丟() { }

	}

	internal sealed class 丝丁上丒下丒万丟东
	{
		[JsonProperty("cd")]
		internal int Cooldown; //Field offset: 0x10
		[JsonProperty("cdb")]
		internal int CooldownOnBuy; //Field offset: 0x14
		[JsonProperty("ml")]
		internal int MinLevel; //Field offset: 0x18

		public 丝丁上丒下丒万丟东() { }

	}

	internal const int 东专丌专丁东丘与丈; //Field offset: 0x0
	internal const int 丝三丈丏且万丝丁专; //Field offset: 0x0
	internal const int 东丘丏丕三万丏丄丝; //Field offset: 0x0
	internal const int 与丐丞丕丂与丅丑上; //Field offset: 0x0
	internal static readonly int[] 丕丈丟丗丗丝业业且; //Field offset: 0x0
	[JsonProperty(PropertyName = "gr", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<丑丕三下丛下一七丟> Groups; //Field offset: 0x10
	[JsonProperty(PropertyName = "of", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<丅七丏丂不丙丌万业> Offers; //Field offset: 0x18
	[JsonProperty(PropertyName = "st", NullValueHandling = NullValueHandling::Ignore (1))]
	internal 丝丁上丒下丒万丟东 Settings; //Field offset: 0x20

	private static 且丁丏丂与下丐丆丞() { }

	public 且丁丏丂与下丐丆丞() { }

}
