//Type is in global namespace

internal class PlayerDeadRigidbodyModelController : PlayerDeadModelController
{
	[SerializeField]
	protected Rigidbody[] rigidbodiesForImpuls; //Field offset: 0x78
	[SerializeField]
	protected Rigidbody rootRigidbody; //Field offset: 0x80
	[SerializeField]
	[丛不丁丛丁专东上丕("Generate array")]
	protected Rigidbody[] allRigidbodies; //Field offset: 0x88
	[SerializeField]
	protected Vector3[] bonePositions; //Field offset: 0x90
	[SerializeField]
	protected Quaternion[] boneRotation; //Field offset: 0x98
	[SerializeField]
	[丂不丆丆东业丕不丑]
	protected Transform[] rigidbodyTransforms; //Field offset: 0xA0
	protected Transform 丟丙上丌丞丞万丐东; //Field offset: 0xA8

	public PlayerDeadRigidbodyModelController() { }

	internal override void 丂丗三世世丗丗世丁(DeadTypeSetting 丏丅七丈丈与丘丅丒, 下与下不丛丟万专丕 丌与丂且一三七丝专) { }

	protected override void 七万丒丈与丗丅不上() { }

	protected virtual void 三一丒丕丏丆与丁万(bool 丗东且且丈世东丗下) { }

	protected virtual void 下不丅万与丒与丟且() { }

	protected virtual void 丒丌丘丅世丐丐一丂() { }

	internal virtual void 且丆东三丌丙丁丌不() { }

	protected virtual void 且世丟丂上丏丞丑专(bool 丒丁下丗丑丏丂丐丂) { }

	protected override void 丛专丛丘丐丒丞丂丝() { }

}
