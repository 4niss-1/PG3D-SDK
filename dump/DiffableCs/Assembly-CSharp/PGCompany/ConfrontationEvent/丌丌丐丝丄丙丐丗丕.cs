namespace PGCompany.ConfrontationEvent;

[世丞下丛不且专三丕(ConfigId::ConfrontationEvent (171), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丌丌丐丝丄丙丐丗丕
{
	[JsonProperty("e")]
	internal bool FeatureIsEnable; //Field offset: 0x10
	[JsonProperty("l")]
	internal int LevelOpen; //Field offset: 0x14
	[JsonProperty("s")]
	internal int SeasonId; //Field offset: 0x18
	[JsonProperty("isd")]
	internal DateTime InfoStageDate; //Field offset: 0x20
	[JsonProperty("sd")]
	internal DateTime StartDate; //Field offset: 0x28
	[JsonProperty("ed")]
	internal DateTime EndDate; //Field offset: 0x30
	[JsonProperty("psd")]
	internal DateTime ProgressStartDate; //Field offset: 0x38
	[JsonProperty("ped")]
	internal DateTime ProgressEndDate; //Field offset: 0x40
	[JsonProperty("d")]
	internal DateTime PopUpProgressEnd; //Field offset: 0x48
	[JsonProperty("tfp")]
	internal int TeamFightPoints; //Field offset: 0x50
	[JsonProperty("pfb")]
	internal int PointsFullBar; //Field offset: 0x54
	[JsonProperty("ppd")]
	internal List<丙丅丌丑世一丕丗业> ProgressPoints; //Field offset: 0x58
	[JsonProperty("nn")]
	internal List<string> Nicknames; //Field offset: 0x60

	public 丌丌丐丝丄丙丐丗丕() { }

}
