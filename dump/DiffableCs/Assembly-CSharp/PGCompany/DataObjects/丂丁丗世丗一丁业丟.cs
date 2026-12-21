namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::CardRoulette (168), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丂丁丗世丗一丁业丟
{
	public class 丁丈与丞下三丂丏下
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 UniqueId; //Field offset: 0x10
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x18
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("lo")]
		internal 丅丂丈丄丆丟专丟万 LevelOpen; //Field offset: 0x30
		[JsonProperty("d")]
		internal 丅丂丈丄丆丟专丟万 FirstOpenDiscount; //Field offset: 0x38
		[JsonProperty("p", ItemConverterType = typeof(七丐丞丒业一一三世))]
		internal List<七丗丛丁丗与三不万> OpenPrices; //Field offset: 0x40
		[JsonProperty("c")]
		internal List<丅丂丈丄丆丟专丟万> ChestIds; //Field offset: 0x48
		[JsonProperty("a")]
		internal List<丅丂丈丄丆丟专丟万> AttributeIds; //Field offset: 0x50
		[JsonProperty("cs")]
		internal List<丁丝丑丅业丈专丁丗> ChestSettings; //Field offset: 0x58

		public 丁丈与丞下三丂丏下() { }

	}

	public class 丁丝丑丅业丈专丁丗
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
		[JsonProperty("c")]
		internal List<丂丁丂丙上三丞丛丝> RewardSettings; //Field offset: 0x18

		public 丁丝丑丅业丈专丁丗() { }

	}

	public class 丂丁丂丙上三丞丛丝
	{
		[JsonProperty("ci")]
		internal 丅丂丈丄丆丟专丟万 CellId; //Field offset: 0x10
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("i")]
		internal 七丗丛丁丗与三不万 Item; //Field offset: 0x18
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("ai", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 七丗丛丁丗与三不万 AlterItem; //Field offset: 0x58
		[JsonProperty("dc")]
		internal 万丛世且丄丗丗东丆 DropChance; //Field offset: 0x98
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool Previewed; //Field offset: 0xAC
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool ShowInPreview; //Field offset: 0xAD
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool Cool; //Field offset: 0xAE
		[DefaultValue(null)]
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal string Expression; //Field offset: 0xB0

		public 丂丁丂丙上三丞丛丝() { }

	}

	[JsonProperty("s")]
	internal List<丁丈与丞下三丂丏下> RouletteSettings; //Field offset: 0x10

	public 丂丁丗世丗一丁业丟() { }

}
