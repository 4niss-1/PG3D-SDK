namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::PhotonDetectLimits (247), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丕专业丗东丒专丑一
{
	internal sealed class 丁丗丂专丂丝丙丏下
	{
		[JsonProperty("per10s", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> Per10Seconds; //Field offset: 0x10
		[JsonProperty("per60s", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> Per60Seconds; //Field offset: 0x18
		[JsonProperty("perDay", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> PerDay; //Field offset: 0x20
		[JsonProperty("onLimit", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string OnLimit; //Field offset: 0x28

		public 丁丗丂专丂丝丙丏下() { }

	}

	[JsonProperty("markCause", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string MarkCause; //Field offset: 0x10
	[JsonProperty("default")]
	internal 丁丗丂专丂丝丙丏下 Default; //Field offset: 0x18
	[JsonProperty("causes")]
	internal Dictionary<string, 丁丗丂专丂丝丙丏下> Causes; //Field offset: 0x20

	public 丕专业丗东丒专丑一() { }

}
