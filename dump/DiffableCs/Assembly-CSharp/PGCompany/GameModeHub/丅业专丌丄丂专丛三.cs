namespace PGCompany.GameModeHub;

internal class 丅业专丌丄丂专丛三
{
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty("fdr")]
	internal 丅万丟丂丆丙且一丂 FreeDailyReward; //Field offset: 0x10
	[JsonProperty("drt")]
	internal TimeSpan DailyRefreshTime; //Field offset: 0x50
	[JsonProperty("dra")]
	internal string CategoryDailyRewardUnlockByAttr; //Field offset: 0x58

	public 丅业专丌丄丂专丛三() { }

}
