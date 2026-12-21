//Type is in global namespace

public sealed class PortalForPlayerController : MonoBehaviour
{
	public PortalForPlayerController myDublicatePortal; //Field offset: 0x20
	[Header("Выключить автоматичесую телепортацию")]
	public bool teleportByAction; //Field offset: 0x28
	[Header("Выключить стандартный звук телепорта")]
	public bool disableDefaultSound; //Field offset: 0x29
	[Header("Из Assets/Resources/TeleportEffects/")]
	public string teleportEffectName; //Field offset: 0x30
	public float howLongEffectIsEnabled; //Field offset: 0x38
	private Transform 东丆丁丄不丗丒上丌; //Field offset: 0x40

	public PortalForPlayerController() { }

	private void OnTriggerEnter(Collider 丑丙与与万不世丈三) { }

	private void OnTriggerExit(Collider 丑丙与与万不世丈三) { }

	private void Start() { }

	public void Teleport() { }

}
