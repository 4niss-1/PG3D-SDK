namespace Rilisoft;

[世丞下丛不且专三丕(ConfigId::GameEvents (2), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class GameEventsDataContainer
{
	[JsonProperty("events")]
	internal List<GameEventData> Events; //Field offset: 0x10
	[JsonProperty("chance_data")]
	internal GameEventDropChanceData DropChanceData; //Field offset: 0x18

	public GameEventsDataContainer() { }

}
