namespace PGCompany;

internal class 下业与丘三下上专丌
{
	public struct 一万丈丏丌丕丙丅上
	{
		[JsonProperty("d")]
		private 丅丂丈丄丆丟专丟万 _dollarPrice; //Field offset: 0x0
		[JsonProperty("s")]
		internal IntInterval Sale; //Field offset: 0x8

		internal int 东丙万丌丅丅丆丘下
		{
			internal get { } //Length: 7
		}

		internal int 丙且丁下丕丙专丗丆() { }

	}

	public struct 且丕丟丐丐一丏一世
	{
		[JsonProperty("a")]
		internal 且世不丅丏不丏丌不 Algorithm; //Field offset: 0x0
		[JsonProperty("p")]
		private Dictionary<String, List`1<丅丂丈丄丆丟专丟万>> _prices; //Field offset: 0x8
		private Dictionary<IntInterval, List`1<丅丂丈丄丆丟专丟万>> 丌东专丕三丘丐丙丝; //Field offset: 0x10

		internal Dictionary<IntInterval, List`1<丅丂丈丄丆丟专丟万>> 丗一丝丙丒丁不丟丄
		{
			internal get { } //Length: 487
		}

		internal Dictionary<IntInterval, List`1<丅丂丈丄丆丟专丟万>> 丝且丄丈世丐业上丄() { }

	}

	public struct 丙专丐与丑丂一东万
	{
		[JsonProperty("id")]
		private 丅丂丈丄丆丟专丟万 _id; //Field offset: 0x0
		[JsonProperty("t")]
		internal 丗专专业丏下丁丟万 OfferType; //Field offset: 0x8
		[JsonProperty("p")]
		internal 上一不与三东丌丈丟 PriceCurrency; //Field offset: 0xC
		[JsonProperty("a")]
		internal 且世不丅丏不丏丌不 Algorithm; //Field offset: 0x10

		internal int 下丐丙丒丂丑丄丟丗
		{
			internal get { } //Length: 7
		}

		internal int 东丂丑丁丕丂丐上丞() { }

	}

	[JsonProperty("ver")]
	internal int Version; //Field offset: 0x10
	[JsonProperty("pci")]
	internal int PaymentCalculationPeriod; //Field offset: 0x14
	[JsonProperty("id")]
	internal int SeasonId; //Field offset: 0x18
	[JsonProperty("d_common")]
	internal decimal DetailPriceCommon; //Field offset: 0x20
	[JsonProperty("d_uncommon")]
	internal decimal DetailPriceUncommon; //Field offset: 0x30
	[JsonProperty("d_rare")]
	internal decimal DetailPriceRare; //Field offset: 0x40
	[JsonProperty("d_epic")]
	internal decimal DetailPriceEpic; //Field offset: 0x50
	[JsonProperty("d_legendary")]
	internal decimal DetailPriceLegendary; //Field offset: 0x60
	[JsonProperty("d_mythic")]
	internal decimal DetailPriceMythic; //Field offset: 0x70
	[JsonProperty("d_module")]
	internal decimal DetailModulePrice; //Field offset: 0x80
	[JsonProperty("sls")]
	private List<一万丈丏丌丕丙丅上> _sales; //Field offset: 0x90
	private 丞东下丄丑专世丑丁<一万丈丏丌丕丙丅上> 丞丌丌丈上丟下丐丕; //Field offset: 0x98
	[JsonProperty("sts")]
	internal List<丙专丐与丑丂一东万> SlotsSettings; //Field offset: 0xA0
	[JsonProperty("pgs")]
	internal List<且丕丟丐丐一丏一世> PaymentGroupsSetting; //Field offset: 0xA8

	internal 丞东下丄丑专世丑丁<一万丈丏丌丕丙丅上> 丟一丐丂东与丂万东
	{
		internal get { } //Length: 286
	}

	public 下业与丘三下上专丌() { }

	[CompilerGenerated]
	private void 丌丘三丒丗丏万丂丑(一万丈丏丌丕丙丅上 丛万下三丐且专丂丆) { }

	internal 丞东下丄丑专世丑丁<一万丈丏丌丕丙丅上> 丒丛丝丒万丞三七万() { }

}
