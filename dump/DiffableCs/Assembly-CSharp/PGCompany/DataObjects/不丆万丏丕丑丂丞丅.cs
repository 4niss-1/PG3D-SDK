namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::OfferWallForB (186), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::OfferWall (185), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 不丆万丏丕丑丂丞丅
{
	internal class 七丐下世丝丏且丞丒
	{
		[JsonProperty("p")]
		internal 丘与业丒丐丙丏丟下 ProviderId; //Field offset: 0x10
		[JsonProperty("pi")]
		internal string PlacementNameIos; //Field offset: 0x18
		[JsonProperty("pa")]
		internal string PlacementNameAndroid; //Field offset: 0x20
		[JsonProperty("i")]
		internal int ItemIndex; //Field offset: 0x28
		[DefaultValue(null)]
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Style; //Field offset: 0x30
		[DefaultValue(null)]
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ExpressionEnabled; //Field offset: 0x38
		[JsonProperty("sh")]
		internal List<丐一七丏七丆丆丕七> Schedule; //Field offset: 0x40
		[JsonProperty("vs")]
		internal List<丏丕丂且一七丙丑丅> ViewSettings; //Field offset: 0x48

		public 七丐下世丝丏且丞丒() { }

	}

	internal class 丏丕丂且一七丙丑丅
	{
		[JsonProperty("t")]
		internal 丂东丈丄与业丑丙七 Type; //Field offset: 0x10
		[DefaultValue(null)]
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x18
		[DefaultValue(null)]
		[JsonProperty("tt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TextTitle; //Field offset: 0x20
		[JsonProperty("bc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BannerCooldown; //Field offset: 0x28

		public 丏丕丂且一七丙丑丅() { }

	}

	internal class 丐一七丏七丆丆丕七
	{
		[JsonProperty("s")]
		internal DateTime Start; //Field offset: 0x10
		[JsonProperty("e")]
		internal DateTime End; //Field offset: 0x18
		[JsonProperty("m")]
		internal 丝且世丝丐业丏丂丟 Multiplayer; //Field offset: 0x20
		[JsonProperty("vt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丂东丈丄与业丑丙七> ViewTypes; //Field offset: 0x28

		public 丐一七丏七丆丆丕七() { }

	}

	[JsonProperty("ps")]
	internal List<七丐下世丝丏且丞丒> PlacementSettings; //Field offset: 0x10

	public 不丆万丏丕丑丂丞丅() { }

}
