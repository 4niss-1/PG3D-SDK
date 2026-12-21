//Type is in global namespace

internal class PlayerDeadRigidbodyModelController : PlayerDeadModelController
{
	[SerializeField]
	protected Rigidbody[] rigidbodiesForImpuls; //Field offset: 0x78
	[SerializeField]
	protected Rigidbody rootRigidbody; //Field offset: 0x80
	[SerializeField]
	[丆业万丕丏丑不世世("Generate array")]
	protected Rigidbody[] allRigidbodies; //Field offset: 0x88
	[SerializeField]
	protected Vector3[] bonePositions; //Field offset: 0x90
	[SerializeField]
	protected Quaternion[] boneRotation; //Field offset: 0x98
	[SerializeField]
	[丕丒东七且不七七丟]
	protected Transform[] rigidbodyTransforms; //Field offset: 0xA0
	protected Transform 且三丙丅一丒丕丏丁; //Field offset: 0xA8

	public PlayerDeadRigidbodyModelController() { }

	protected virtual void 丄丁一丒一丅业丝丒() { }

	protected virtual void 丅与丈万且七万三上() { }

	internal override void 丈丏丅丆丑丐丝专丒() { }

	protected override void 专专专丂丒丆世丐三(bool 丄丟丐且三丟丝丁与) { }

	internal virtual void 丗丈丝丟东丂丟丕上(DeadTypeSetting 不丑丈丞丑丆三且三, 丏丙丄丆丈丂丂三业 丂丆丁万丏丗丌丞丘) { }

	protected override void 且与丞丒丄东丒丘业() { }

	protected override void 丕丁丝三丂丏丌世业(bool 丐七三丁丏业丟丝丝) { }

	protected override void 丘丐且丏世丂丅丒且() { }

}
