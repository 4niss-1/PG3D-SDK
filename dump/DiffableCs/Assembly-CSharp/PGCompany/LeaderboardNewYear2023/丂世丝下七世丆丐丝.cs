namespace PGCompany.LeaderboardNewYear2023;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丂世丝下七世丆丐丝
{
	[JsonProperty("pl")]
	internal 丝且世丝丐业丏丂丟 place; //Field offset: 0x10
	[JsonProperty("n")]
	internal string name; //Field offset: 0x18
	[JsonProperty("po")]
	internal 丝且世丝丐业丏丂丟 points; //Field offset: 0x20
	[JsonProperty("id")]
	internal int pixelId; //Field offset: 0x28
	[JsonProperty("pt")]
	internal 丝且世丝丐业丏丂丟 pointsTime; //Field offset: 0x2C
	[JsonProperty("max_po")]
	internal Nullable<丝且世丝丐业丏丂丟> maxPoints; //Field offset: 0x34
	[JsonProperty("lg")]
	internal Nullable<int> league; //Field offset: 0x40
	[JsonProperty("fr")]
	internal Nullable<int> frame; //Field offset: 0x48
	[JsonProperty("dy")]
	internal Nullable<int> dynamics; //Field offset: 0x50
	[JsonProperty("nb")]
	internal Nullable<bool> newBattler; //Field offset: 0x58
	[JsonProperty("spl")]
	internal Nullable<int> serverPlace; //Field offset: 0x5C

	internal int 与丐丑一丅丙丕丛丑
	{
		 get { } //Length: 78
	}

	public 丂世丝下七世丆丐丝() { }

	public 丂世丝下七世丆丐丝(丂世丝下七世丆丐丝 丘丂三丕与丛东一业) { }

	internal Nullable<int> 专丏丒丙丄万不丁丒() { }

	[OnDeserialized]
	private void 丗丒专与业丗丒丟万(StreamingContext 丒专丐不丌丄丙丆丂) { }

	internal int 丕丐丏一上三东万丅() { }

}
