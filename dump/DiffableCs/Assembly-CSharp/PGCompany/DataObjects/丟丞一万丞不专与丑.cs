namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::Mutation (134), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 丟丞一万丞不专与丑
{
	internal class 丏丐丑丕万业丝丙丅
	{
		[JsonProperty("mp")]
		internal string ModePresetName; //Field offset: 0x10
		[JsonProperty("mst")]
		internal double MutationStartTime; //Field offset: 0x18
		[JsonProperty("msq")]
		internal int MutantStartQuantity; //Field offset: 0x20
		[JsonProperty("mit")]
		internal double MutantImmortalTime; //Field offset: 0x28
		[JsonProperty("rt")]
		internal double RespawnTime; //Field offset: 0x30
		[JsonProperty("ct")]
		internal double ChoosingTime; //Field offset: 0x38
		[JsonProperty("spt")]
		internal double SuicidePenaltyTime; //Field offset: 0x40
		[JsonProperty("mt")]
		internal double MatchTime; //Field offset: 0x48
		[JsonProperty("cp")]
		internal string CharPresetID; //Field offset: 0x50

		public 丏丐丑丕万业丝丙丅() { }

	}

	[JsonProperty("dn")]
	internal string DefaultLoadout; //Field offset: 0x10
	[JsonProperty("ml")]
	internal Dictionary<string, 丏丐丑丕万业丝丙丅> ModeLoadouts; //Field offset: 0x18
	[JsonProperty("cl")]
	internal Dictionary<string, 丏万丝专丅下丏业不> CharLoadouts; //Field offset: 0x20

	public 丟丞一万丞不专与丑() { }

}
