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
	internal 丅丈丏业专丑丕业丙 likeType; //Field offset: 0x28

	[JsonConstructor]
	internal PlayerLike(string 丑丂专丑东七且丙上, string 丈丂丒丆丗下丕丟丒, long 世丙丑丛丗东下丏丆, 丅丈丏业专丑丕业丙 世丑丟万丝万丟丁不) { }

}
