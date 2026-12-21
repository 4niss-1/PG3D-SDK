namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::LobbySeasonsSchedule (189), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 世三丅万与一丒丙下
{
	public sealed class 丂丂丈丅丑丆不丁丟
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x18
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x28

		public 丂丂丈丅丑丆不丁丟() { }

	}

	[JsonProperty("s")]
	internal List<丂丂丈丅丑丆不丁丟> Schedule; //Field offset: 0x10

	public 世三丅万与一丒丙下() { }

}
