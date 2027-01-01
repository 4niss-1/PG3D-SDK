//Type is in global namespace

public class DeadRagdollController : MonoBehaviour
{
	public enum 丂丏丌丆上上丈丄与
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

	private static string 丞丙丑不丆三丞丄丏; //Field offset: 0x0
	private static string 丒丑专丂丏丄上丂不; //Field offset: 0x8
	private static string 丕丌丄丌丗丅丆三丅; //Field offset: 0x10
	private static string 丒且丈七丕一且丞且; //Field offset: 0x18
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
	private bool 七丛下与丅世丞丆世; //Field offset: 0x98
	private Dictionary<Rigidbody, Transform> 丐丛不丈丅丈丒丒与; //Field offset: 0xA0
	[SerializeField]
	private Vector3[] _bonePositions; //Field offset: 0xA8
	[SerializeField]
	private Quaternion[] _boneRotation; //Field offset: 0xB0
	private Material 丑且丐丆丛与丙丙丙; //Field offset: 0xB8
	private float 丕丟世丗业丆专三一; //Field offset: 0xC0
	private float 丘丐下丛丌丞丗一丘; //Field offset: 0xC4
	private float 上丐丒丟且丐丟丄万; //Field offset: 0xC8
	private int 七东丝下丄丑丗三上; //Field offset: 0xCC
	private bool 丈不丐丈丟七丈世丑; //Field offset: 0xD0
	private bool 三丕一丙一丝专丈丄; //Field offset: 0xD1
	private bool 丟一丝三东与丕丑丞; //Field offset: 0xD2
	private Transform 丟丙上丌丞丞万丐东; //Field offset: 0xD8
	private float 一专丛三丈丏丟丝专; //Field offset: 0xE0
	public bool br; //Field offset: 0xE4

	private Dictionary<Rigidbody, Transform> 不丗丐七三丝东丁丐
	{
		 get { } //Length: 229
	}

	public Transform 丝专与丂丕丈丛不与
	{
		 get { } //Length: 8
	}

	private static DeadRagdollController() { }

	public DeadRagdollController() { }

	public Transform get_RootRigidBodyTransform() { }

	public void LoadBoneParams() { }

	public void StartAnim(Color 世三丝东业不丄丂丆, Texture 丞丆丂丙丏丘且丘丂, RoyaleAvatar 不丐与丏世丐丄一丟, 丂丏丌丆上上丈丄与 东丟业丌丙丑丂一丏, Vector3 丙东一丁丒下丈丈丒, Vector3 丌丐丐万七丑丒万东, float 丆丁三丕丑丏丟万且 = 400) { }

	public void UpdateRagdoll() { }

	private void 一东专丐东丗世丂丕(float 与丁七东丝丌丄上丗 = 1) { }

	private void 丂丁丅万丐下丑丒丁(Color 世三丝东业不丄丂丆, Texture 丁丂丆丕丂丞三丕业) { }

	private void 七万丒丈与丗丅不上() { }

	private void 七下丐且东专丒与丗(Color 世三丝东业不丄丂丆) { }

	private void 三一丒丕丏丆与丁万(bool 丟丑不丑业丘丂丏丅) { }

	private void 与不丂东东丒丛丁上() { }

	private void 且丆东三丌丙丁丌不() { }

	private void 且世丟丂上丏丞丑专(bool 丟丑不丑业丘丂丏丅) { }

	private Dictionary<Rigidbody, Transform> 丝业丂不丈丅丈丌丟() { }

}
