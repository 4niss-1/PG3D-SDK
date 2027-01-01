namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::PixelLegends (144), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 丄丐下丗下不与世丆
{
	internal class 丁不丑丁世丗丙丐丁
	{
		[JsonProperty("mp")]
		internal string ModePresetName; //Field offset: 0x10
		[JsonProperty("sct")]
		internal double StartChoosingTime; //Field offset: 0x18
		[JsonProperty("it")]
		internal double ImmortalTime; //Field offset: 0x20
		[JsonProperty("rt")]
		internal double RespawnTime; //Field offset: 0x28
		[JsonProperty("ct")]
		internal double ChoosingTime; //Field offset: 0x30
		[JsonProperty("spt")]
		internal double SuicidePenaltyTime; //Field offset: 0x38
		[JsonProperty("mt")]
		internal double MatchTime; //Field offset: 0x40
		[JsonProperty("btcp")]
		internal string BlueTeamCharPresetID; //Field offset: 0x48
		[JsonProperty("rtcp")]
		internal string RedTeamCharPresetID; //Field offset: 0x50

		public 丁不丑丁世丗丙丐丁() { }

	}

	[JsonProperty("dn")]
	internal string DefaultLoadout; //Field offset: 0x10
	[JsonProperty("ml")]
	internal Dictionary<string, 丁不丑丁世丗丙丐丁> ModeLoadouts; //Field offset: 0x18
	[JsonProperty("cl")]
	internal Dictionary<string, 丏万丝专丅下丏业不> CharLoadouts; //Field offset: 0x20

	public 丄丐下丗下不与世丆() { }

}
