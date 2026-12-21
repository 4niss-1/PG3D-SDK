namespace PGCompany.LeaderboardNewYear2023;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丛丁与丟世丁世丂丕
{
	[JsonProperty("f")]
	internal 丅丂丈丄丆丟专丟万 placeFrom; //Field offset: 0x10
	[JsonProperty("t")]
	internal 丅丂丈丄丆丟专丟万 placeTo; //Field offset: 0x18
	[CanBeNull]
	[JsonProperty("i")]
	internal List<七丗丛丁丗与三不万> itemParams; //Field offset: 0x20
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool allPlaces; //Field offset: 0x28
	[JsonProperty("w", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool winnerTeam; //Field offset: 0x29

	public 丛丁与丟世丁世丂丕() { }

}
