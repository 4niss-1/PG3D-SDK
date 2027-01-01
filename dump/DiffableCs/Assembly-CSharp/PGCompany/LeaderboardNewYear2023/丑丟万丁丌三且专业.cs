namespace PGCompany.LeaderboardNewYear2023;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丑丟万丁丌三且专业
{
	[JsonProperty("f")]
	internal 丝且世丝丐业丏丂丟 placeFrom; //Field offset: 0x10
	[JsonProperty("t")]
	internal 丝且世丝丐业丏丂丟 placeTo; //Field offset: 0x18
	[CanBeNull]
	[JsonProperty("i")]
	internal List<丅万丟丂丆丙且一丂> itemParams; //Field offset: 0x20
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool allPlaces; //Field offset: 0x28
	[JsonProperty("w", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool winnerTeam; //Field offset: 0x29

	public 丑丟万丁丌三且专业() { }

}
