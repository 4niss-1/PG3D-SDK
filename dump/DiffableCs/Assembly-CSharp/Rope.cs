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
	private LineRenderer 专丄丌丈丒七丁与与; //Field offset: 0x60

	public Rope() { }

	public void AutoSetupPoints() { }

	private void Awake() { }

	public void CollectImmediateChildren() { }

	public void Init(List<Transform> 专丟丞三丑丅丛下一, Material 丐且七丑丅丘业丌三) { }

	private void LateUpdate() { }

	private void OnValidate() { }

	private void 丆丑万丏丝世且上丕(ConfigurableJoint 一丌三万丗丝丏丟丙, Rigidbody 丏万丘东万上且东不) { }

	private void 丈丛与丞丞上丂丅与(bool 丆丗丛丞下丄丑丏业) { }

	private void 丐丙上丛且丗七丁世() { }

	private ConfigurableJoint 专丙丏丘丕丁且丗丞(Transform 丟上下不一业东万上, Rigidbody 丏万丘东万上且东不) { }

}
