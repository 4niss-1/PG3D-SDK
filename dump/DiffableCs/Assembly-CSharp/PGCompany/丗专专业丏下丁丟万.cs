namespace PGCompany;

[JsonConverter(typeof(StringEnumConverter))]
internal enum 丗专专业丏下丁丟万 : int
{
	None = 0,
	WeaponDetails = 1,
	Modules = 2,
	Fort = 3,
	Tank = 4,
	Gadget = 5,
}
