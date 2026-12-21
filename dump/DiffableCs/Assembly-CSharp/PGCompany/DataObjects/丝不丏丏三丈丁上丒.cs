namespace PGCompany.DataObjects;

internal sealed class 丝不丏丏三丈丁上丒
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
	internal List<String> Providers; //Field offset: 0x30
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string NavigationTag; //Field offset: 0x38
	[JsonIgnore]
	private 上丛丐不丗三世与丑 丑万三万东丂丆丅丅; //Field offset: 0x40
	[JsonProperty("sh", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> ShopsInConfig; //Field offset: 0x48
	[JsonIgnore]
	private List<String> 下与上丗丐丝丂三丗; //Field offset: 0x50
	[JsonProperty("et", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEnableTimer; //Field offset: 0x58

	[JsonIgnore]
	internal 上丛丐不丗三世与丑 丌且丅业不且丗丆丄
	{
		internal get { } //Length: 235
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal List<String> 丞丘丞丟丌丆一丌专
	{
		internal get { } //Length: 237
		internal set { } //Length: 13
	}

	public 丝不丏丏三丈丁上丒() { }

	internal List<String> 万业一丒一丂丅丛下() { }

	internal void 丈丛与丑且与与丈丞(List<String> 丒丂丐丘丂三丅丐丕) { }

	internal void 丏丕丑丞丐七与世专(上丛丐不丗三世与丑 丒丂丐丘丂三丅丐丕) { }

	internal 上丛丐不丗三世与丑 业专业专世东不业丒() { }

}
