namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丟上丏三丏丝专丄且
{
	[JsonProperty("l")]
	internal 丅丂丈丄丆丟专丟万 Level; //Field offset: 0x10
	[DefaultValue(丒专专丕三丈丙丕世::Regular (2))]
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丒专专丕三丈丙丕世 Type; //Field offset: 0x18
	[JsonProperty("p")]
	internal 丅丂丈丄丆丟专丟万 NumPage; //Field offset: 0x1C
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 Exp; //Field offset: 0x24
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x30
	[JsonProperty(PropertyName = "ar", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丗丛丁丗与三不万> AlternativeRewards; //Field offset: 0x38
	[JsonProperty("f", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 IsFree; //Field offset: 0x40
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsCool; //Field offset: 0x48
	[JsonProperty("vc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsVeryCool; //Field offset: 0x49
	[JsonProperty("sb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丟丙丄丒专丅丌世三 ShowOnBuyCard; //Field offset: 0x4C

	public 丟上丏三丏丝专丄且() { }

}
