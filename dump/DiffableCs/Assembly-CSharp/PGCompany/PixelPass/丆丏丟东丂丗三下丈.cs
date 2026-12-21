namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丆丏丟东丂丗三下丈
{
	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
	[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Texture; //Field offset: 0x18
	[DefaultValue(null)]
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Title; //Field offset: 0x20
	[DefaultValue(null)]
	[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Description; //Field offset: 0x28
	[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowProgress; //Field offset: 0x30
	[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal GameTaskActionSettings ActionSettings; //Field offset: 0x38
	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 七七丗丝丝丛不七一 TransitionSettings; //Field offset: 0x40
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x48

	public 丆丏丟东丂丗三下丈() { }

}
