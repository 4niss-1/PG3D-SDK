namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
[世丞下丛不且专三丕(ConfigId::LootBoxesProviderUniversal (157), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丂且且丌七一业且丌
{
	[JsonProperty("rd")]
	internal List<七丝丘丟东业丁丟丞> LootBoxRateDatas; //Field offset: 0x10
	[JsonProperty("id")]
	internal List<丟七丄丈业世丗七丅> LootBoxItemDatas; //Field offset: 0x18
	[JsonProperty("af")]
	internal List<三丄下丛丕且丏丅万> LootBoxAttrFilter; //Field offset: 0x20
	[JsonProperty("am")]
	internal List<丅东丗丐七上丛三业> LootBoxAttrModifier; //Field offset: 0x28

	public 丂且且丌七一业且丌() { }

}
