namespace PGCompany;

[与丆一丟丌丑丄三丕(ConfigId::ConstructableOffers (104), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 丁专丐七丐万七丞东
{
	public class 丑万丝丞丆世丗丆丐
	{
		[JsonProperty("v")]
		internal 丅丂丈丄丆丟专丟万 Version; //Field offset: 0x10
		[JsonProperty("pt")]
		internal DateTime PresentationTime; //Field offset: 0x18
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x20
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x28
		[JsonProperty("oc")]
		internal 丅丂丈丄丆丟专丟万 OffersCount; //Field offset: 0x30
		[JsonProperty("pc")]
		internal 丅丂丈丄丆丟专丟万 PayCount; //Field offset: 0x38
		[JsonProperty("ai")]
		internal Dictionary<丄丛三丏丘丙丞丂丁, List`1<七丗丛丁丗与三不万>> AvailableItemsParams; //Field offset: 0x40
		[JsonProperty("cl")]
		internal 丅丂丈丄丆丟专丟万 CooldownInLobby; //Field offset: 0x48
		[JsonProperty("lo")]
		internal 丅丂丈丄丆丟专丟万 LevelOpen; //Field offset: 0x50
		[JsonProperty("tr")]
		internal 丅丂丈丄丆丟专丟万 TimeRepeat; //Field offset: 0x58

		public 丑万丝丞丆世丗丆丐() { }

	}

	public class 丘丞丏丐丏丄丝业丅
	{
		[JsonProperty("ip")]
		internal 丄丛三丏丘丙丞丂丁 ItemGroup; //Field offset: 0x10
		[JsonProperty("ir")]
		internal ItemRarity ItemRarity; //Field offset: 0x14
		[JsonProperty("ci")]
		internal 丅丂丈丄丆丟专丟万 CountItems; //Field offset: 0x18
		[JsonProperty("aip")]
		internal List<七丗丛丁丗与三不万> AlternativeItemParams; //Field offset: 0x20

		public 丘丞丏丐丏丄丝业丅() { }

	}

	public class 丙专丐与丑丂一东万
	{
		[JsonProperty("rss")]
		internal List<丘丞丏丐丏丄丝业丅> RegularSlotsSettings; //Field offset: 0x10
		[JsonProperty("gsp")]
		internal List<七丗丛丁丗与三不万> GiftSlotItemParams; //Field offset: 0x18

		public 丙专丐与丑丂一东万() { }

	}

	public class 东丁丁东一世上丕丆
	{
		[JsonProperty("ip")]
		internal 丅丂丈丄丆丟专丟万 InappPrice; //Field offset: 0x10
		[JsonProperty("op")]
		internal 丅丂丈丄丆丟专丟万 OldPrice; //Field offset: 0x18
		[JsonProperty("s")]
		internal 丅丂丈丄丆丟专丟万 Sale; //Field offset: 0x20
		[JsonProperty("ss")]
		internal List<丙专丐与丑丂一东万> SlotsSettings; //Field offset: 0x28

		public 东丁丁东一世上丕丆() { }

	}

	[JsonProperty("c")]
	internal 丑万丝丞丆世丗丆丐 Common; //Field offset: 0x10
	[JsonProperty("cs")]
	internal Dictionary<PlayerPaymentType, List`1<丅丂丈丄丆丟专丟万>> CohortSettings; //Field offset: 0x18
	[JsonProperty("os")]
	internal List<东丁丁东一世上丕丆> OffersSettings; //Field offset: 0x20

	public 丁专丐七丐万七丞东() { }

}
