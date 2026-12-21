//Type is in global namespace

[AddComponentMenu("Dynamic Bone/Dynamic Bone Collider")]
public class DynamicBoneCollider : DynamicBoneColliderBase
{
	[Tooltip("The radius of the sphere or capsule.")]
	public float m_Radius; //Field offset: 0x38
	[Tooltip("The height of the capsule.")]
	public float m_Height; //Field offset: 0x3C
	[Tooltip("The other radius of the capsule.")]
	public float m_Radius2; //Field offset: 0x40
	private float 丅丌丑万丟丁且丄与; //Field offset: 0x44
	private float 丌丅丕丒丁丑丗丁东; //Field offset: 0x48
	private Vector3 丝七丞丞上下下且丐; //Field offset: 0x4C
	private Vector3 丅万世丘与丁丝丅上; //Field offset: 0x58
	private float 丑专丑丌专丈不丐上; //Field offset: 0x64
	private int 七丛丟丆丞且丆丙一; //Field offset: 0x68

	public DynamicBoneCollider() { }

	public virtual bool Collide(ref Vector3 丟三东丕丌丕丙丟丆, float 东一丝丏丅丅三且丗) { }

	private void OnDrawGizmosSelected() { }

	private void OnValidate() { }

	public virtual void Prepare() { }

	private static bool 三业一丂世丟东丐丐(ref Vector3 丟三东丕丌丕丙丟丆, float 东一丝丏丅丅三且丗, Vector3 丞一丂世丙不丒丏丏, Vector3 与丌丐下丝丛丘与丂, float 不丂丛三丏丑丌丂丑, float 万丟专丅东丈丒丝丛) { }

	private static bool 丏世丄万丂丞丒七与(ref Vector3 丟三东丕丌丕丙丟丆, float 东一丝丏丅丅三且丗, Vector3 丞一丂世丙不丒丏丏, Vector3 与丌丐下丝丛丘与丂, float 且丌与丛丒上丞丞丅, float 丅丟下七丑业丐万丁, float 万丟专丅东丈丒丝丛) { }

	private static bool 丗丗万三世万丟与丈(ref Vector3 丟三东丕丌丕丙丟丆, float 东一丝丏丅丅三且丗, Vector3 丞一丂世丙不丒丏丏, Vector3 与丌丐下丝丛丘与丂, float 不丂丛三丏丑丌丂丑, float 万丟专丅东丈丒丝丛) { }

	private static void 丕丕丞丟丒丌丆一丙(Vector3 丛丙丙丂丄丈丐丆丈, Vector3 丅丒与丗与丄东丌丛, float 七世丞七世丛三不丄, float 丅东丏丐七丘东下丄) { }

	private static bool 丘上丄东不上业万业(ref Vector3 丟三东丕丌丕丙丟丆, float 东一丝丏丅丅三且丗, Vector3 丞一丂世丙不丒丏丏, Vector3 与丌丐下丝丛丘与丂, float 且丌与丛丒上丞丞丅, float 丅丟下七丑业丐万丁, float 万丟专丅东丈丒丝丛) { }

	private static bool 业丈丐丛且丂丙世丄(ref Vector3 丟三东丕丌丕丙丟丆, float 东一丝丏丅丅三且丗, Vector3 丏三丕丕丐与东丒且, float 专三丅万一丛不业丟) { }

	private static bool 丞丈一丂三丁丆丞丏(ref Vector3 丟三东丕丌丕丙丟丆, float 东一丝丏丅丅三且丗, Vector3 丏三丕丕丐与东丒且, float 专三丅万一丛不业丟) { }

}
