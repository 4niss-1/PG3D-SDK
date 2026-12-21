namespace PGCompany.Sources.Scripts;

internal sealed class WatchForMobAndSpawn : MonoBehaviour
{
	[SerializeField]
	private float timeSpawnMobSec; //Field offset: 0x20
	[SerializeField]
	private bool spawnOnEnable; //Field offset: 0x24
	[Header("ID желаемого моба (должен быть указан в CampaignSettings)")]
	[SerializeField]
	private string _preferredMobId; //Field offset: 0x28
	private float 丈丑丟丛不丁上丙丏; //Field offset: 0x30
	private GameObject 七丘丄丈丏专丝专丘; //Field offset: 0x38

	public WatchForMobAndSpawn() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private void Start() { }

	private void Update() { }

	[CompilerGenerated]
	private bool 丂三丛丑丆下丄丗丟(string 且三业与丅一丐丒丝) { }

	private void 上丆丗丐丘丝丙世丙() { }

	private void 丑丞丛业一丒丁丐丑() { }

	private void 丝丝万丕上下且丑世() { }

}
