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
	private Color 丘业丁丄丅丏丏不三; //Field offset: 0x5C
	private Color 东丒丐丆专丌不丌东; //Field offset: 0x6C
	private Color 丞世丐丏三与丂与丌; //Field offset: 0x7C
	internal float 七丁三丆世不东七丂; //Field offset: 0x8C

	public PlayerCheckpoint() { }

	private void Awake() { }

	private void OnTriggerEnter(Collider 丈丒丘丒且且东一业) { }

	private void OnTriggerExit(Collider 丈丒丘丒且且东一业) { }

	public void SetCheckpointSaved(bool 丛丞丈丗丄丈丞丒丄, bool 三丈东丕丑不业丄业) { }

}
