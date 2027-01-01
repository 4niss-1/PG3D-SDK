namespace PGCompany;

internal class ClanCommonData
{
	[JsonProperty("p")]
	internal List<丘下丕七丆上且丘七> Products; //Field offset: 0x10
	[JsonProperty("tsi")]
	internal Dictionary<ClanStoreTab, List<StoreItemSettings>> TabStoreItems; //Field offset: 0x18
	[JsonProperty("o")]
	internal 丘与丝丞丄专丐与丁 Offers; //Field offset: 0x20
	[JsonProperty("cs")]
	internal ClanStoreData ClanStoreData; //Field offset: 0x28
	[JsonProperty("tsp")]
	internal Dictionary<ClanStoreTab, List<StorePromotionSettings>> TabStorePromotions; //Field offset: 0x30
	[JsonProperty("rs")]
	internal Dictionary<string, int> ClanTimeRestrictions; //Field offset: 0x38

	public ClanCommonData() { }

}
