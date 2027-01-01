namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::ShadowBan (215), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丄万一东丏七丏丕丌
{
	internal sealed class 下七且丒三七丛丂丏
	{
		[JsonProperty("i")]
		public string Event_ID; //Field offset: 0x10
		[JsonProperty("p")]
		public int Permanent; //Field offset: 0x18
		[JsonProperty("t")]
		public int Temporary; //Field offset: 0x1C

		public 下七且丒三七丛丂丏() { }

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
	internal List<下七且丒三七丛丂丏> Events; //Field offset: 0x20
	[JsonProperty("ph_e")]
	internal List<下七且丒三七丛丂丏> PhotonEvents; //Field offset: 0x28

	public 丄万一东丏七丏丕丌() { }

}
