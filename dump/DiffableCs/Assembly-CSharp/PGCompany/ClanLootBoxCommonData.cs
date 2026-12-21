namespace PGCompany;

internal class ClanLootBoxCommonData
{
	[JsonProperty("lootboxes")]
	internal List<ClanLootBoxData> LootBoxes; //Field offset: 0x10
	[JsonProperty("promotions")]
	internal List<StorePromotionSettings> Promotions; //Field offset: 0x18
	[JsonProperty("o")]
	internal List<下业与丘三下上专丌> Offers; //Field offset: 0x20

	public ClanLootBoxCommonData() { }

}
