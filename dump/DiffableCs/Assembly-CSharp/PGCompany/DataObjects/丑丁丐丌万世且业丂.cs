namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::Tournaments_2026 (263), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丑丁丐丌万世且业丂
{
	internal sealed class 丌丐丘业丏丞一丒丏
	{
		[JsonProperty("StartingLeagueHardRule")]
		internal bool StartingLeagueHardRule; //Field offset: 0x10

		public 丌丐丘业丏丞一丒丏() { }

	}

	internal sealed class 丒丆业丄丐东丕不东
	{
		[JsonProperty("Id")]
		internal string Id; //Field offset: 0x10
		[JsonProperty("MinValue")]
		internal float MinValue; //Field offset: 0x18
		[JsonProperty("MaxValue")]
		internal Nullable<float> MaxValue; //Field offset: 0x1C

		public 丒丆业丄丐东丕不东() { }

	}

	internal sealed class 世丈丐丁不丏一丈丘
	{
		[JsonProperty("CarryOverOverpoints")]
		internal bool CarryOverOverpoints; //Field offset: 0x10

		public 世丈丐丁不丏一丈丘() { }

	}

	internal sealed class 丟不丈且万丒丒丂丅
	{
		[JsonProperty("MaxPlayers")]
		internal int MaxPlayers; //Field offset: 0x10
		[JsonProperty("KDExpansionSteps")]
		internal int KDExpansionSteps; //Field offset: 0x14
		[JsonProperty("TimezoneEnabled")]
		internal bool TimezoneEnabled; //Field offset: 0x18

		public 丟不丈且万丒丒丂丅() { }

	}

	[JsonProperty("General")]
	internal 丟不丈且万丒丒丂丅 General; //Field offset: 0x10
	[JsonProperty("Reset")]
	internal 世丈丐丁不丏一丈丘 Reset; //Field offset: 0x18
	[JsonProperty("Matching")]
	internal 丌丐丘业丏丞一丒丏 Matching; //Field offset: 0x20
	[JsonProperty("KDRanges")]
	internal List<丒丆业丄丐东丕不东> KDRanges; //Field offset: 0x28

	public 丑丁丐丌万世且业丂() { }

}
