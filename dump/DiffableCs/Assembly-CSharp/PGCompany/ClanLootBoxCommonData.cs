namespace PGCompany;

internal class ClanLootBoxCommonData
{
	[JsonProperty("lootboxes")]
	internal List<ClanLootBoxData> LootBoxes; //Field offset: 0x10
	[JsonProperty("promotions")]
	internal List<StorePromotionSettings> Promotions; //Field offset: 0x18
	[JsonProperty("o")]
	internal List<丘与丝丞丄专丐与丁> Offers; //Field offset: 0x20

	public ClanLootBoxCommonData() { }

}
