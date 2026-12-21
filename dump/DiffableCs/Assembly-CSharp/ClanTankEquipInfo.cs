//Type is in global namespace

internal sealed class ClanTankEquipInfo
{
	[JsonProperty("p")]
	internal int placeId; //Field offset: 0x10
	[JsonProperty("i")]
	internal string itemSettingsId; //Field offset: 0x18
	[JsonProperty("sl")]
	internal int ServerLevel; //Field offset: 0x20

	internal ClanTankEquipInfo() { }

	internal ClanTankEquipInfo(int 丝东丗下丅丞丑丞下, string 七丞丂丗下丗一与一) { }

}
