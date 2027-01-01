namespace PGCompany.DataObjects.Piggy;

[世丞下丛不且专三丕(ConfigId::PiggyOffers (110), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
public sealed class 万丞下丞且丙世丐丞
{
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
	[JsonProperty("st")]
	internal DateTime StartTime; //Field offset: 0x18
	[JsonProperty("et")]
	internal DateTime EndTime; //Field offset: 0x20
	[JsonProperty("lt")]
	internal 丝且世丝丐业丏丂丟 LifeTime; //Field offset: 0x28
	[JsonProperty("tr")]
	internal 丝且世丝丐业丏丂丟 TimeToRepeat; //Field offset: 0x30
	[JsonProperty("c")]
	internal 丝且世丝丐业丏丂丟 Cooldown; //Field offset: 0x38
	[JsonProperty("eb")]
	internal 丝且世丝丐业丏丂丟 EndBannerLvl; //Field offset: 0x40
	[JsonProperty("p")]
	internal 丝且世丝丐业丏丂丟 PointsPerMatch; //Field offset: 0x48
	[JsonProperty("ch")]
	internal List<丕丁三三业丐丕丄且> Cohorts; //Field offset: 0x50
	[JsonProperty("ls")]
	internal List<丅不丌丐丁丁丂丆丕> LevelSettings; //Field offset: 0x58
	[JsonProperty("ebd")]
	internal 丝且世丝丐业丏丂丟 EndBannerDuration; //Field offset: 0x60
	[JsonProperty("em")]
	internal 丂丈下丏丛丒专上丅 ExpiryMode; //Field offset: 0x68
	[JsonProperty("sl")]
	internal bool ShowOnLocation; //Field offset: 0x6C

	public 万丞下丞且丙世丐丞() { }

}
