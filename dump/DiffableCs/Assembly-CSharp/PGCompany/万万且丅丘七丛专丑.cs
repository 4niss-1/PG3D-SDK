namespace PGCompany;

[世丞下丛不且专三丕(ConfigId::ConstructableOffers (104), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 万万且丅丘七丛专丑
{
	internal class 丂东与下丝丕丁丑丙
	{
		[JsonProperty("ip")]
		internal 丏业东丘丙世世一丕 ItemGroup; //Field offset: 0x10
		[JsonProperty("ir")]
		internal ItemRarity ItemRarity; //Field offset: 0x14
		[JsonProperty("ci")]
		internal 丝且世丝丐业丏丂丟 CountItems; //Field offset: 0x18
		[JsonProperty("aip")]
		internal List<丅万丟丂丆丙且一丂> AlternativeItemParams; //Field offset: 0x20

		public 丂东与下丝丕丁丑丙() { }

	}

	internal class 丅三丐专丈一业东一
	{
		[JsonProperty("rss")]
		internal List<丂东与下丝丕丁丑丙> RegularSlotsSettings; //Field offset: 0x10
		[JsonProperty("gsp")]
		internal List<丅万丟丂丆丙且一丂> GiftSlotItemParams; //Field offset: 0x18

		public 丅三丐专丈一业东一() { }

	}

	internal class 不丛丟下专不丏业丘
	{
		[JsonProperty("v")]
		internal 丝且世丝丐业丏丂丟 Version; //Field offset: 0x10
		[JsonProperty("pt")]
		internal DateTime PresentationTime; //Field offset: 0x18
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x20
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x28
		[JsonProperty("oc")]
		internal 丝且世丝丐业丏丂丟 OffersCount; //Field offset: 0x30
		[JsonProperty("pc")]
		internal 丝且世丝丐业丏丂丟 PayCount; //Field offset: 0x38
		[JsonProperty("ai")]
		internal Dictionary<丏业东丘丙世世一丕, List<丅万丟丂丆丙且一丂>> AvailableItemsParams; //Field offset: 0x40
		[JsonProperty("cl")]
		internal 丝且世丝丐业丏丂丟 CooldownInLobby; //Field offset: 0x48
		[JsonProperty("lo")]
		internal 丝且世丝丐业丏丂丟 LevelOpen; //Field offset: 0x50
		[JsonProperty("tr")]
		internal 丝且世丝丐业丏丂丟 TimeRepeat; //Field offset: 0x58

		public 不丛丟下专不丏业丘() { }

	}

	internal class 丐丙上业下丒下与丙
	{
		[JsonProperty("ip")]
		internal 丝且世丝丐业丏丂丟 InappPrice; //Field offset: 0x10
		[JsonProperty("op")]
		internal 丝且世丝丐业丏丂丟 OldPrice; //Field offset: 0x18
		[JsonProperty("s")]
		internal 丝且世丝丐业丏丂丟 Sale; //Field offset: 0x20
		[JsonProperty("ss")]
		internal List<丅三丐专丈一业东一> SlotsSettings; //Field offset: 0x28

		public 丐丙上业下丒下与丙() { }

	}

	[JsonProperty("c")]
	internal 不丛丟下专不丏业丘 Common; //Field offset: 0x10
	[JsonProperty("cs")]
	internal Dictionary<PlayerPaymentType, List<丝且世丝丐业丏丂丟>> CohortSettings; //Field offset: 0x18
	[JsonProperty("os")]
	internal List<丐丙上业下丒下与丙> OffersSettings; //Field offset: 0x20

	public 万万且丅丘七丛专丑() { }

}
