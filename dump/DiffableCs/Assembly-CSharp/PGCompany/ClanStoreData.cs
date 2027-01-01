namespace PGCompany;

internal class ClanStoreData
{
	[JsonProperty("krs")]
	internal List<string> KitRefreshSchedule; //Field offset: 0x10
	[JsonProperty(PropertyName = "krp", ItemConverterType = typeof(丌丆丄万不丅三一七))]
	internal List<丅万丟丂丆丙且一丂> KitRefreshPrices; //Field offset: 0x18
	[JsonProperty("grs")]
	internal List<string> GiftRefreshSchedule; //Field offset: 0x20
	[JsonProperty(PropertyName = "grp", ItemConverterType = typeof(丌丆丄万不丅三一七))]
	internal List<丅万丟丂丆丙且一丂> GiftRefreshPrices; //Field offset: 0x28
	[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
	[JsonProperty("rch")]
	internal 丝且世丝丐业丏丂丟 RetentionChestRefreshInterval; //Field offset: 0x30
	[JsonProperty("ge")]
	internal bool CanGiveGadget; //Field offset: 0x38

	public ClanStoreData() { }

	internal List<丅万丟丂丆丙且一丂> 丈三丙丄丅丒上不下(ClanStoreTab 三丝丛丛业万丅丐丁) { }

	internal List<string> 丐丞专七丈丒万三上(ClanStoreTab 三丝丛丛业万丅丐丁) { }

	internal 丕丐三丒丞下上丗一 丑丘一万丁东不世丘(ClanStoreTab 三丝丛丛业万丅丐丁) { }

	internal 丕丐三丒丞下上丗一 世丏一丒丗专丅丄丅(ClanStoreTab 三丝丛丛业万丅丐丁) { }

}
