namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::ShadowBan (215), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丁下丝丝丌丟与不丂
{
	public sealed class 丗丂丙丑丁专丗丐丘
	{
		[JsonProperty("i")]
		public string Event_ID; //Field offset: 0x10
		[JsonProperty("p")]
		public int Permanent; //Field offset: 0x18
		[JsonProperty("t")]
		public int Temporary; //Field offset: 0x1C

		public 丗丂丙丑丁专丗丐丘() { }

	}

	[JsonProperty("ps")]
	internal int PermanentTotalScore; //Field offset: 0x10
	[JsonProperty("ts")]
	internal int TemporaryTotalScore; //Field offset: 0x14
	[JsonProperty("td")]
	internal int TemporaryBanDuration; //Field offset: 0x18
	[JsonProperty("dfr")]
	internal int DelayFromReset; //Field offset: 0x1C
	[JsonProperty("e")]
	internal List<丗丂丙丑丁专丗丐丘> Events; //Field offset: 0x20
	[JsonProperty("ph_e")]
	internal List<丗丂丙丑丁专丗丐丘> PhotonEvents; //Field offset: 0x28

	public 丁下丝丝丌丟与不丂() { }

}
