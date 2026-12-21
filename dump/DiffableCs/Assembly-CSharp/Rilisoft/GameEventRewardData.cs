namespace Rilisoft;

public class GameEventRewardData
{
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("m")]
	internal 丅丐不丈丐下丒丝丈 GameMode; //Field offset: 0x10
	[JsonIgnore]
	private Nullable<Boolean> _isMiniGame; //Field offset: 0x14
	[JsonProperty(PropertyName = "Sc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	public int MinimumPoints; //Field offset: 0x18
	[JsonProperty(PropertyName = "rr", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	public Dictionary<Int32, Int32> RankRewards; //Field offset: 0x20
	[JsonProperty(PropertyName = "rri", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	public Dictionary<Int32, String> RankRewardItems; //Field offset: 0x28

	[JsonIgnore]
	public bool IsMiniGame
	{
		 get { } //Length: 201
		 set { } //Length: 91
	}

	public GameEventRewardData() { }

	public bool get_IsMiniGame() { }

	public void set_IsMiniGame(bool 丒丂丐丘丂三丅丐丕) { }

}
