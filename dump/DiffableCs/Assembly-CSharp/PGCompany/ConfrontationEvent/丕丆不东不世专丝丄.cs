namespace PGCompany.ConfrontationEvent;

[与丆一丟丌丑丄三丕(ConfigId::ConfrontationEvent (171), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丕丆不东不世专丝丄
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
	internal List<世丌丘丌万丁丕丄丄> ProgressPoints; //Field offset: 0x58
	[JsonProperty("nn")]
	internal List<String> Nicknames; //Field offset: 0x60

	public 丕丆不东不世专丝丄() { }

}
