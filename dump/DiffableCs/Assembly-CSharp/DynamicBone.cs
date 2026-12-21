//Type is in global namespace

[AddComponentMenu("Dynamic Bone/Dynamic Bone")]
public class DynamicBone : MonoBehaviour
{
	internal enum 丁丕丂丏丕万下丙丐 : int
	{
		None = 0,
		X = 1,
		Y = 2,
		Z = 3,
	}

	private class 丌丝上且丐丐丏且丅
	{
		public Transform 丗三丝丁丛且丙专丗; //Field offset: 0x10
		public int 丏一丅一丆丟丂丅三; //Field offset: 0x18
		public int 一专丙丑丏丏丛且丄; //Field offset: 0x1C
		public float 专丐丌丗丈与丙与世; //Field offset: 0x20
		public float 东丏丌丘丙丙丄丐丙; //Field offset: 0x24
		public float 且七上丅丒世丄上丆; //Field offset: 0x28
		public float 专丙一且下丑世丕丝; //Field offset: 0x2C
		public float 七丂丅丗丆且丆丗三; //Field offset: 0x30
		public float 丂万丏丟且丘丑丝三; //Field offset: 0x34
		public float 丟丝与丕丏上一且业; //Field offset: 0x38
		public bool 丅丞丈丈专不丙丒丟; //Field offset: 0x3C
		public bool 丈丐丞七丕丒一丏丛; //Field offset: 0x3D
		public Vector3 业丅一丆且世丛丞上; //Field offset: 0x40
		public Vector3 丙且丐丆丝东丅丛丁; //Field offset: 0x4C
		public Vector3 丁丐丈与一一丛丕丄; //Field offset: 0x58
		public Vector3 丂丕丛丒丗丝三且三; //Field offset: 0x64
		public Quaternion 丂不三丆万丟丕与丄; //Field offset: 0x70
		public Vector3 丕丙业丗上三丒一东; //Field offset: 0x80
		public Vector3 且专上丁丆丕丘丄丄; //Field offset: 0x8C
		public Matrix4x4 丌丗万七与丝丈不七; //Field offset: 0x98

		public 丌丝上且丐丐丏且丅() { }

	}

	[CompilerGenerated]
	private sealed class 不丂一世专三万丟七
	{
		public Transform root; //Field offset: 0x10

		public 不丂一世专三万丟七() { }

		internal bool 丁七丘丐一丒丝丗丟(世专丘专专丈丒丌一 x) { }

	}

	private class 世专丘专专丈丒丌一
	{
		public Transform 丞万七丛丏丄丄一丅; //Field offset: 0x10
		public Vector3 丒丕上丌丁丒丏且丛; //Field offset: 0x18
		public Matrix4x4 下三丅丂丄丗丟丑丌; //Field offset: 0x24
		public float 丟万东丛世丁丐丒丆; //Field offset: 0x64
		public List<丌丝上且丐丐丏且丅> 丁下上丞上丞丌丁丈; //Field offset: 0x68
		public Vector3 丛丐丘丅丞丐上一一; //Field offset: 0x70

		public 世专丘专专丈丒丌一() { }

	}

	internal enum 丘与丏丛万丐丂世不 : int
	{
		Normal = 0,
		AnimatePhysics = 1,
		UnscaledTime = 2,
		Default = 3,
	}

