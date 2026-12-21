namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 世丝不丘业业下与世
{
	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<上丗丟丅东世丘三丐> Types; //Field offset: 0x18
	[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 TaskId; //Field offset: 0x20
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 NeededCount; //Field offset: 0x28
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x30

	public 世丝不丘业业下与世() { }

}
