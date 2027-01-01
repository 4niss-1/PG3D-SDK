namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 丏丈丐丞丙丗丝七丆
{
	[JsonProperty("EfficiencyConfig")]
	internal 上丆丏丕东丝丈丑业 weaponEfficiency; //Field offset: 0x10
	[JsonProperty("GadgetEfficiencyConfig")]
	internal 丛丑上与丐丂专丅与 gadgetEfficiency; //Field offset: 0x18
	[JsonProperty("ArmorEfficiencyConfig")]
	internal 下万上丒丐丘丄丑丄 armorEfficiency; //Field offset: 0x20
	[JsonProperty("WeaponPrices")]
	internal 万丘丑丂七丛丙三丗 weaponBuyPrices; //Field offset: 0x28
	[JsonProperty("WeaponUpgradePrices")]
	internal 万丘丑丂七丛丙三丗 weaponUpgradePrices; //Field offset: 0x30
	[JsonProperty("GadgetPrices")]
	internal 万丘丑丂七丛丙三丗 gadgetBuyPrices; //Field offset: 0x38
	[JsonProperty("GadgetUpgradePrices")]
	internal 万丘丑丂七丛丙三丗 gadgetUpgradePrices; //Field offset: 0x40
	[JsonProperty("ArmorPrices")]
	internal 万丘丑丂七丛丙三丗 armorBuyPrices; //Field offset: 0x48
	[JsonProperty("ArmorUpgradePrices")]
	internal 万丘丑丂七丛丙三丗 armorUpgradePrices; //Field offset: 0x50
	[JsonProperty("WeaponAbilities")]
	internal Dictionary<string, 丝丒丘丆丟丄丕上专> weaponAbilities; //Field offset: 0x58

	public 丏丈丐丞丙丗丝七丆() { }

}
