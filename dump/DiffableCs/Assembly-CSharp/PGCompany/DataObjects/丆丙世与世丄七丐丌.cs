namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::TaskHubB (213), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::TaskHub (197), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丆丙世与世丄七丐丌
{
	public class 丑万丝丞丆世丗丆丐
	{
		[JsonProperty(PropertyName = "tr", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> FirstEnterRewards; //Field offset: 0x10
		[JsonProperty("xrc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 X2RewardsCount; //Field offset: 0x18
		[JsonProperty("nv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool NewVersion; //Field offset: 0x20

		public 丑万丝丞丆世丗丆丐() { }

	}

	public class 丒东丑下丗丄业上丟
	{
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丟丈丌丗丈丌丏三 Type; //Field offset: 0x10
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

		public 丒东丑下丗丄业上丟() { }

	}

	[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑万丝丞丆世丗丆丐 CommonSetting; //Field offset: 0x10
	[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丒东丑下丗丄业上丟> TabSettings; //Field offset: 0x18

	public 丆丙世与世丄七丐丌() { }

}
