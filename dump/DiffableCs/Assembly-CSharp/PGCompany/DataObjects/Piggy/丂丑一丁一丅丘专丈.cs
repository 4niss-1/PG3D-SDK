namespace PGCompany.DataObjects.Piggy;

[与丆一丟丌丑丄三丕(ConfigId::PiggyOffers (110), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
public sealed class 丂丑一丁一丅丘专丈
{
	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
	[JsonProperty("st")]
	internal DateTime StartTime; //Field offset: 0x18
	[JsonProperty("et")]
	internal DateTime EndTime; //Field offset: 0x20
	[JsonProperty("lt")]
	internal 丅丂丈丄丆丟专丟万 LifeTime; //Field offset: 0x28
	[JsonProperty("tr")]
	internal 丅丂丈丄丆丟专丟万 TimeToRepeat; //Field offset: 0x30
	[JsonProperty("c")]
	internal 丅丂丈丄丆丟专丟万 Cooldown; //Field offset: 0x38
	[JsonProperty("eb")]
	internal 丅丂丈丄丆丟专丟万 EndBannerLvl; //Field offset: 0x40
	[JsonProperty("p")]
	internal 丅丂丈丄丆丟专丟万 PointsPerMatch; //Field offset: 0x48
	[JsonProperty("ch")]
	internal List<世一丌丝丝七丏专世> Cohorts; //Field offset: 0x50
	[JsonProperty("ls")]
	internal List<且丄丏专丙丛三丁业> LevelSettings; //Field offset: 0x58
	[JsonProperty("ebd")]
	internal 丅丂丈丄丆丟专丟万 EndBannerDuration; //Field offset: 0x60
	[JsonProperty("em")]
	internal 世一与三丅丘丅丅丁 ExpiryMode; //Field offset: 0x68
	[JsonProperty("sl")]
	internal bool ShowOnLocation; //Field offset: 0x6C

	public 丂丑一丁一丅丘专丈() { }

}
