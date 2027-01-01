namespace PGCompany.HealthMetrics;

[世丞下丛不且专三丕(ConfigId::HealthMetrics (229), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 丞且世丕万三丗万东
{
	[JsonProperty("t")]
	internal bool MetricsEnabled; //Field offset: 0x10
	[JsonProperty("sc")]
	internal bool SendToCrashlytics; //Field offset: 0x11
	[JsonProperty("s")]
	internal int StartLevel; //Field offset: 0x14
	[JsonProperty("m")]
	internal int MaxLevel; //Field offset: 0x18
	[JsonProperty("p")]
	internal float PercentOfUsersToGetMetrics; //Field offset: 0x1C
	[JsonProperty("c")]
	internal bool CollectAllUsersButSampleSend; //Field offset: 0x20
	[JsonProperty("f")]
	internal bool ForceSendBadMatches; //Field offset: 0x21
	[JsonProperty("bf")]
	internal int BadFpsP95Low; //Field offset: 0x24
	[JsonProperty("bp")]
	internal int BadPingP95; //Field offset: 0x28
	[JsonProperty("bl")]
	internal int BadLongFrames100ms; //Field offset: 0x2C
	[JsonProperty("bd")]
	internal int BadDisconnectEvents; //Field offset: 0x30
	[JsonProperty("salt")]
	internal string SamplingSalt; //Field offset: 0x38
	[JsonProperty("seg")]
	internal Dictionary<string, 丐七丌丘丂丝一丈专> Segments; //Field offset: 0x40
	[JsonProperty("force_bad")]
	internal Nullable<bool> ForceBad; //Field offset: 0x48
	[JsonProperty("max_events")]
	internal int MaxEventsPerSession; //Field offset: 0x4C
	[JsonProperty("sc_pm")]
	internal Nullable<int> CrashlyticsPermille; //Field offset: 0x50
	[JsonProperty("ms_slow")]
	internal Nullable<int> SlowWaitMs; //Field offset: 0x58

	public 丞且世丕万三丗万东() { }

}
