//Type is in global namespace

internal class BaseMovementTurretRocket : PGBehaviour
{
	[SerializeField]
	private bool rotateToMoveDirection; //Field offset: 0x50
	protected Rigidbody 丙专丟丅七丛丕七丏; //Field offset: 0x58
	[SerializeField]
	protected Transform target; //Field offset: 0x60
	[SerializeField]
	protected float speed; //Field offset: 0x68

	public BaseMovementTurretRocket() { }

	private void Awake() { }

	internal virtual void SetTarget(Transform 世丐不世不东万丘丈) { }

	private void Update() { }

	private void 丌丄丁丝世丝不丙东() { }

	internal virtual void 与丘丕丌丘丏丛丙丐(Vector3 世丐不世不东万丘丈, float 三与丛业三上丝丐丑, float 七丁三丆世不东七丂) { }

	internal virtual void 与丘丕丌丘丏丛丙丐(Transform 世丐不世不东万丘丈, float 三与丛业三上丝丐丑) { }

	internal virtual void 与丘丕丌丘丏丛丙丐(Transform 世丐不世不东万丘丈, float 三与丛业三上丝丐丑, Vector3 丏丘丙丗丁丒丙丞丒) { }

	internal virtual void 与丙丗万丞万丞业丙(float 三与丛业三上丝丐丑) { }

	protected virtual void 丒丌丐一丂丒且丘下() { }

}
