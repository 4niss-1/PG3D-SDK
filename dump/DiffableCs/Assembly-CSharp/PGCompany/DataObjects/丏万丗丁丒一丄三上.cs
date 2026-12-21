namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
public class 丏万丗丁丒一丄三上
{
	[JsonProperty("WeCo")]
	internal List<丅丂丈丄丆丟专丟万> weaponDpsByLevelDeltaCommon; //Field offset: 0x10
	[JsonProperty("WeRa")]
	internal List<丅丂丈丄丆丟专丟万> weaponDpsByLevelDeltaRare; //Field offset: 0x18
	[JsonProperty("WeEp")]
	internal List<丅丂丈丄丆丟专丟万> weaponDpsByLevelDeltaEpic; //Field offset: 0x20
	[JsonProperty("WeLe")]
	internal List<丅丂丈丄丆丟专丟万> weaponDpsByLevelDeltaLegendary; //Field offset: 0x28
	[JsonProperty("WeMy")]
	internal List<丅丂丈丄丆丟专丟万> weaponDpsByLevelDeltaMythic; //Field offset: 0x30
	[JsonProperty("EfCo")]
	internal List<丅丂丈丄丆丟专丟万> weaponArmoryEfficiencyByLevelDeltaCommon; //Field offset: 0x38
	[JsonProperty("EfRa")]
	internal List<丅丂丈丄丆丟专丟万> weaponArmoryEfficiencyByLevelDeltaRare; //Field offset: 0x40
	[JsonProperty("EfEp")]
	internal List<丅丂丈丄丆丟专丟万> weaponArmoryEfficiencyByLevelDeltaEpic; //Field offset: 0x48
	[JsonProperty("EfLe")]
	internal List<丅丂丈丄丆丟专丟万> weaponArmoryEfficiencyByLevelDeltaLegendary; //Field offset: 0x50
	[JsonProperty("EfMy")]
	internal List<丅丂丈丄丆丟专丟万> weaponArmoryEfficiencyByLevelDeltaMythic; //Field offset: 0x58
	[JsonProperty("PeDaRe")]
	internal List<丅丂丈丄丆丟专丟万> petDamageRegress; //Field offset: 0x60
	[JsonProperty("PeHpRe")]
	internal List<丅丂丈丄丆丟专丟万> petHpRegress; //Field offset: 0x68

	public 丏万丗丁丒一丄三上() { }

}
