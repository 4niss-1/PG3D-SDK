namespace PGCompany.DataObjects;

internal sealed class 下丑丑丑丛丄丙丟丌
{
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Section; //Field offset: 0x10
	[JsonProperty("tlk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TitleLocKey; //Field offset: 0x18
	[JsonProperty("sn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Season; //Field offset: 0x20
	[DefaultValue("layout")]
	[JsonProperty("vv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string ViewVariant; //Field offset: 0x28
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<string> Providers; //Field offset: 0x30
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string NavigationTag; //Field offset: 0x38
	[JsonIgnore]
	private 丒丒下东上业丄丌不 丘丝不七与丝丗丏丒; //Field offset: 0x40
	[JsonProperty("sh", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<string> ShopsInConfig; //Field offset: 0x48
	[JsonIgnore]
	private List<string> 丒丐丌不丏丐丟业丂; //Field offset: 0x50
	[JsonProperty("et", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEnableTimer; //Field offset: 0x58

	[JsonIgnore]
	internal 丒丒下东上业丄丌不 七丒丌丟丞丌丝丅世
	{
		 get { } //Length: 235
		 set { } //Length: 13
	}

	[JsonIgnore]
	internal List<string> 丌丙丕不东丅业丞不
	{
		 get { } //Length: 237
		 set { } //Length: 13
	}

	public 下丑丑丑丛丄丙丟丌() { }

	internal void 上丕丗丌丈丕东东上(丒丒下东上业丄丌不 丁丗世下七丒丑丏丒) { }

	internal List<string> 与丛一丄丏丝丌东业() { }

	internal 丒丒下东上业丄丌不 丏丌丞丈丛丆七丁三() { }

	internal void 丙丆丆丆东业一专上(List<string> 丁丗世下七丒丑丏丒) { }

}
