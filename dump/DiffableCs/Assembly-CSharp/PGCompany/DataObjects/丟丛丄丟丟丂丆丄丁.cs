namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::LocalNotificationForB (228), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::LocalNotification (118), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
public sealed class 丟丛丄丟丟丂丆丄丁
{
	[JsonProperty("cid")]
	internal 丅丂丈丄丆丟专丟万 CountInDay; //Field offset: 0x10
	[JsonProperty("fs")]
	internal bool ShowFirstSystem; //Field offset: 0x18
	[JsonProperty("as")]
	internal bool ShowAllSystem; //Field offset: 0x19
	[JsonProperty("p")]
	internal List<业专丁丌丕丒三丏丗> localNotificationParameters; //Field offset: 0x20
	[JsonProperty("lts")]
	internal 东与业丂丈丏上丑丕 LongTermNotificationSettings; //Field offset: 0x28

	public 丟丛丄丟丟丂丆丄丁() { }

}
