namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::Aghanim (216), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丟丒不三丆不专丌一
{
	public sealed class 丁上丈丁丘与与丗不
	{
		[JsonProperty(PropertyName = "bonus_item_id", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BonusItemId; //Field offset: 0x10
		[JsonProperty(PropertyName = "bonus_icon_url", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BonusIconUrl; //Field offset: 0x18
		[JsonProperty(PropertyName = "bonus_tiers", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<世丁且丌丐下业与一> BonusTiers; //Field offset: 0x20

		public 丁上丈丁丘与与丗不() { }

		internal 世丁且丌丐下业与一 下万业丛丂丌七万下(int 丐世丗万丈丄下且丝) { }

		internal bool 不丁丄丄丟万丁不丌(out int 丄三东丂丘丅丅丄一) { }

	}

	public sealed class 丏丞东丒丁丘丑一一
	{
		[DefaultValue(True)]
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty(PropertyName = "ac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> AvailableCountries; //Field offset: 0x18
		[JsonProperty(PropertyName = "uac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> UnavailableCountries; //Field offset: 0x20
		[DefaultValue(丘三丛三丙丄丂七东::All (1))]
		[JsonProperty(PropertyName = "plt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丘三丛三丙丄丂七东 PlatformType; //Field offset: 0x28
		[JsonProperty(PropertyName = "pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<三下且丑丁世丞丙丕> Platforms; //Field offset: 0x30
		[JsonProperty(PropertyName = "ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x38
		[JsonProperty(PropertyName = "u", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Uri; //Field offset: 0x40
		[DefaultValue("hub")]
		[JsonProperty(PropertyName = "ft", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Feature; //Field offset: 0x48
		[JsonProperty(PropertyName = "iab", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool UseInAppBrowser; //Field offset: 0x50

		public 丏丞东丒丁丘丑一一() { }

	}

	public sealed class 世丁且丌丐下业与一
	{
		[JsonProperty(PropertyName = "payment_number", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PaymentNumber; //Field offset: 0x10
		[JsonProperty(PropertyName = "bonus_per_dollar", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal BonusPerDollar; //Field offset: 0x18
		[JsonProperty(PropertyName = "value_badge_percent", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int ValueBadgePercent; //Field offset: 0x28

		internal bool 上业不专丑下一丝万
		{
			internal get { } //Length: 67
		}

		public 世丁且丌丐下业与一() { }

		internal bool 上丑丅且七丄业丆三(out int 丐世丗万丈丄下且丝) { }

		internal bool 且丂一一丑丘七丟东() { }

	}

	internal const string 丄丒业丆丄丟且丟丑; //Field offset: 0x0
	internal const string 丅且且与丙世上不业; //Field offset: 0x0
	internal const string 丙丑丝丝丟与业业丂; //Field offset: 0x0
	[JsonProperty("rs")]
	internal List<丏丞东丒丁丘丑一一> RuleSetting; //Field offset: 0x10
	[JsonProperty(PropertyName = "bonus", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁上丈丁丘与与丗不 BonusSetting; //Field offset: 0x18

	public 丟丒不三丆不专丌一() { }

}
