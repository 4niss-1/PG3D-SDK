namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 万丘丑丂七丛丙三丗
{
	[JsonProperty("CC")]
	internal List<丝且世丝丐业丏丂丟> coinsCommon; //Field offset: 0x10
	[JsonProperty("RC")]
	internal List<丝且世丝丐业丏丂丟> coinsRare; //Field offset: 0x18
	[JsonProperty("EC")]
	internal List<丝且世丝丐业丏丂丟> coinsEpic; //Field offset: 0x20
	[JsonProperty("LC")]
	internal List<丝且世丝丐业丏丂丟> coinsLegendary; //Field offset: 0x28
	[JsonProperty("MC")]
	internal List<丝且世丝丐业丏丂丟> coinsMythic; //Field offset: 0x30
	[JsonProperty("CG")]
	internal List<丝且世丝丐业丏丂丟> gemsCommon; //Field offset: 0x38
	[JsonProperty("RG")]
	internal List<丝且世丝丐业丏丂丟> gemsRare; //Field offset: 0x40
	[JsonProperty("EG")]
	internal List<丝且世丝丐业丏丂丟> gemsEpic; //Field offset: 0x48
	[JsonProperty("LG")]
	internal List<丝且世丝丐业丏丂丟> gemsLegendary; //Field offset: 0x50
	[JsonProperty("MG")]
	internal List<丝且世丝丐业丏丂丟> gemsMythic; //Field offset: 0x58
	[JsonProperty("TE")]
	internal List<string> upgradeRarityToEpic; //Field offset: 0x60
	[JsonProperty("TL")]
	internal List<string> upgradeRarityToLegendary; //Field offset: 0x68
	[JsonProperty("TM")]
	internal List<string> upgradeRarityToMythic; //Field offset: 0x70

	public 万丘丑丂七丛丙三丗() { }

}
