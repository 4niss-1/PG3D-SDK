//Type is in global namespace

public sealed class PlayerDeadController : MonoBehaviour
{
	internal class DeathTypeSettingsParam
	{
		public 世丆业三下丟一丙丈 deathType; //Field offset: 0x10
		public Color burnColor; //Field offset: 0x14

		public DeathTypeSettingsParam(世丆业三下丟一丙丈 丟丆丆丐丝丙万丑且, Color 专世丅世且三东丟丏, bool 丒业万下丕丆七万七 = true) { }

	}

	private float 丑不丛业不与三丂不; //Field offset: 0x20
	[SerializeField]
	private float maxliveTime; //Field offset: 0x24
	public bool isInUse; //Field offset: 0x28
	private Transform 丟丞世专上丆七丑丟; //Field offset: 0x30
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
	private bool 万丏丆下丕下丄丏丘; //Field offset: 0x92
	internal RoyaleAvatar 丕丆下万七丌丏丛且; //Field offset: 0x98
	public DeathTypeSettingsParam[] deathTypeSettings; //Field offset: 0xA0

	public PlayerDeadController() { }

	private void Awake() { }

	public void StartShow(Vector3 丈万一丗丕专丌丌丑, Vector3 丗三业丝不丐丐世丄, Vector3 丑丝丑丆丆业丌三丟, Quaternion 丗丈东丟七三丞丟且, int 丑丄丄世丏丘世丁专, bool 与丟世业三丘丘丄且, Texture 丘三下业丌丑七丌万, string 丕丘专丝万丟丂丐丟, RoyaleAvatar 不七不业丘丞业三丗 = null) { }

	private void Update() { }

	internal void 一丅丛丆丂东万业丕(bool 丒丂丐丘丂三丅丐丕, int 丙丒丕丕丙丝丅丗丛 = -1) { }

	private void 一丙丏丞下一丏丅丛(Vector3 丈万一丗丕专丌丌丑, Vector3 丗三业丝不丐丐世丄, Vector3 丑丝丑丆丆业丌三丟, Quaternion 丗丈东丟七三丞丟且, int 丑丄丄世丏丘世丁专, bool 与丟世业三丘丘丄且, Texture 丘三下业丌丑七丌万, string 丕丘专丝万丟丂丐丟, RoyaleAvatar 不七不业丘丞业三丗 = null) { }

	private void 丄丁一丒一丅业丝丒() { }

	private void 丌下东下与与丈丅丐(Vector3 丈万一丗丕专丌丌丑, Quaternion 丗丈东丟七三丞丟且, int 丑丄丄世丏丘世丁专, bool 与丟世业三丘丘丄且, Texture 丘三下业丌丑七丌万, RoyaleAvatar 不七不业丘丞业三丗 = null) { }

	internal Vector3 且丝丝丘丘丞丄丁上() { }

}
