namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 三丝丐丄丞下丑丅世
{
	[JsonProperty("EfficiencyConfig")]
	internal 丏万丗丁丒一丄三上 weaponEfficiency; //Field offset: 0x10
	[JsonProperty("GadgetEfficiencyConfig")]
	internal 丏丕世七且业丏丞丌 gadgetEfficiency; //Field offset: 0x18
	[JsonProperty("ArmorEfficiencyConfig")]
	internal 上丆丄丞丈丌七丄丛 armorEfficiency; //Field offset: 0x20
	[JsonProperty("WeaponPrices")]
	internal 与且丈三丑丝丛七三 weaponBuyPrices; //Field offset: 0x28
	[JsonProperty("WeaponUpgradePrices")]
	internal 与且丈三丑丝丛七三 weaponUpgradePrices; //Field offset: 0x30
	[JsonProperty("GadgetPrices")]
	internal 与且丈三丑丝丛七三 gadgetBuyPrices; //Field offset: 0x38
	[JsonProperty("GadgetUpgradePrices")]
	internal 与且丈三丑丝丛七三 gadgetUpgradePrices; //Field offset: 0x40
	[JsonProperty("ArmorPrices")]
	internal 与且丈三丑丝丛七三 armorBuyPrices; //Field offset: 0x48
	[JsonProperty("ArmorUpgradePrices")]
	internal 与且丈三丑丝丛七三 armorUpgradePrices; //Field offset: 0x50
	[JsonProperty("WeaponAbilities")]
	internal Dictionary<String, 丟丈丕与丅上丐七丌> weaponAbilities; //Field offset: 0x58

	public 三丝丐丄丞下丑丅世() { }

}
