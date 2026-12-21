namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::PhotonDetectLimits (247), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丆不丐丑丐丁丈与丄
{
	public sealed class 万专丂丗不不丂与丗
	{
		[JsonProperty("per10s", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Per10Seconds; //Field offset: 0x10
		[JsonProperty("per60s", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Per60Seconds; //Field offset: 0x18
		[JsonProperty("perDay", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> PerDay; //Field offset: 0x20
		[JsonProperty("onLimit", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string OnLimit; //Field offset: 0x28

		public 万专丂丗不不丂与丗() { }

	}

	[JsonProperty("markCause", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string MarkCause; //Field offset: 0x10
	[JsonProperty("default")]
	internal 万专丂丗不不丂与丗 Default; //Field offset: 0x18
	[JsonProperty("causes")]
	internal Dictionary<String, 万专丂丗不不丂与丗> Causes; //Field offset: 0x20

	public 丆不丐丑丐丁丈与丄() { }

}
