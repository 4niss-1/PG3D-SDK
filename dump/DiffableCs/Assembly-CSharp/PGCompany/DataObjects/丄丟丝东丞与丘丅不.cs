namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::Aghanim (216), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丄丟丝东丞与丘丅不
{
	internal sealed class 丑丒丙丁丏丗丙世万
	{
		[JsonProperty(PropertyName = "bonus_item_id", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BonusItemId; //Field offset: 0x10
		[JsonProperty(PropertyName = "bonus_icon_url", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BonusIconUrl; //Field offset: 0x18
		[JsonProperty(PropertyName = "bonus_tiers", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<且世三丏专丄一一万> BonusTiers; //Field offset: 0x20

		public 丑丒丙丁丏丗丙世万() { }

		internal 且世三丏专丄一一万 丌丌丑一丏与丂丞上(int 丌下七丆与东丙丑东) { }

		internal bool 丐一不丞丗丙业七丙(out int 丒丐丑万丝丗七丕丑) { }

	}

	internal sealed class 且世三丏专丄一一万
	{
		[JsonProperty(PropertyName = "payment_number", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PaymentNumber; //Field offset: 0x10
		[JsonProperty(PropertyName = "bonus_per_dollar", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal BonusPerDollar; //Field offset: 0x18
		[JsonProperty(PropertyName = "value_badge_percent", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int ValueBadgePercent; //Field offset: 0x28

		internal bool 与丏丂三丆丑丂丐丝
		{
			 get { } //Length: 67
		}

		public 且世三丏专丄一一万() { }

		internal bool 丂丏丏东下丏万丟不(out int 丌下七丆与东丙丑东) { }

		internal bool 丘丞丏万丛丕丁上三() { }

	}

	internal sealed class 业七丘丟一丅丒丈丌
	{
		[DefaultValue(True)]
		[JsonProperty(PropertyName = "e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty(PropertyName = "ac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> AvailableCountries; //Field offset: 0x18
		[JsonProperty(PropertyName = "uac", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> UnavailableCountries; //Field offset: 0x20
		[DefaultValue(三万世丑丅丗与与专::All (1))]
		[JsonProperty(PropertyName = "plt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 三万世丑丅丗与与专 PlatformType; //Field offset: 0x28
		[JsonProperty(PropertyName = "pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丘业不东丄丂下下丂> Platforms; //Field offset: 0x30
		[JsonProperty(PropertyName = "ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x38
		[JsonProperty(PropertyName = "u", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Uri; //Field offset: 0x40
		[DefaultValue("hub")]
		[JsonProperty(PropertyName = "ft", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Feature; //Field offset: 0x48
		[JsonProperty(PropertyName = "iab", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool UseInAppBrowser; //Field offset: 0x50

		public 业七丘丟一丅丒丈丌() { }

	}

	internal const string 丁丘不专与丒上万上; //Field offset: 0x0
	internal const string 丅与一丄丌丞丕丏丐; //Field offset: 0x0
	internal const string 丝万丛丈丈丌丞丈世; //Field offset: 0x0
	[JsonProperty("rs")]
	internal List<业七丘丟一丅丒丈丌> RuleSetting; //Field offset: 0x10
	[JsonProperty(PropertyName = "bonus", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丒丙丁丏丗丙世万 BonusSetting; //Field offset: 0x18

	public 丄丟丝东丞与丘丅不() { }

}
