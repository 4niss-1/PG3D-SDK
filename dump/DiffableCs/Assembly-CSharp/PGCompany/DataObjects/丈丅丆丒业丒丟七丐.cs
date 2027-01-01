namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::RouletteAds (159), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丈丅丆丒业丒丟七丐
{
	internal class 丁不丄丑丁丌一丑三
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty(PropertyName = "it", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
		internal List<丅万丟丂丆丙且一丂> Items; //Field offset: 0x20
		[JsonProperty(PropertyName = "pr", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
		internal List<丅万丟丂丆丙且一丂> Price; //Field offset: 0x28
		[JsonProperty("bl")]
		internal 丝且世丝丐业丏丂丟 BuyLimit; //Field offset: 0x30
		[JsonProperty("mpn")]
		internal string MainPrefabName; //Field offset: 0x38
		[JsonProperty("vv")]
		internal string ViewVariant; //Field offset: 0x40

		public 丁不丄丑丁丌一丑三() { }

	}

	internal class 丁业丈丏万世丘丈丆
	{
		[JsonProperty("c")]
		internal 丝且世丝丐业丏丂丟 ADSCount; //Field offset: 0x10
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("r")]
		internal 丅万丟丂丆丙且一丂 Reward; //Field offset: 0x18

		public 丁业丈丏万世丘丈丆() { }

	}

	internal class 丐丕丁上丛丒世上丘
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool Enable; //Field offset: 0x18
		[JsonProperty("r", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
		internal List<丅万丟丂丆丙且一丂> Reward; //Field offset: 0x20
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("d")]
		internal 丝且世丝丐业丏丂丟 DelayBetweenShow; //Field offset: 0x28
		[JsonProperty("ex")]
		internal string Expression; //Field offset: 0x30
		[JsonProperty("pn")]
		internal string PrefabName; //Field offset: 0x38
		[JsonProperty("hk")]
		internal string HeaderKey; //Field offset: 0x40
		[JsonProperty("dk")]
		internal string DescriptionKey; //Field offset: 0x48

		public 丐丕丁上丛丒世上丘() { }

	}

	internal class 丐丘一丌业业不丒丛
	{
		[JsonProperty(PropertyName = "it", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
		internal List<丅万丟丂丆丙且一丂> Items; //Field offset: 0x10
		[JsonProperty("dc")]
		internal 丏三一丌丞下丝丘且 DropChance; //Field offset: 0x18
		[JsonProperty("p")]
		internal bool Previewed; //Field offset: 0x2C
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool ShowInPreview; //Field offset: 0x2D

		public 丐丘一丌业业不丒丛() { }

	}

	internal class 丞三不丁不丛万丂且
	{
		[JsonProperty("si")]
		internal 丝且世丝丐业丏丂丟 SeasonId; //Field offset: 0x10
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x18
		[JsonProperty("lv")]
		internal string LobbyView; //Field offset: 0x20
		[JsonProperty("st")]
		internal DateTime Start; //Field offset: 0x28
		[JsonProperty("en")]
		internal DateTime End; //Field offset: 0x30
		[JsonProperty("al")]
		internal 丝且世丝丐业丏丂丟 AdsDayLimit; //Field offset: 0x38
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("da")]
		internal 丝且世丝丐业丏丂丟 DelayBetweenAds; //Field offset: 0x40

		public 丞三不丁不丛万丂且() { }

	}

	[JsonProperty("s")]
	internal 丞三不丁不丛万丂且 CommonSettings; //Field offset: 0x10
	[JsonProperty("c")]
	internal List<丐丘一丌业业不丒丛> CommonCellSettings; //Field offset: 0x18
	[JsonProperty("pc")]
	internal List<丁业丈丏万世丘丈丆> ProgressBarCellSettings; //Field offset: 0x20
	[JsonProperty("pr")]
	internal List<丁不丄丑丁丌一丑三> OfferSettings; //Field offset: 0x28
	[JsonProperty("bs")]
	internal List<丐丕丁上丛丒世上丘> BannerSettings; //Field offset: 0x30

	public 丈丅丆丒业丒丟七丐() { }

}
