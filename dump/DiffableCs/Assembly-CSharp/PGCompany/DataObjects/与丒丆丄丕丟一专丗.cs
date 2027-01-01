namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::LocalNotification (118), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::LocalNotificationForB (228), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
public sealed class 与丒丆丄丕丟一专丗
{
	[JsonProperty("cid")]
	internal 丝且世丝丐业丏丂丟 CountInDay; //Field offset: 0x10
	[JsonProperty("fs")]
	internal bool ShowFirstSystem; //Field offset: 0x18
	[JsonProperty("as")]
	internal bool ShowAllSystem; //Field offset: 0x19
	[JsonProperty("p")]
	internal List<上专丐一下丘丏且专> localNotificationParameters; //Field offset: 0x20
	[JsonProperty("lts")]
	internal 七丈丕丐且七世上丑 LongTermNotificationSettings; //Field offset: 0x28

	public 与丒丆丄丕丟一专丗() { }

}
