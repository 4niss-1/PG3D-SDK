namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
public class 上丆丏丕东丝丈丑业
{
	[JsonProperty("WeCo")]
	internal List<丝且世丝丐业丏丂丟> weaponDpsByLevelDeltaCommon; //Field offset: 0x10
	[JsonProperty("WeRa")]
	internal List<丝且世丝丐业丏丂丟> weaponDpsByLevelDeltaRare; //Field offset: 0x18
	[JsonProperty("WeEp")]
	internal List<丝且世丝丐业丏丂丟> weaponDpsByLevelDeltaEpic; //Field offset: 0x20
	[JsonProperty("WeLe")]
	internal List<丝且世丝丐业丏丂丟> weaponDpsByLevelDeltaLegendary; //Field offset: 0x28
	[JsonProperty("WeMy")]
	internal List<丝且世丝丐业丏丂丟> weaponDpsByLevelDeltaMythic; //Field offset: 0x30
	[JsonProperty("EfCo")]
	internal List<丝且世丝丐业丏丂丟> weaponArmoryEfficiencyByLevelDeltaCommon; //Field offset: 0x38
	[JsonProperty("EfRa")]
	internal List<丝且世丝丐业丏丂丟> weaponArmoryEfficiencyByLevelDeltaRare; //Field offset: 0x40
	[JsonProperty("EfEp")]
	internal List<丝且世丝丐业丏丂丟> weaponArmoryEfficiencyByLevelDeltaEpic; //Field offset: 0x48
	[JsonProperty("EfLe")]
	internal List<丝且世丝丐业丏丂丟> weaponArmoryEfficiencyByLevelDeltaLegendary; //Field offset: 0x50
	[JsonProperty("EfMy")]
	internal List<丝且世丝丐业丏丂丟> weaponArmoryEfficiencyByLevelDeltaMythic; //Field offset: 0x58
	[JsonProperty("PeDaRe")]
	internal List<丝且世丝丐业丏丂丟> petDamageRegress; //Field offset: 0x60
	[JsonProperty("PeHpRe")]
	internal List<丝且世丝丐业丏丂丟> petHpRegress; //Field offset: 0x68

	public 上丆丏丕东丝丈丑业() { }

}
