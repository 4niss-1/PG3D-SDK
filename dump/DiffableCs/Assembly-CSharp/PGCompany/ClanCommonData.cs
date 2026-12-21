namespace PGCompany;

internal class ClanCommonData
{
	[JsonProperty("p")]
	internal List<三不丟丘丆丁且丁丆> Products; //Field offset: 0x10
	[JsonProperty("tsi")]
	internal Dictionary<ClanStoreTab, List`1<StoreItemSettings>> TabStoreItems; //Field offset: 0x18
	[JsonProperty("o")]
	internal 下业与丘三下上专丌 Offers; //Field offset: 0x20
	[JsonProperty("cs")]
	internal ClanStoreData ClanStoreData; //Field offset: 0x28
	[JsonProperty("tsp")]
	internal Dictionary<ClanStoreTab, List`1<StorePromotionSettings>> TabStorePromotions; //Field offset: 0x30
	[JsonProperty("rs")]
	internal Dictionary<String, Int32> ClanTimeRestrictions; //Field offset: 0x38

	public ClanCommonData() { }

}
