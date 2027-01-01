namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::FeatureRollout (238), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 东丆丘丒丙一丅东一
{
	internal sealed class 丙不一丈上不丅丈丟
	{
		[JsonProperty(PropertyName = "n", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Name; //Field offset: 0x10
		[DefaultValue(False)]
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnabled; //Field offset: 0x18
		[DefaultValue("rollout")]
		[JsonProperty(PropertyName = "st", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Stage; //Field offset: 0x20
		[JsonConverter(typeof(丈丈丕业丝丙丛丂东))]
		[JsonProperty(PropertyName = "pct", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal float Percentage; //Field offset: 0x28
		[JsonProperty(PropertyName = "salt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Salt; //Field offset: 0x30
		[JsonProperty(PropertyName = "mv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string MinVersion; //Field offset: 0x38
		[DefaultValue(三万世丑丅丗与与专::All (1))]
		[JsonProperty(PropertyName = "plt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 三万世丑丅丗与与专 PlatformType; //Field offset: 0x40
		[JsonProperty(PropertyName = "pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丘业不东丄丂下下丂> Platforms; //Field offset: 0x48
		[JsonProperty(PropertyName = "ac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> AvailableCountries; //Field offset: 0x50
		[JsonProperty(PropertyName = "uac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> UnavailableCountries; //Field offset: 0x58
		[JsonProperty(PropertyName = "minl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int MinLevel; //Field offset: 0x60
		[JsonProperty(PropertyName = "maxl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int MaxLevel; //Field offset: 0x64
		[JsonProperty(PropertyName = "wl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> Whitelist; //Field offset: 0x68

		public 丙不一丈上不丅丈丟() { }

	}

	internal const float 一三万且东专丌世丘; //Field offset: 0x0
	internal const string 丈与不丛丆丌丕丕万; //Field offset: 0x0
	internal const string 丈丐丟下上丟下东丅; //Field offset: 0x0
	internal const string 且且丄丕丑三丐丌一; //Field offset: 0x0
	[JsonProperty("f")]
	internal List<丙不一丈上不丅丈丟> Features; //Field offset: 0x10

	public 东丆丘丒丙一丅东一() { }

}
