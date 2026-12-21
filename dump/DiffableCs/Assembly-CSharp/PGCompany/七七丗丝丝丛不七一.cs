namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 七七丗丝丝丛不七一
{
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "type", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丝业丙丒丆与丛丅丘 Type; //Field offset: 0x10
	[JsonProperty(PropertyName = "ii", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int ItemIndex; //Field offset: 0x14
	[JsonProperty(PropertyName = "itemid", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string ItemId; //Field offset: 0x18
	[JsonProperty(PropertyName = "clanstoretab", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal ClanStoreTab ClanStoreTab; //Field offset: 0x20
	[DefaultValue(CategoryNames::None (9990000))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "itemcategory", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal CategoryNames ItemCategory; //Field offset: 0x24
	[DefaultValue(CategoryNames::None (9990000))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "shopcategory", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal CategoryNames ShopCategory; //Field offset: 0x28
	[DefaultValue(丅丐不丈丐下丒丝丈::None (100))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "gamemode", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丅丐不丈丐下丒丝丈 GameMode; //Field offset: 0x2C
	[DefaultValue(东东一丅丒丕世一不::None (0))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "gmg", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 东东一丅丒丕世一不 GameModeGroup; //Field offset: 0x30
	[JsonProperty(PropertyName = "map", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string Map; //Field offset: 0x38
	[JsonProperty(PropertyName = "isbrawl", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	private 丅丂丈丄丆丟专丟万 _isBrawl; //Field offset: 0x40
	[JsonProperty(PropertyName = "tobuywindow", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool ToBuyWindow; //Field offset: 0x48
	[JsonProperty(PropertyName = "section", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string Section; //Field offset: 0x50
	[JsonProperty(PropertyName = "storePromotion", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丗丕一万三丘丏丄丕 StorePromotion; //Field offset: 0x58
	[JsonProperty(PropertyName = "strParam", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string StrParam; //Field offset: 0x60
	internal long 丅丒丁下丞丟丁丝丁; //Field offset: 0x68
	internal 三一且丆万丏丟三丝 三一且丆万丏丟三丝; //Field offset: 0x70
	internal 上丏丁丕丂与丘丙丄 上丏丁丕丂与丘丙丄; //Field offset: 0x78
	internal bool 丈三丘丞丏一丅世三; //Field offset: 0x80
	internal string 万丙上丞一下丘丑一; //Field offset: 0x88
	internal bool 丄丕丘丗下丒丁丁七; //Field offset: 0x90
	internal bool 丄与一丏丟丑丙丛丄; //Field offset: 0x91
	internal bool 丟与丂世丗万丂丕丛; //Field offset: 0x92
	internal 丂丂与丅丗下丏丂一 丂丂与丅丗下丏丂一; //Field offset: 0x98
	internal 丈且三丁丒丆丙上七 丈且三丁丒丆丙上七; //Field offset: 0xA0
	internal 丅丂丈丄丆丟专丟万 万丁丙三丗一丛且丒; //Field offset: 0xA8
	internal Transform 七丂丑七丒且丆丑上; //Field offset: 0xB0
	internal int 一丕丄一丕丕丄一七; //Field offset: 0xB8
	internal string 丞上丅一丁丁七丞专; //Field offset: 0xC0
	internal string 与七丆世丅丅丆丕丑; //Field offset: 0xC8

	[JsonIgnore]
	internal bool 丄丏丕丒丒丙上不七
	{
		internal get { } //Length: 85
		internal set { } //Length: 99
	}

	public 七七丗丝丝丛不七一() { }

	internal bool 万丂丐丙不专丁丈万() { }

	internal void 丒丑世丑不丝丗丈丌(bool 丒丂丐丘丂三丅丐丕) { }

}
