namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 一丏一丝丈丛丘且丂
{
	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
	[JsonProperty("sd")]
	internal 丅丂丈丄丆丟专丟万 StartDay; //Field offset: 0x18
	[JsonProperty("ti")]
	internal 丅丂丈丄丆丟专丟万 TaskId; //Field offset: 0x20
	[DefaultValue(上丗丟丅东世丘三丐::Daily (1))]
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 上丗丟丅东世丘三丐 Type; //Field offset: 0x28
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 NeededCount; //Field offset: 0x2C
	[JsonProperty("f", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 IsFree; //Field offset: 0x34
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 Ads; //Field offset: 0x3C
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x48

	public 一丏一丝丈丛丘且丂() { }

}
