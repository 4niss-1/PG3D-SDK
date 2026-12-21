namespace Rilisoft;

[与丆一丟丌丑丄三丕(ConfigId::GameEvents (2), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class GameEventsDataContainer
{
	[JsonProperty("events")]
	internal List<GameEventData> Events; //Field offset: 0x10
	[JsonProperty("chance_data")]
	internal GameEventDropChanceData DropChanceData; //Field offset: 0x18

	public GameEventsDataContainer() { }

}
