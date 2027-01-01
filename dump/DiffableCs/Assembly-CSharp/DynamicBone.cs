//Type is in global namespace

[AddComponentMenu("Dynamic Bone/Dynamic Bone")]
public class DynamicBone : MonoBehaviour
{
	public enum 丁万且不丟专丛丒丆
	{
		None = 0,
		X = 1,
		Y = 2,
		Z = 3,
	}

	private class 丌丕丈丐专东丛七且
	{
		public Transform 丅一丌丈丗丙丛三丒; //Field offset: 0x10
		public int 世丑世东丘专万丈下; //Field offset: 0x18
		public int 丙丐万丕丈与丝下丅; //Field offset: 0x1C
		public float 丌三丁丁且丅七丕专; //Field offset: 0x20
		public float 业丐东三丙丌丗丗下; //Field offset: 0x24
		public float 业丌丞丐业与丑丁丄; //Field offset: 0x28
		public float 丆丘丅与丆与丘不丂; //Field offset: 0x2C
		public float 丁七丕且丂丟下万丕; //Field offset: 0x30
		public float 丌丂丛与丂丐丁业下; //Field offset: 0x34
		public float 专下一丒丏世丗东与; //Field offset: 0x38
		public bool 丁专专丈不丕业上三; //Field offset: 0x3C
		public bool 与上丝三丂丏且丄下; //Field offset: 0x3D
		public Vector3 丟丄且丟丑专七丏专; //Field offset: 0x40
		public Vector3 七一一丏世丟丙丂丆; //Field offset: 0x4C
		public Vector3 丒丐业东丅且上丗丈; //Field offset: 0x58
		public Vector3 与丅丐丑万丞丘丄丝; //Field offset: 0x64
		public Quaternion 丆丌丐丄丕丗东且东; //Field offset: 0x70
		public Vector3 业且业东丝丆丂丁丙; //Field offset: 0x80
		public Vector3 不丞丄东丅丆丁丒丏; //Field offset: 0x8C
		public Matrix4x4 丘丁丟七丝丌世丁丛; //Field offset: 0x98

		public 丌丕丈丐专东丛七且() { }

	}

	private class 专一丗丏丁世世万丕
	{
		public Transform 丟七丙东且丈丙且丝; //Field offset: 0x10
		public Vector3 丑与丗丅与丈丟与三; //Field offset: 0x18
		public Matrix4x4 丑丐丝丈丑丛下专七; //Field offset: 0x24
		public float 业不丒丐业三丈丏丈; //Field offset: 0x64
		public List<丌丕丈丐专东丛七且> 丛不丌不丛一七三丌; //Field offset: 0x68
		public Vector3 丏丕丙三丆丅丟丁丆; //Field offset: 0x70

		public 专一丗丏丁世世万丕() { }

	}

	[CompilerGenerated]
	private sealed class 业丝不业丑三丈丟丁
	{
		public Transform root; //Field offset: 0x10

		public 业丝不业丑三丈丟丁() { }

		internal bool 丐丌丅丆一丆业与丟(专一丗丏丁世世万丕 x) { }

	}

	public enum 丛丈专丅丗丄且丕不
	{
		Normal = 0,
		AnimatePhysics = 1,
		UnscaledTime = 2,
		Default = 3,
	}

	private static List<DynamicBone> 丟丙丐丞丘丆丆丞丄; //Field offset: 0x0
	private static List<DynamicBone> 丑丌丘与丞丞丙上丞; //Field offset: 0x8
	private static AutoResetEvent 丞丈万万丈丈下不丕; //Field offset: 0x10
	private static int 丌万与丂七丝丟丞业; //Field offset: 0x18
	private static Semaphore 下上丟丁业不丕丘丕; //Field offset: 0x20
	private static int 丌万万业丗丁上丆丆; //Field offset: 0x28
	private static int 丂丄丌专丐丆丈丟丂; //Field offset: 0x2C
	private static int 且一东丝一七专业丐; //Field offset: 0x30
	[Tooltip("The roots of the transform hierarchy to apply physics.")]
	public Transform m_Root; //Field offset: 0x20
	public List<Transform> m_Roots; //Field offset: 0x28
	[Tooltip("Internal physics simulation rate.")]
	public float m_UpdateRate; //Field offset: 0x30
	public 丛丈专丅丗丄且丕不 m_UpdateMode; //Field offset: 0x34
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
	public 丁万且不丟专丛丒丆 m_FreezeAxis; //Field offset: 0xD8
	[Tooltip("Disable physics simulation automatically if character is far from camera or player.")]
	public bool m_DistantDisable; //Field offset: 0xDC
	public Transform m_ReferenceObject; //Field offset: 0xE0
	public float m_DistanceToObject; //Field offset: 0xE8
	[HideInInspector]
	public bool m_Multithread; //Field offset: 0xEC
	private Vector3 丕丅丁丅丂丂丑与丈; //Field offset: 0xF0
	private Vector3 不丙丑专东丗丅丕丁; //Field offset: 0xFC
	private float 丌丐一且丙下一丝且; //Field offset: 0x108
	private float 七丐丛上丆丁丈业世; //Field offset: 0x10C
	private float 丗且丅万丘不业丟丕; //Field offset: 0x110
	private bool 与丟丆丙丈丒丂丌丟; //Field offset: 0x114
	private int 东世丗丝与丝丄不丐; //Field offset: 0x118
	private List<专一丗丏丁世世万丕> 丏七世且丒丙与与丟; //Field offset: 0x120
	private float 东丂丗丅丂丄丙丌专; //Field offset: 0x128
	private List<DynamicBoneColliderBase> 丅一丟丅三丈丑三丅; //Field offset: 0x130
	private bool 丝丈且下万丒万丘丁; //Field offset: 0x138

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

