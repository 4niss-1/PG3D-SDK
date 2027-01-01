namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::TaskHubB (213), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::TaskHub (197), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 三上三丟丑丛丆世丛
{
	internal class 三专不上且丂丅丗丛
	{
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丑丞丙且丌业丕一不 Type; //Field offset: 0x10
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnable; //Field offset: 0x14
		[DefaultValue(null)]
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Style; //Field offset: 0x18
		[DefaultValue(null)]
		[JsonProperty("tk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TitleKey; //Field offset: 0x20
		[DefaultValue(null)]
		[JsonProperty("mtk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TasksTitleKey; //Field offset: 0x28
		[DefaultValue(null)]
		[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("ipn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string InfoPrefabName; //Field offset: 0x38

		public 三专不上且丂丅丗丛() { }

	}

	internal class 不丛丟下专不丏业丘
	{
		[JsonProperty(PropertyName = "tr", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> FirstEnterRewards; //Field offset: 0x10
		[JsonProperty("xrc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 X2RewardsCount; //Field offset: 0x18
		[JsonProperty("nv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool NewVersion; //Field offset: 0x20

		public 不丛丟下专不丏业丘() { }

	}

	[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 不丛丟下专不丏业丘 CommonSetting; //Field offset: 0x10
	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<三专不上且丂丅丗丛> TabSettings; //Field offset: 0x18

	public 三上三丟丑丛丆世丛() { }

}
