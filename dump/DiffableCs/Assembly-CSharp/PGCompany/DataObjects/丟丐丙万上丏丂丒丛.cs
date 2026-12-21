namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::PumpkinHunting (190), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 丟丐丙万上丏丂丒丛
{
	public class 上东丕丁丛业丄东丕
	{
		[JsonProperty("e")]
		internal bool isEnable; //Field offset: 0x10
		[JsonProperty("s")]
		internal DateTime startDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime endDate; //Field offset: 0x20
		[JsonProperty("pe")]
		internal DateTime popupEnd; //Field offset: 0x28
		[JsonProperty("lr")]
		internal DateTime lastTimeRewardDate; //Field offset: 0x30
		[JsonProperty("pr")]
		internal string participationRewards; //Field offset: 0x38
		[JsonProperty("br")]
		internal string bonusRerollPrice; //Field offset: 0x40
		[JsonProperty("li")]
		internal int leaderboardIntervalSeconds; //Field offset: 0x48

		public 上东丕丁丛业丄东丕() { }

	}

	[JsonProperty("s")]
	internal int startMatchDelay; //Field offset: 0x10
	[JsonProperty("m")]
	internal int matchTime; //Field offset: 0x14
	[JsonProperty("a")]
	internal int autoRespawnTimer; //Field offset: 0x18
	[JsonProperty("v")]
	internal int pumpkinsForVictory; //Field offset: 0x1C
	[JsonProperty("l")]
	internal int pumpkinLimit; //Field offset: 0x20
	[JsonProperty("lt")]
	internal int pumpkinLifetime; //Field offset: 0x24
	[JsonProperty("md")]
	internal 上东丕丁丛业丄东丕 modeData; //Field offset: 0x28

	public 丟丐丙万上丏丂丒丛() { }

}
