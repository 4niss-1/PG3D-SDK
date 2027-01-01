namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::GameModeNotifications (178), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丘丞丛丟丄丑与丏丝
{
	internal class 专丛丞业上不丞丅一
	{
		[JsonProperty("p")]
		internal string Place; //Field offset: 0x10
		[JsonProperty("k")]
		internal string LabelKey; //Field offset: 0x18
		[JsonProperty("e")]
		internal bool IsEnabled; //Field offset: 0x20
		[JsonProperty("c")]
		internal int Cooldown; //Field offset: 0x24

		public 专丛丞业上不丞丅一() { }

	}

	[JsonProperty("s")]
	internal List<专丛丞业上不丞丅一> PlaceSettings; //Field offset: 0x10

	public 丘丞丛丟丄丑与丏丝() { }

}