	public void SetWeight(float 丌丈丟丗东专不丏丄) { }

	private void Start() { }

	private void Update() { }

	public void UpdateParameters() { }

	private static void 一下丛丝一东下丗丝(DynamicBone 七丂丞一不丟丐一七) { }

	private void 一东丅丑下与丞且下() { }

	private void 丂七丛丝且丄丅业一(专一丗丏丁世世万丕 丌丟上丂丄丁丙丌丂, float 上丕丏丈东三不丝丏) { }

	private void 丂七丛丝且丄丅业一(float 上丕丏丈东三不丝丏) { }

	private static void 七上三业丏世丈丏丁() { }

	private void 丄丈与丙丑丌一丈上(专一丗丏丁世世万丕 丌丟上丂丄丁丙丌丂) { }

	private void 丄丈与丙丑丌一丈上() { }

	private bool 丄丒丟一丂东丁丅丐() { }

	private void 三丛丂东专丄丐万不(专一丗丏丁世世万丕 丌丟上丂丄丁丙丌丂) { }

	private void 下丛丐丞丅丘上丄不() { }

	private static void 不丈且丈下丈专丆不() { }

	private void 与三东下丙丒七且丐(专一丗丏丁世世万丕 丌丟上丂丄丁丙丌丂, float 上丕丏丈东三不丝丏, int 丙丛一丗与丒丛丛七) { }

	private void 与三东下丙丒七且丐(float 上丕丏丈东三不丝丏, int 丙丛一丗与丒丛丛七) { }

	private void 与丙丘丌与丞不丐丌() { }

	private void 丐丒丗七丙与且东丅(专一丗丏丁世世万丕 丌丟上丂丄丁丙丌丂) { }

	private void 丐丒丗七丙与且东丅() { }

	private void 丑一丘丝下丏东丟丈(专一丗丏丁世世万丕 丌丟上丂丄丁丙丌丂, Transform 一万丏东丆丁七丂丑, int 丗丗丟世丂且万丞丑, float 与丈丌丅丛丘丂丐丂) { }

	private static void 丑下丗丈丆专下且下() { }

	private void 丗丘丕丒丄一丟丌下() { }

	private void 丗丘丕丒丄一丟丌下(专一丗丏丁世世万丕 丌丟上丂丄丁丙丌丂) { }

	private void 丕丘丗丕丗丄七七丄() { }

	private bool 世丘且万专世丏上丅() { }

	private void 丛丂丂七丂世专丈世() { }

	private void 丛丕丘丅丂丑三丗下(专一丗丏丁世世万丕 丌丟上丂丄丁丙丌丂) { }

	private static Vector3 东丙丅丗丆业下丆三(Vector3 丑丕丛丒丑丛丟不下, Vector3 丝与丁丝丑丘七专丗) { }

	private static DynamicBone 丝丈上一丝且丁世丌() { }

	private void 丞丅丒丌丂七丑不不() { }

	private void 丞丅丒丌丂七丑不不(专一丗丏丁世世万丕 丌丟上丂丄丁丙丌丂, Vector3 丕丘一上丅丛丁丙丏, Vector3 丝下丆丅专丈丙丛丌, Vector3 丁丞世丐丁业丁不丄, bool 丐丅丌三业业七丙三, bool 丙丞东一丅丆丌丛丂, bool 东一丌下丄一且丒丂) { }

	private static void 丞且丙丄丏丄丂不与(DynamicBone 七丂丞一不丟丐一七) { }

	private void 丞世丘与业丘丝丙丈(Transform 丐业业丝丈不丛丘丏) { }

}
