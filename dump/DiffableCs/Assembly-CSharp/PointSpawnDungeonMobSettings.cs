//Type is in global namespace

internal class PointSpawnDungeonMobSettings : DungeonSpawnSettings
{
	public string nameMob; //Field offset: 0x20
	public List<BoxCollider> patrolListArea; //Field offset: 0x28
	public List<BoxCollider> chaseListArea; //Field offset: 0x30
	public 与丅丌丒东丆丂丏丂 typeComplexyty; //Field offset: 0x38
	public 丟丌七丒万丈三下丕 typeSpawnDungeonTask; //Field offset: 0x3C
	public bool checkWeight; //Field offset: 0x40

	public PointSpawnDungeonMobSettings() { }

}
