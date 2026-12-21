namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::FeatureRollout (238), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 世一上丘一与业业东
{
	public sealed class 丟东世丂丂与丛一万
	{
		[JsonProperty(PropertyName = "n", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Name; //Field offset: 0x10
		[DefaultValue(False)]
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnabled; //Field offset: 0x18
		[DefaultValue("rollout")]
		[JsonProperty(PropertyName = "st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Stage; //Field offset: 0x20
		[JsonConverter(typeof(丌一与丄丌丑丑丈丕))]
		[JsonProperty(PropertyName = "pct", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal float Percentage; //Field offset: 0x28
		[JsonProperty(PropertyName = "salt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Salt; //Field offset: 0x30
		[JsonProperty(PropertyName = "mv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string MinVersion; //Field offset: 0x38
		[DefaultValue(丘三丛三丙丄丂七东::All (1))]
		[JsonProperty(PropertyName = "plt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丘三丛三丙丄丂七东 PlatformType; //Field offset: 0x40
		[JsonProperty(PropertyName = "pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<三下且丑丁世丞丙丕> Platforms; //Field offset: 0x48
		[JsonProperty(PropertyName = "ac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> AvailableCountries; //Field offset: 0x50
		[JsonProperty(PropertyName = "uac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> UnavailableCountries; //Field offset: 0x58
		[JsonProperty(PropertyName = "minl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int MinLevel; //Field offset: 0x60
		[JsonProperty(PropertyName = "maxl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int MaxLevel; //Field offset: 0x64
		[JsonProperty(PropertyName = "wl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> Whitelist; //Field offset: 0x68

		public 丟东世丂丂与丛一万() { }

	}

	internal const float 丒丐下丞东万丏丝丟; //Field offset: 0x0
	internal const string 三万丈丙丞万丁丌下; //Field offset: 0x0
	internal const string 丌上丑七万丝丁七丒; //Field offset: 0x0
	internal const string 不七与专丑丌不业丒; //Field offset: 0x0
	[JsonProperty("f")]
	internal List<丟东世丂丂与丛一万> Features; //Field offset: 0x10

	public 世一上丘一与业业东() { }

}
