namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 丟丈丕与丅上丐七丌
{
	[JsonProperty("AT")]
	internal 丆一一丐丒丙丞丂丕 activeTime; //Field offset: 0x10
	[JsonProperty("C")]
	internal 丆一一丐丒丙丞丂丕 cooldown; //Field offset: 0x1C
	[JsonProperty("FCR")]
	internal 丆一一丐丒丙丞丂丕 flagCooldownReduction; //Field offset: 0x28
	[JsonProperty("D")]
	internal 丆一一丐丒丙丞丂丕 damage; //Field offset: 0x34
	[JsonProperty("SM")]
	internal 丆一一丐丒丙丞丂丕 speedModif; //Field offset: 0x40
	[JsonProperty("PP")]
	internal 丆一一丐丒丙丞丂丕 profitPercent; //Field offset: 0x4C
	[JsonProperty("CTW")]
	internal 丆一一丐丒丙丞丂丕 changeToWork; //Field offset: 0x58
	[JsonProperty("TD")]
	internal 丆一一丐丒丙丞丂丕 timeDelay; //Field offset: 0x64

	public 丟丈丕与丅上丐七丌() { }

}
