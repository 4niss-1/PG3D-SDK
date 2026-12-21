namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::PersonalizedEvents (210), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::PersonalizedEventsForB (221), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 不丁丏三丌丒丞丆丗
{
	public class 丂丂丈丅丑丆不丁丟
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x14
		[JsonProperty("sd")]
		internal DateTime StartDistributionDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDistributionDate; //Field offset: 0x28
		[JsonProperty(PropertyName = "ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x30
		[JsonProperty(PropertyName = "gi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int GroupId; //Field offset: 0x38

		public 丂丂丈丅丑丆不丁丟() { }

	}

	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丂丂丈丅丑丆不丁丟> Schedule; //Field offset: 0x10
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<上丟丄丂丄一丁丌丘> Events; //Field offset: 0x18

	public 不丁丏三丌丒丞丆丗() { }

}
