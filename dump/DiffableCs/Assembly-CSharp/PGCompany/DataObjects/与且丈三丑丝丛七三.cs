namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 与且丈三丑丝丛七三
{
	[JsonProperty("CC")]
	internal List<丅丂丈丄丆丟专丟万> coinsCommon; //Field offset: 0x10
	[JsonProperty("RC")]
	internal List<丅丂丈丄丆丟专丟万> coinsRare; //Field offset: 0x18
	[JsonProperty("EC")]
	internal List<丅丂丈丄丆丟专丟万> coinsEpic; //Field offset: 0x20
	[JsonProperty("LC")]
	internal List<丅丂丈丄丆丟专丟万> coinsLegendary; //Field offset: 0x28
	[JsonProperty("MC")]
	internal List<丅丂丈丄丆丟专丟万> coinsMythic; //Field offset: 0x30
	[JsonProperty("CG")]
	internal List<丅丂丈丄丆丟专丟万> gemsCommon; //Field offset: 0x38
	[JsonProperty("RG")]
	internal List<丅丂丈丄丆丟专丟万> gemsRare; //Field offset: 0x40
	[JsonProperty("EG")]
	internal List<丅丂丈丄丆丟专丟万> gemsEpic; //Field offset: 0x48
	[JsonProperty("LG")]
	internal List<丅丂丈丄丆丟专丟万> gemsLegendary; //Field offset: 0x50
	[JsonProperty("MG")]
	internal List<丅丂丈丄丆丟专丟万> gemsMythic; //Field offset: 0x58
	[JsonProperty("TE")]
	internal List<String> upgradeRarityToEpic; //Field offset: 0x60
	[JsonProperty("TL")]
	internal List<String> upgradeRarityToLegendary; //Field offset: 0x68
	[JsonProperty("TM")]
	internal List<String> upgradeRarityToMythic; //Field offset: 0x70

	public 与且丈三丑丝丛七三() { }

}
