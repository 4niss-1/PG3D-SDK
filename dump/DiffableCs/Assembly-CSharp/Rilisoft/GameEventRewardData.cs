namespace Rilisoft;

public class GameEventRewardData
{
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("m")]
	internal 三丌业丏专七丘三丕 GameMode; //Field offset: 0x10
	[JsonIgnore]
	private Nullable<bool> _isMiniGame; //Field offset: 0x14
	[JsonProperty(PropertyName = "Sc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	public int MinimumPoints; //Field offset: 0x18
	[JsonProperty(PropertyName = "rr", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	public Dictionary<int, int> RankRewards; //Field offset: 0x20
	[JsonProperty(PropertyName = "rri", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	public Dictionary<int, string> RankRewardItems; //Field offset: 0x28

	[JsonIgnore]
	public bool IsMiniGame
	{
		 get { } //Length: 201
		 set { } //Length: 91
	}

	public GameEventRewardData() { }

	public bool get_IsMiniGame() { }

	public void set_IsMiniGame(bool 丁丗世下七丒丑丏丒) { }

}
