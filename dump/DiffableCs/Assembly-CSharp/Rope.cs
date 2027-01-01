//Type is in global namespace

public class Rope : MonoBehaviour
{
	[Header("RigidBodies")]
	public List<Transform> points; //Field offset: 0x20
	[Header("Appearance")]
	public Material lineMaterial; //Field offset: 0x28
	public bool showLineRenderers; //Field offset: 0x30
	[Header("Physics Setup")]
	public float colliderRadius; //Field offset: 0x34
	public float rigidbodyMass; //Field offset: 0x38
	public float rigidbodyDrag; //Field offset: 0x3C
	public float rigidbodyAngularDrag; //Field offset: 0x40
	[Header("Joint - Angular")]
	public float angularStrength; //Field offset: 0x44
	public float angularDamping; //Field offset: 0x48
	public float angularMaxForce; //Field offset: 0x4C
	[Header("Joint - Projection")]
	public bool useProjection; //Field offset: 0x50
	public float projectionDistance; //Field offset: 0x54
	public float projectionAngle; //Field offset: 0x58
	private LineRenderer 丙丗丟东上丗丟七丐; //Field offset: 0x60

	public Rope() { }

	public void AutoSetupPoints() { }

	private void Awake() { }

	public void CollectImmediateChildren() { }

	public void Init(List<Transform> 丗七丌不上专不七丒, Material 丟丅丝丑丆世丈七东) { }

	private void LateUpdate() { }

	private void OnValidate() { }

	private ConfigurableJoint 丌且丏下专丂一且丈(Transform 业上丘丏丕不下上丆, Rigidbody 七下东不下丈丅丛丒) { }

	private void 丘丈丑丐丞下万丌丑(ConfigurableJoint 世七业七上且不一丞, Rigidbody 七下东不下丈丅丛丒) { }

	private void 丞世与丏丅与不丐业(bool 专三七丗丞丈丞丁与) { }

	private void 丟丐丈丛东丛丒与丅() { }

}
