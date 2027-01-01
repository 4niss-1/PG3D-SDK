namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::ReportSystem (208), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 世丗丌丟三业丗丝丅
{
	internal sealed class 下世专丈丞丟万丂下
	{
		[JsonProperty("t")]
		public string Type; //Field offset: 0x10
		[JsonProperty("s")]
		public int Score; //Field offset: 0x18

		public 下世专丈丞丟万丂下() { }

	}

	internal sealed class 专不世丌丘丏不丄丑
	{
		[JsonProperty("t")]
		public string Type; //Field offset: 0x10
		[JsonProperty("h")]
		public string KeyHeader; //Field offset: 0x18
		[JsonProperty("d")]
		public string KeyDescription; //Field offset: 0x20

		public 专不世丌丘丏不丄丑() { }

	}

	[JsonProperty("c")]
	internal List<下世专丈丞丟万丂下> CheatSettings; //Field offset: 0x10
	[JsonProperty("b")]
	internal List<下世专丈丞丟万丂下> InappropriateActSettings; //Field offset: 0x18
	[JsonProperty("l")]
	internal List<专不世丌丘丏不丄丑> Localizations; //Field offset: 0x20
	[JsonProperty("mrd")]
	internal int MaxReportPerDay; //Field offset: 0x28

	public 世丗丌丟三业丗丝丅() { }

}
