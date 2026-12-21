namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::PlantTheBomb (129), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 且丟万丒东丟世丛上
{
	public class 丞一丙丂业下丂丒丂
	{
		[JsonProperty("rt")]
		internal double roundTime; //Field offset: 0x10
		[JsonProperty("rwl")]
		internal int roundWinLimit; //Field offset: 0x18
		[JsonProperty("pat")]
		internal bool plantingAllTeams; //Field offset: 0x1C
		[JsonProperty("orl")]
		internal bool oneRoundOneLife; //Field offset: 0x1D
		[JsonProperty("prd")]
		internal double plantTeamRespawnDelay; //Field offset: 0x20
		[JsonProperty("drd")]
		internal double disposalTeamRespawnDelay; //Field offset: 0x28
		[JsonProperty("be")]
		internal double bombExplosionTimer; //Field offset: 0x30
		[JsonProperty("bp")]
		internal double bombPlantingTime; //Field offset: 0x38
		[JsonProperty("bd")]
		internal double bombDisposalTime; //Field offset: 0x40
		[JsonProperty("rd")]
		internal double resultsDelay; //Field offset: 0x48
		[JsonProperty("sd")]
		internal double showMessageDelay; //Field offset: 0x50

		public 丞一丙丂业下丂丒丂() { }

	}

	[JsonProperty("dn")]
	internal string defaultLoadout; //Field offset: 0x10
	[JsonProperty("l")]
	internal Dictionary<String, 丞一丙丂业下丂丒丂> loadouts; //Field offset: 0x18

	public 且丟万丒东丟世丛上() { }

}
