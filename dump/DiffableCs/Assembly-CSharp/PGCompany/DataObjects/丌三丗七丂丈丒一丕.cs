namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::OfferWallForB (186), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::OfferWall (185), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丌三丗七丂丈丒一丕
{
	public class 丂丂丈丅丑丆不丁丟
	{
		[JsonProperty("s")]
		internal DateTime Start; //Field offset: 0x10
		[JsonProperty("e")]
		internal DateTime End; //Field offset: 0x18
		[JsonProperty("m")]
		internal 丅丂丈丄丆丟专丟万 Multiplayer; //Field offset: 0x20
		[JsonProperty("vt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丆丅丗下丄丅不丁且> ViewTypes; //Field offset: 0x28

		public 丂丂丈丅丑丆不丁丟() { }

	}

	public class 丄业丄丘丄且丕三丗
	{
		[JsonProperty("p")]
		internal 丟上一专业丕丈丁丟 ProviderId; //Field offset: 0x10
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
		internal List<丂丂丈丅丑丆不丁丟> Schedule; //Field offset: 0x40
		[JsonProperty("vs")]
		internal List<丏丒三下丛丈丙丐丗> ViewSettings; //Field offset: 0x48

		public 丄业丄丘丄且丕三丗() { }

	}

	public class 丏丒三下丛丈丙丐丗
	{
		[JsonProperty("t")]
		internal 丆丅丗下丄丅不丁且 Type; //Field offset: 0x10
		[DefaultValue(null)]
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x18
		[DefaultValue(null)]
		[JsonProperty("tt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TextTitle; //Field offset: 0x20
		[JsonProperty("bc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BannerCooldown; //Field offset: 0x28

		public 丏丒三下丛丈丙丐丗() { }

	}

	[JsonProperty("ps")]
	internal List<丄业丄丘丄且丕三丗> PlacementSettings; //Field offset: 0x10

	public 丌三丗七丂丈丒一丕() { }

}
