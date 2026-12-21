//Type is in global namespace

public class DeadRagdollController : MonoBehaviour
{
	internal enum 三世世丅东专丌丛世 : int
	{
		none = 0,
		burn = 1,
		laser = 2,
		normal = 3,
		melt = 4,
		stone = 5,
		blackGunk = 6,
		cartoon = 7,
		meltRed = 8,
		hypno = 9,
		pixelStorm = 10,
	}

	private static string 专世丁且丙业东丄东; //Field offset: 0x0
	private static string 丏三万东丟丏丒丈丏; //Field offset: 0x8
	private static string 丐丁丕丘丁东丁丂丄; //Field offset: 0x10
	private static string 丁世丑专丌丙丈丕丝; //Field offset: 0x18
	[SerializeField]
	private float impulseMultiplier; //Field offset: 0x20
	[SerializeField]
	private float stoneImpulseMultiplier; //Field offset: 0x24
	[SerializeField]
	private float WaitTimeBeforeDissolve; //Field offset: 0x28
	[SerializeField]
	private float WaitTimeBeforeStone; //Field offset: 0x2C
	[SerializeField]
	private float DissolveTime; //Field offset: 0x30
	[SerializeField]
	private SkinnedMeshRenderer SkinnedRenderer; //Field offset: 0x38
	[SerializeField]
	private Rigidbody RootRigidbody; //Field offset: 0x40
	[SerializeField]
	private Rigidbody[] Rigidbodies; //Field offset: 0x48
	[SerializeField]
	private Rigidbody[] RigidbodiesForStone; //Field offset: 0x50
	[SerializeField]
	private Texture ExplosionDeadTexture; //Field offset: 0x58
	[SerializeField]
	private Texture StoneDeadTexture; //Field offset: 0x60
	[SerializeField]
	private Texture BlackGunkDeadTexture; //Field offset: 0x68
	[SerializeField]
	private Texture DissolveTex; //Field offset: 0x70
	[SerializeField]
	private Texture MeltTex; //Field offset: 0x78
	[SerializeField]
	private ParticleSystem Particles; //Field offset: 0x80
	[SerializeField]
	private ParticleSystem meltRedParticles; //Field offset: 0x88
	[SerializeField]
	private ParticleSystem meltSoulsParticles; //Field offset: 0x90
	private bool 丛丌东丘丝丟专丛丛; //Field offset: 0x98
	private Dictionary<Rigidbody, Transform> 丏世万丕丆丕一丕丟; //Field offset: 0xA0
	[SerializeField]
	private Vector3[] _bonePositions; //Field offset: 0xA8
	[SerializeField]
	private Quaternion[] _boneRotation; //Field offset: 0xB0
	private Material 下丁下丕不丗七与丅; //Field offset: 0xB8
	private float 丑丕丐丅七下丝专丞; //Field offset: 0xC0
	private float 上丟丏丁丆丒东三丈; //Field offset: 0xC4
	private float 丙丘丄下一下丞丐丂; //Field offset: 0xC8
	private int 且丂丌业丙丄丅业一; //Field offset: 0xCC
	private bool 业丘丑业丌丞业丟丁; //Field offset: 0xD0
	private bool 丌丅世丐丈世丑丗丘; //Field offset: 0xD1
	private bool 万丏丆下丕下丄丏丘; //Field offset: 0xD2
	private Transform 且三丙丅一丒丕丏丁; //Field offset: 0xD8
	private float 丆丐丕且丞万丌丝三; //Field offset: 0xE0
	public bool br; //Field offset: 0xE4

	private Dictionary<Rigidbody, Transform> 上丏世丙东丛下不丙
	{
		private get { } //Length: 229
	}

	public Transform 丞世东不一不下丒三
	{
		 get { } //Length: 8
	}

	private static DeadRagdollController() { }

	public DeadRagdollController() { }

	public Transform get_RootRigidBodyTransform() { }

	public void LoadBoneParams() { }

	public void StartAnim(Color 丅世一一丂专且世丏, Texture 且不丟丆丁下丄七东, RoyaleAvatar 东丝丒万丂丂专丏世, 三世世丅东专丌丛世 丁丟丁不丈世七丐丛, Vector3 丒丌丏丄丏丐业丙丂, Vector3 丑丝丑丆丆业丌三丟, float 上世丐丞丄专丒丈丅 = 400) { }

	public void UpdateRagdoll() { }

	private Dictionary<Rigidbody, Transform> 丂世不三丙丄丘丟丝() { }

	private void 丄丁一丒一丅业丝丒() { }

	private void 丈丏丅丆丑丐丝专丒() { }

	private void 下丈一丅丘丌与丝丈() { }

	private void 丌东丝丈丌丙丏丐丆(Color 丅世一一丂专且世丏, Texture 丐丄丗丝业丑丛丛丅) { }

	private void 专专专丂丒丆世丐三(bool 且业与丙丘三东丐丐) { }

	private void 丕丁丝三丂丏丌世业(bool 且业与丙丘三东丐丐) { }

	private void 业丂丕丂丅丅丛丘丌(Color 丅世一一丂专且世丏) { }

	private void 丞万丑丏上丙丌下不(float 丄丐万七丘与不丝丙 = 1) { }

}
