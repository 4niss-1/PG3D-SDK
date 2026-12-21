//Type is in global namespace

public class PlayerCheckpoint : MonoBehaviour
{
	public PlayerCheckpoint back; //Field offset: 0x20
	public PlayerCheckpoint next; //Field offset: 0x28
	public bool isSavingCheckpoint; //Field offset: 0x30
	public GameObject checkPointRespawnPoint; //Field offset: 0x38
	public PlayerSpawnPoint spawnPoint; //Field offset: 0x40
	public GameObject canSaveParticle; //Field offset: 0x48
	public GameObject savedParticle; //Field offset: 0x50
	[HideInInspector]
	public bool savedInCheckpoint; //Field offset: 0x58
	public bool startPoint; //Field offset: 0x59
	public bool autoSave; //Field offset: 0x5A
	private Color 丑丄丌丝丂万丗不与; //Field offset: 0x5C
	private Color 丈业下丁丛丛丟七世; //Field offset: 0x6C
	private Color 丑下丝丛万丑丕上丙; //Field offset: 0x7C
	internal float 一丘丄一丆三丛丝丏; //Field offset: 0x8C

	public PlayerCheckpoint() { }

	private void Awake() { }

	private void OnTriggerEnter(Collider 业丈丈一丌丌丘三丑) { }

	private void OnTriggerExit(Collider 业丈丈一丌丌丘三丑) { }

	public void SetCheckpointSaved(bool 七不丝一丟丟丗专世, bool 丕与丝不丞上七丒丕) { }

}
