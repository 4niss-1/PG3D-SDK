//Type is in global namespace

public sealed class PlayerDeadController : MonoBehaviour
{
	public class DeathTypeSettingsParam
	{
		public 丈且丙丄下世丄世七 deathType; //Field offset: 0x10
		public Color burnColor; //Field offset: 0x14

		public DeathTypeSettingsParam(丈且丙丄下世丄世七 丝下专丂下与丛东丏, Color 世丈与丂丙丟丁丆专, bool 七专上丆丟丁丅丝且 = true) { }

	}

	private float 世世丐丌丄丞三丟丘; //Field offset: 0x20
	[SerializeField]
	private float maxliveTime; //Field offset: 0x24
	public bool isInUse; //Field offset: 0x28
	private Transform 与且七丒上下丂丁七; //Field offset: 0x30
	public GameObject playerDeadGameObject; //Field offset: 0x38
	public GameObject playerDeadExplosionGameObject; //Field offset: 0x40
	public GameObject playerDeadCartoonGameObject; //Field offset: 0x48
	public GameObject playerDeadHypnoGameObject; //Field offset: 0x50
	public DeadRagdollController deadRagdoll; //Field offset: 0x58
	public DeadRagdollController deadExplosionRagdoll; //Field offset: 0x60
	public DeadRagdollController deadCartoonRagdoll; //Field offset: 0x68
	public DeadRagdollController deadHypnoRagdoll; //Field offset: 0x70
	public GameObject[] playerDeads; //Field offset: 0x78
	public DeadEnergyController deadEnergyController; //Field offset: 0x80
	public DeadExplosionController deadExplosionController; //Field offset: 0x88
	public bool isLow; //Field offset: 0x90
	public bool isImposter; //Field offset: 0x91
	private bool 丟一丝三东与丕丑丞; //Field offset: 0x92
	internal RoyaleAvatar 三丏丞丑丒丝专业丟; //Field offset: 0x98
	public DeathTypeSettingsParam[] deathTypeSettings; //Field offset: 0xA0

	public PlayerDeadController() { }

	private void Awake() { }

	public void StartShow(Vector3 一一丛与丝丝丅丞丏, Vector3 丂专专丘丗丕专丘丁, Vector3 丌丐丐万七丑丒万东, Quaternion 不专且丕三丏丏丟专, int 丕不丆丈丐丑丗不丑, bool 万丐万丌上且丑与东, Texture 且与丆丕丑世丕七专, string 东与丑三丅丘业世东, RoyaleAvatar 世丏且丛丄丈万万丁 = null) { }

	private void Update() { }

	private void 七万丒丈与丗丅不上() { }

	private void 丈丆下世丁与丞丑三(Vector3 一一丛与丝丝丅丞丏, Quaternion 不专且丕三丏丏丟专, int 丕不丆丈丐丑丗不丑, bool 万丐万丌上且丑与东, Texture 且与丆丕丑世丕七专, RoyaleAvatar 世丏且丛丄丈万万丁 = null) { }

	internal void 丑丞七丑丂与丌万丞(bool 丁丗世下七丒丑丏丒, int 丆业东丄丈下不丝丅 = -1) { }

	internal Vector3 丘丐丙丅丝不丗丑丐() { }

	private void 丘丟丏专丈且丝丞丟(Vector3 一一丛与丝丝丅丞丏, Vector3 丂专专丘丗丕专丘丁, Vector3 丌丐丐万七丑丒万东, Quaternion 不专且丕三丏丏丟专, int 丕不丆丈丐丑丗不丑, bool 万丐万丌上且丑与东, Texture 且与丆丕丑世丕七专, string 东与丑三丅丘业世东, RoyaleAvatar 世丏且丛丄丈万万丁 = null) { }

}