	private static List<DynamicBone> 万丛丂丑不七丁丛丒; //Field offset: 0x0
	private static List<DynamicBone> 丞丒上丙丁与丙上丒; //Field offset: 0x8
	private static AutoResetEvent 丈丝丟三丗不丈丛丟; //Field offset: 0x10
	private static int 丕世丘丕业丝丙一丝; //Field offset: 0x18
	private static Semaphore 丞丘丒丄万丌丈丟万; //Field offset: 0x20
	private static int 世丑丌丝丑且丈丈上; //Field offset: 0x28
	private static int 丌东专万不丕丕丟万; //Field offset: 0x2C
	private static int 不丈丄丙不丘丌万丏; //Field offset: 0x30
	[Tooltip("The roots of the transform hierarchy to apply physics.")]
	public Transform m_Root; //Field offset: 0x20
	public List<Transform> m_Roots; //Field offset: 0x28
	[Tooltip("Internal physics simulation rate.")]
	public float m_UpdateRate; //Field offset: 0x30
	public 丘与丏丛万丐丂世不 m_UpdateMode; //Field offset: 0x34
	[Range(0, 1)]
	[Tooltip("How much the bones slowed down.")]
	public float m_Damping; //Field offset: 0x38
	public AnimationCurve m_DampingDistrib; //Field offset: 0x40
	[Range(0, 1)]
	[Tooltip("How much the force applied to return each bone to original orientation.")]
	public float m_Elasticity; //Field offset: 0x48
	public AnimationCurve m_ElasticityDistrib; //Field offset: 0x50
	[Range(0, 1)]
	[Tooltip("How much bone's original orientation are preserved.")]
	public float m_Stiffness; //Field offset: 0x58
	public AnimationCurve m_StiffnessDistrib; //Field offset: 0x60
	[Range(0, 1)]
	[Tooltip("How much character's position change is ignored in physics simulation.")]
	public float m_Inert; //Field offset: 0x68
	public AnimationCurve m_InertDistrib; //Field offset: 0x70
	[Tooltip("How much the bones slowed down when collide.")]
	public float m_Friction; //Field offset: 0x78
	public AnimationCurve m_FrictionDistrib; //Field offset: 0x80
	[Tooltip("Each bone can be a sphere to collide with colliders. Radius describe sphere's size.")]
	public float m_Radius; //Field offset: 0x88
	public AnimationCurve m_RadiusDistrib; //Field offset: 0x90
	[Tooltip("If End Length is not zero, an extra bone is generated at the end of transform hierarchy.")]
	public float m_EndLength; //Field offset: 0x98
	[Tooltip("If End Offset is not zero, an extra bone is generated at the end of transform hierarchy.")]
	public Vector3 m_EndOffset; //Field offset: 0x9C
	[Tooltip("The force apply to bones. Partial force apply to character's initial pose is cancelled out.")]
	public Vector3 m_Gravity; //Field offset: 0xA8
	[Tooltip("The force apply to bones.")]
	public Vector3 m_Force; //Field offset: 0xB4
	[Range(0, 1)]
	[Tooltip("Control how physics blends with existing animation.")]
	public float m_BlendWeight; //Field offset: 0xC0
	[Tooltip("Collider objects interact with the bones.")]
	public List<DynamicBoneColliderBase> m_Colliders; //Field offset: 0xC8
	[Tooltip("Bones exclude from physics simulation.")]
	public List<Transform> m_Exclusions; //Field offset: 0xD0
	[Tooltip("Constrain bones to move on specified plane.")]
	public 丁丕丂丏丕万下丙丐 m_FreezeAxis; //Field offset: 0xD8
	[Tooltip("Disable physics simulation automatically if character is far from camera or player.")]
	public bool m_DistantDisable; //Field offset: 0xDC
	public Transform m_ReferenceObject; //Field offset: 0xE0
	public float m_DistanceToObject; //Field offset: 0xE8
	[HideInInspector]
	public bool m_Multithread; //Field offset: 0xEC
	private Vector3 一丂七丒丒下丐丞与; //Field offset: 0xF0
	private Vector3 七丗丅上丛丂三万丈; //Field offset: 0xFC
	private float 东上丑丒丈丑丆丐三; //Field offset: 0x108
	private float 丄丟丒丝东丐丝丐世; //Field offset: 0x10C
	private float 丈三丆丁丂丞丑丟专; //Field offset: 0x110
	private bool 丑丅丂丌三业不丏丁; //Field offset: 0x114
	private int 下丆丁下七丏丐丗万; //Field offset: 0x118
	private List<世专丘专专丈丒丌一> 七丒丁丛业一丙上业; //Field offset: 0x120
	private float 丘万丗丂一世且丛业; //Field offset: 0x128
	private List<DynamicBoneColliderBase> 丕丒且世与三丛万丄; //Field offset: 0x130
	private bool 一万丏丟丗丌丟与丙; //Field offset: 0x138

