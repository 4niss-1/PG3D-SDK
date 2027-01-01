namespace PGCompany;

internal class 丘与丝丞丄专丐与丁
{
	internal struct 丅三丐专丈一业东一
	{
		[JsonProperty("id")]
		private 丝且世丝丐业丏丂丟 _id; //Field offset: 0x0
		[JsonProperty("t")]
		internal 下丙东丘丏业丟丝丑 OfferType; //Field offset: 0x8
		[JsonProperty("p")]
		internal 丟丑丟一丒丗丄上丁 PriceCurrency; //Field offset: 0xC
		[JsonProperty("a")]
		internal 七丐三丏丟一丕丈丕 Algorithm; //Field offset: 0x10

		internal int 丝丒丂丌一丒丄下东
		{
			 get { } //Length: 7
		}

		internal int 丟丅丒丑丞丏专丛丁() { }

	}

	internal struct 丗丞丂世丞丆丟专丐
	{
		[JsonProperty("d")]
		private 丝且世丝丐业丏丂丟 _dollarPrice; //Field offset: 0x0
		[JsonProperty("s")]
		internal IntInterval Sale; //Field offset: 0x8

		internal int 丗丝丐丄丟丒丆丙丘
		{
			 get { } //Length: 7
		}

		internal int 丟丅丛丘东丟丛丐丁() { }

	}

	internal struct 且三七丈丙三丐七丆
	{
		[JsonProperty("a")]
		internal 七丐三丏丟一丕丈丕 Algorithm; //Field offset: 0x0
		[JsonProperty("p")]
		private Dictionary<string, List<丝且世丝丐业丏丂丟>> _prices; //Field offset: 0x8
		private Dictionary<IntInterval, List<丝且世丝丐业丏丂丟>> 丗丒业丒丒与丏下丏; //Field offset: 0x10

		internal Dictionary<IntInterval, List<丝且世丝丐业丏丂丟>> 丁丂丐与业世丁三七
		{
			 get { } //Length: 487
		}

		internal Dictionary<IntInterval, List<丝且世丝丐业丏丂丟>> 丟下丌专一丂丞丆与() { }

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
	private List<丗丞丂世丞丆丟专丐> _sales; //Field offset: 0x90
	private 丆一丙丄丘丄丗丈下<丗丞丂世丞丆丟专丐> 业丕专东丝七丌七世; //Field offset: 0x98
	[JsonProperty("sts")]
	internal List<丅三丐专丈一业东一> SlotsSettings; //Field offset: 0xA0
	[JsonProperty("pgs")]
	internal List<且三七丈丙三丐七丆> PaymentGroupsSetting; //Field offset: 0xA8

	internal 丆一丙丄丘丄丗丈下<丗丞丂世丞丆丟专丐> 丄丌且丙丛丙且七丗
	{
		 get { } //Length: 286
	}

	public 丘与丝丞丄专丐与丁() { }

	[CompilerGenerated]
	private void 丆不丙七丌一三丙丟(丗丞丂世丞丆丟专丐 世丙丂丟丂丂丌七专) { }

	internal 丆一丙丄丘丄丗丈下<丗丞丂世丞丆丟专丐> 上丏丙丞丙丅丞丟丝() { }

}
