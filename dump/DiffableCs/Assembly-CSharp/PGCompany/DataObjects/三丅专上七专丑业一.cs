namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::PersonalizedEvents (210), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::PersonalizedEventsForB (221), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 三丅专上七专丑业一
{
	internal class 丐一七丏七丆丆丕七
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x14
		[JsonProperty("sd")]
		internal DateTime StartDistributionDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDistributionDate; //Field offset: 0x28
		[JsonProperty(PropertyName = "ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x30
		[JsonProperty(PropertyName = "gi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int GroupId; //Field offset: 0x38

		public 丐一七丏七丆丆丕七() { }

	}

	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丐一七丏七丆丆丕七> Schedule; //Field offset: 0x10
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅上丙丂世丌丈丝七> Events; //Field offset: 0x18

	public 三丅专上七专丑业一() { }

}
