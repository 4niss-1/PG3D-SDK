namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::RouletteAds (159), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丁三东丅丒丛丝丟下
{
	public class 七丕丂丘专丟世丟丒
	{
		[JsonProperty("c")]
		internal 丅丂丈丄丆丟专丟万 ADSCount; //Field offset: 0x10
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("r")]
		internal 七丗丛丁丗与三不万 Reward; //Field offset: 0x18

		public 七丕丂丘专丟世丟丒() { }

	}

	public class 万丏丑七三丅丆与丗
	{
		[JsonProperty(PropertyName = "it", ItemConverterType = typeof(七丐丞丒业一一三世))]
		internal List<七丗丛丁丗与三不万> Items; //Field offset: 0x10
		[JsonProperty("dc")]
		internal 万丛世且丄丗丗东丆 DropChance; //Field offset: 0x18
		[JsonProperty("p")]
		internal bool Previewed; //Field offset: 0x2C
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool ShowInPreview; //Field offset: 0x2D

		public 万丏丑七三丅丆与丗() { }

	}

	public class 丈丄万丒丘丝一与且
	{
		[JsonProperty("si")]
		internal 丅丂丈丄丆丟专丟万 SeasonId; //Field offset: 0x10
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x18
		[JsonProperty("lv")]
		internal string LobbyView; //Field offset: 0x20
		[JsonProperty("st")]
		internal DateTime Start; //Field offset: 0x28
		[JsonProperty("en")]
		internal DateTime End; //Field offset: 0x30
		[JsonProperty("al")]
		internal 丅丂丈丄丆丟专丟万 AdsDayLimit; //Field offset: 0x38
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("da")]
		internal 丅丂丈丄丆丟专丟万 DelayBetweenAds; //Field offset: 0x40

		public 丈丄万丒丘丝一与且() { }

	}

	public class 丐丆丛且丙丛丆丘丌
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty(PropertyName = "it", ItemConverterType = typeof(七丐丞丒业一一三世))]
		internal List<七丗丛丁丗与三不万> Items; //Field offset: 0x20
		[JsonProperty(PropertyName = "pr", ItemConverterType = typeof(七丐丞丒业一一三世))]
		internal List<七丗丛丁丗与三不万> Price; //Field offset: 0x28
		[JsonProperty("bl")]
		internal 丅丂丈丄丆丟专丟万 BuyLimit; //Field offset: 0x30
		[JsonProperty("mpn")]
		internal string MainPrefabName; //Field offset: 0x38
		[JsonProperty("vv")]
		internal string ViewVariant; //Field offset: 0x40

		public 丐丆丛且丙丛丆丘丌() { }

	}

	public class 东丐丄丙丑万一丛不
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool Enable; //Field offset: 0x18
		[JsonProperty("r", ItemConverterType = typeof(七丐丞丒业一一三世))]
		internal List<七丗丛丁丗与三不万> Reward; //Field offset: 0x20
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("d")]
		internal 丅丂丈丄丆丟专丟万 DelayBetweenShow; //Field offset: 0x28
		[JsonProperty("ex")]
		internal string Expression; //Field offset: 0x30
		[JsonProperty("pn")]
		internal string PrefabName; //Field offset: 0x38
		[JsonProperty("hk")]
		internal string HeaderKey; //Field offset: 0x40
		[JsonProperty("dk")]
		internal string DescriptionKey; //Field offset: 0x48

		public 东丐丄丙丑万一丛不() { }

	}

	[JsonProperty("s")]
	internal 丈丄万丒丘丝一与且 CommonSettings; //Field offset: 0x10
	[JsonProperty("c")]
	internal List<万丏丑七三丅丆与丗> CommonCellSettings; //Field offset: 0x18
	[JsonProperty("pc")]
	internal List<七丕丂丘专丟世丟丒> ProgressBarCellSettings; //Field offset: 0x20
	[JsonProperty("pr")]
	internal List<丐丆丛且丙丛丆丘丌> OfferSettings; //Field offset: 0x28
	[JsonProperty("bs")]
	internal List<东丐丄丙丑万一丛不> BannerSettings; //Field offset: 0x30

	public 丁三东丅丒丛丝丟下() { }

}
