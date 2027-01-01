namespace PGCompany;

[世丞下丛不且专三丕(ConfigId::DoubleOffers (109), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 万丌丟丁丗专丒丁丗
{
	internal struct 不丛丟下专不丏业丘
	{
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x0
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x8
		[JsonProperty("tr")]
		internal 丝且世丝丐业丏丂丟 TimeRepeat; //Field offset: 0x10
		[JsonProperty("d")]
		internal 丝且世丝丐业丏丂丟 Duration; //Field offset: 0x18
		[JsonProperty("w")]
		internal 丝且世丝丐业丏丂丟 NeedWarning; //Field offset: 0x20
		[JsonProperty("brt")]
		internal 丝且世丝丐业丏丂丟 BannerRepeatTime; //Field offset: 0x28
		[JsonProperty("lo")]
		internal 丝且世丝丐业丏丂丟 LevelOpen; //Field offset: 0x30

	}

	internal class 丐下业七丛万专丙三
	{
		[JsonProperty("itf")]
		internal List<string> ItemsFirst; //Field offset: 0x10
		[JsonProperty("its")]
		internal List<string> ItemsSeconds; //Field offset: 0x18

		public 丐下业七丛万专丙三() { }

	}

	internal class 丒七丝丌丂丝丛丄丑
	{
		[JsonProperty("ipf")]
		internal 丝且世丝丐业丏丂丟 InappPriceFirst; //Field offset: 0x10
		[JsonProperty("sf")]
		internal 丝且世丝丐业丏丂丟 SaleFirst; //Field offset: 0x18
		[JsonProperty("spf")]
		internal 丝且世丝丐业丏丂丟 ShowPriceFirst; //Field offset: 0x20
		[JsonProperty("ips")]
		internal 丝且世丝丐业丏丂丟 InappPriceSecond; //Field offset: 0x28
		[JsonProperty("ss")]
		internal 丝且世丝丐业丏丂丟 SaleSecond; //Field offset: 0x30
		[JsonProperty("sps")]
		internal 丝且世丝丐业丏丂丟 ShowPriceSecond; //Field offset: 0x38

		public 丒七丝丌丂丝丛丄丑() { }

	}

	[JsonProperty("c")]
	internal 不丛丟下专不丏业丘 Common; //Field offset: 0x10
	[JsonProperty("ch")]
	internal Dictionary<PlayerPaymentType, 丒七丝丌丂丝丛丄丑> CohortsSettings; //Field offset: 0x48
	[JsonProperty("pc")]
	internal Dictionary<int, List<丐下业七丛万专丙三>> Packs; //Field offset: 0x50
	[JsonProperty("ai")]
	internal Dictionary<int, Dictionary<string, List<丅万丟丂丆丙且一丂>>> AvailableItems; //Field offset: 0x58

	public 万丌丟丁丗专丒丁丗() { }

}
