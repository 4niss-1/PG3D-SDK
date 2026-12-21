namespace PGCompany;

internal sealed class 与丗丒丁丁专丅丏丂
{
	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 IsEnable; //Field offset: 0x18
	[JsonProperty("sd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 StartDay; //Field offset: 0x20
	[JsonProperty("np", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 NeedPremium; //Field offset: 0x28
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty("lt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 LifeTime; //Field offset: 0x30
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty("tr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 TimeRepeat; //Field offset: 0x38
	[JsonProperty(PropertyName = "it", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丗丛丁丗与三不万> Items; //Field offset: 0x40
	[JsonProperty(PropertyName = "pr", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丗丛丁丗与三不万> Price; //Field offset: 0x48
	[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 IsGift; //Field offset: 0x50
	[JsonProperty("bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 BuyLimit; //Field offset: 0x58
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 Profit; //Field offset: 0x60
	[JsonProperty("mpn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string MainPrefabName; //Field offset: 0x68
	[JsonProperty("vv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string ViewVariant; //Field offset: 0x70
	[JsonProperty("im", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Image; //Field offset: 0x78
	[JsonProperty("si", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string StoreSectionId; //Field offset: 0x80
	[JsonProperty("sl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 SlotId; //Field offset: 0x88
	[JsonProperty("py", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 Priority; //Field offset: 0x90

	public 与丗丒丁丁专丅丏丂() { }

}
