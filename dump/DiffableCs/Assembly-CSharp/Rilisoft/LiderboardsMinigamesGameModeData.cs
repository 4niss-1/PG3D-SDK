namespace Rilisoft;

internal class LiderboardsMinigamesGameModeData
{
	[JsonProperty("bp", NullValueHandling = NullValueHandling::Ignore (1))]
	public List<LeaderboardsMiniGameDataRow> BestPlayers; //Field offset: 0x10
	[JsonProperty("f", NullValueHandling = NullValueHandling::Ignore (1))]
	public List<LeaderboardsMiniGameDataRow> Friends; //Field offset: 0x18
	[JsonProperty("g", NullValueHandling = NullValueHandling::Ignore (1))]
	public 丅丐不丈丐下丒丝丈 GameMode; //Field offset: 0x20

	public LiderboardsMinigamesGameModeData() { }

}
