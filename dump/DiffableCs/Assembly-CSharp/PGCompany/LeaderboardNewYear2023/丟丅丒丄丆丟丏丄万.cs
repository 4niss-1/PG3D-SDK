namespace PGCompany.LeaderboardNewYear2023;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丟丅丒丄丆丟丏丄万
{
	[JsonProperty("pl")]
	internal 丅丂丈丄丆丟专丟万 place; //Field offset: 0x10
	[JsonProperty("n")]
	internal string name; //Field offset: 0x18
	[JsonProperty("po")]
	internal 丅丂丈丄丆丟专丟万 points; //Field offset: 0x20
	[JsonProperty("id")]
	internal int pixelId; //Field offset: 0x28
	[JsonProperty("pt")]
	internal 丅丂丈丄丆丟专丟万 pointsTime; //Field offset: 0x2C
	[JsonProperty("max_po")]
	internal Nullable<丅丂丈丄丆丟专丟万> maxPoints; //Field offset: 0x34
	[JsonProperty("lg")]
	internal Nullable<Int32> league; //Field offset: 0x40
	[JsonProperty("fr")]
	internal Nullable<Int32> frame; //Field offset: 0x48
	[JsonProperty("dy")]
	internal Nullable<Int32> dynamics; //Field offset: 0x50
	[JsonProperty("nb")]
	internal Nullable<Boolean> newBattler; //Field offset: 0x58
	[JsonProperty("spl")]
	internal Nullable<Int32> serverPlace; //Field offset: 0x5C

	internal int 丆与万世丟丝丟丈丏
	{
		internal get { } //Length: 78
	}

	public 丟丅丒丄丆丟丏丄万() { }

	public 丟丅丒丄丆丟丏丄万(丟丅丒丄丆丟丏丄万 且丈丂下万专丆丅丅) { }

	internal Nullable<Int32> 一七世丕丌丆丐东丝() { }

	internal int 丂丕丄丛不丈丛与丑() { }

	[OnDeserialized]
	private void 三丏业丕一丂丈丌丐(StreamingContext 丅且下丛一丏世丗不) { }

}
