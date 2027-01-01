namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::GemsHarvester (188), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 下下丗丄七与专丞下
{
	internal sealed class 丈上丂丝丒世七丙丌
	{
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x10
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Count; //Field offset: 0x18
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Seconds; //Field offset: 0x20
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Defeat; //Field offset: 0x28
		[JsonProperty("v", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Victory; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x38
		[DefaultValue(null)]
		[JsonProperty("st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string SimpleTexture; //Field offset: 0x40
		[DefaultValue(null)]
		[JsonProperty("ic", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Icon; //Field offset: 0x48

		public 丈上丂丝丒世七丙丌() { }

	}

	internal sealed class 不丛丟下专不丏业丘
	{
		[JsonProperty("g")]
		internal List<三丌业丏专七丘三丕> GameModes; //Field offset: 0x10

		public 不丛丟下专不丏业丘() { }

	}

	[JsonProperty("id")]
	internal List<丈上丂丝丒世七丙丌> ItemDatas; //Field offset: 0x10
	[JsonProperty("cs")]
	internal 不丛丟下专不丏业丘 CommonSetting; //Field offset: 0x18

	public 下下丗丄七与专丞下() { }

}
