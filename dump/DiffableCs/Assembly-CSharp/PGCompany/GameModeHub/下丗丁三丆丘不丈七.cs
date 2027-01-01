namespace PGCompany.GameModeHub;

[世丞下丛不且专三丕(ConfigId::GameModeHub (124), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 下丗丁三丆丘不丈七
{
	[JsonProperty("c")]
	internal List<丑丕丈丛万丑世万上> Categories; //Field offset: 0x10
	[JsonProperty("m")]
	internal List<世丘丐丛丁丈专与丝> Modes; //Field offset: 0x18
	[JsonProperty("cs")]
	internal 丅业专丌丄丂专丛三 CommonSettings; //Field offset: 0x20
	[JsonProperty("nnm")]
	internal Dictionary<string, List<string>> NotNewMaps; //Field offset: 0x28
	[JsonProperty("gm")]
	internal List<丄丐丅丁丙丕丙丏万> GameModeSettings; //Field offset: 0x30
	[JsonProperty("fb")]
	internal Dictionary<三丌业丏专七丘三丕, List<string>> FastBattleSettings; //Field offset: 0x38

	public 下丗丁三丆丘不丈七() { }

}