	private static DynamicBone() { }

	public DynamicBone() { }

	private void FixedUpdate() { }

	public float GetWeight() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnDrawGizmosSelected() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void SetupParticles() { }

	public void SetWeight(float 业且丙丕三三下丛丑) { }

	private void Start() { }

	private void Update() { }

	public void UpdateParameters() { }

	private static void 一世丘丒丈丄丘丘丙(DynamicBone 丈丏丅丞东丕丝东七) { }

	private void 一东丁东丈丝世丗丆(世专丘专专丈丒丌一 丕七丄专专丗不丅丕) { }

	private void 丁不且丄上丗不七丟(世专丘专专丈丒丌一 丕七丄专专丗不丅丕, Transform 丈不丝下丈与业丏丒, int 丗专东一世世与丛七, float 丛丛东丆丁世丗丄业) { }

	private void 丂丌丞万丗丌东丗丆() { }

	private static void 丅丑丁世丑不丟丌丗() { }

	private static void 丆世丒丈丒丒丙业丆() { }

	private static Vector3 万丘丒下与丞丌丐丆(Vector3 丐世一丞专丆丑专丈, Vector3 丄下丆丝丛万丞丂东) { }

	private static void 下丙东下丛东世丛世() { }

	private void 丌丁丅丛丑业丟专丛() { }

	private void 丌丁丅丛丑业丟专丛(世专丘专专丈丒丌一 丕七丄专专丗不丅丕) { }

	private bool 不丛专丐丌丙丗东丒() { }

	private void 丏世不丄丘万丒丕丘(世专丘专专丈丒丌一 丕七丄专专丗不丅丕) { }

	private void 丏丝下丆下三万丅丒(float 三丅丙丆下丐丙丗丆) { }

	private void 丏丝下丆下三万丅丒(世专丘专专丈丒丌一 丕七丄专专丗不丅丕, float 三丅丙丆下丐丙丗丆) { }

	private void 丑不且下丒七丐东丙() { }

	private void 丒不下与丄丗丁丆丞(世专丘专专丈丒丌一 丕七丄专专丗不丅丕) { }

	private void 丒不下与丄丗丁丆丞() { }

	private void 丗万丝丆丌丗丈丏丕() { }

	private void 丗丘丐丞丒专丝与丂(世专丘专专丈丒丌一 丕七丄专专丗不丅丕) { }

	private void 丗丘丐丞丒专丝与丂() { }

	private static DynamicBone 且丏丛丞三三世丈丐() { }

	private void 丘丗丗丕丁丗东不三() { }

	private bool 丙东上三丂与丁丅丏() { }

	private void 丛丙丝丂丑下三丄丏() { }

	private void 丛丙丝丂丑下三丄丏(世专丘专专丈丒丌一 丕七丄专专丗不丅丕, Vector3 下丈丏丙丑丕丙业一, Vector3 丕丁丝丑万丗丗上不, Vector3 丞丂丛一业丅下丏上, bool 丏丕不丝丆世丗东丂, bool 一万丂丅七丂丐七丝, bool 东丁东丙丅丄丞业丄) { }

	private void 东与丟丂上丑丛丂丗(世专丘专专丈丒丌一 丕七丄专专丗不丅丕, float 三丅丙丆下丐丙丗丆, int 丆丒万丐丘丗与丆丗) { }

	private void 东与丟丂上丑丛丂丗(float 三丅丙丆下丐丙丗丆, int 丆丒万丐丘丗与丆丗) { }

	private static void 丝丐世丁丅三三丌丈(DynamicBone 丈丏丅丞东丕丝东七) { }

	private void 丞三专万七丁丘丅丝() { }

	private void 丞业世丁丗丗丟万丂(Transform 丘与与丌丕一丙丂且) { }

}
