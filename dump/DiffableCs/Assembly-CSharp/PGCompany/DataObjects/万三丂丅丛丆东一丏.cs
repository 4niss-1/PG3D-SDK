namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::GemsHarvester (188), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 万三丂丅丛丆东一丏
{
	public sealed class 上且丟丅下丟丌东丙
	{
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x10
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Count; //Field offset: 0x18
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Seconds; //Field offset: 0x20
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Defeat; //Field offset: 0x28
		[JsonProperty("v", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Victory; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x38
		[DefaultValue(null)]
		[JsonProperty("st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string SimpleTexture; //Field offset: 0x40
		[DefaultValue(null)]
		[JsonProperty("ic", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Icon; //Field offset: 0x48

		public 上且丟丅下丟丌东丙() { }

	}

	public sealed class 丑万丝丞丆世丗丆丐
	{
		[JsonProperty("g")]
		internal List<丅丐不丈丐下丒丝丈> GameModes; //Field offset: 0x10

		public 丑万丝丞丆世丗丆丐() { }

	}

	[JsonProperty("id")]
	internal List<上且丟丅下丟丌东丙> ItemDatas; //Field offset: 0x10
	[JsonProperty("cs")]
	internal 丑万丝丞丆世丗丆丐 CommonSetting; //Field offset: 0x18

	public 万三丂丅丛丆东一丏() { }

}
