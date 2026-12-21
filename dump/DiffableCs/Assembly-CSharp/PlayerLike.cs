//Type is in global namespace

internal class PlayerLike
{
	[JsonProperty("pId")]
	internal string playerId; //Field offset: 0x10
	[JsonProperty("pName")]
	internal string playerName; //Field offset: 0x18
	[JsonProperty("timeToDel")]
	internal long timeToDelete; //Field offset: 0x20
	[JsonProperty("lType")]
	internal 丁丄丆丙丑下上丈三 likeType; //Field offset: 0x28

	[JsonConstructor]
	internal PlayerLike(string 丂丏丏丄丈丙丙且丆, string 三与丑世丄丆丑专丈, long 不丌丙下七万丏丌丗, 丁丄丆丙丑下上丈三 上丞丞丞丙三丂一丘) { }

}
