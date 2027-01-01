namespace PGCompany.PixelPass;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 万不丒丂丛万丗丁丏
{
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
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
	internal 万七万与不丟上与丟 TransitionSettings; //Field offset: 0x40
	[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x48

	public 万不丒丂丛万丗丁丏() { }

}
