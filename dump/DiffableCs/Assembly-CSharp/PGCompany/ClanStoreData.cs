namespace PGCompany;

internal class ClanStoreData
{
	[JsonProperty("krs")]
	internal List<String> KitRefreshSchedule; //Field offset: 0x10
	[JsonProperty(PropertyName = "krp", ItemConverterType = typeof(三丈丕下丗丗丝丆不))]
	internal List<七丗丛丁丗与三不万> KitRefreshPrices; //Field offset: 0x18
	[JsonProperty("grs")]
	internal List<String> GiftRefreshSchedule; //Field offset: 0x20
	[JsonProperty(PropertyName = "grp", ItemConverterType = typeof(三丈丕下丗丗丝丆不))]
	internal List<七丗丛丁丗与三不万> GiftRefreshPrices; //Field offset: 0x28
	[JsonConverter(typeof(三上丆丌丙三丙丛万))]
	[JsonProperty("rch")]
	internal 丅丂丈丄丆丟专丟万 RetentionChestRefreshInterval; //Field offset: 0x30
	[JsonProperty("ge")]
	internal bool CanGiveGadget; //Field offset: 0x38

	public ClanStoreData() { }

	internal List<String> 丂丄丗丐丐丂丁丑丂(ClanStoreTab 丅丁丐丘丕上丌丞丌) { }

	internal List<七丗丛丁丗与三不万> 丂丒下丕丈丝丙丗丘(ClanStoreTab 丅丁丐丘丕上丌丞丌) { }

	internal 不且丛丈丝一丞丛三 丑三与丕丟丆丏丅万(ClanStoreTab 丅丁丐丘丕上丌丞丌) { }

	internal 不且丛丈丝一丞丛三 东丘丌丘与三丒世丌(ClanStoreTab 丅丁丐丘丕上丌丞丌) { }

}
