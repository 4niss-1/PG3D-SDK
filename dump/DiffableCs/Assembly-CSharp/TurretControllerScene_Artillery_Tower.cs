//Type is in global namespace

internal class TurretControllerScene_Artillery_Tower : TurretControllerScene_Artillery
{
	[Header("Tower settings")]
	[SerializeField]
	private Transform tower; //Field offset: 0x270
	[SerializeField]
	private Transform gun; //Field offset: 0x278
	[SerializeField]
	private float idleAlphaY; //Field offset: 0x280
	[SerializeField]
	private float idleRotateSpeedY; //Field offset: 0x284
	[SerializeField]
	private float maxDeltaRotateY; //Field offset: 0x288
	[SerializeField]
	private float idleGunXConstantAngle; //Field offset: 0x28C
	[SerializeField]
	private float idleRotateSpeedX; //Field offset: 0x290
	[SerializeField]
	private float speedRotateY; //Field offset: 0x294
	[SerializeField]
	private float speedRotateX; //Field offset: 0x298
	private Quaternion 东三丝东丐丆下丂丘; //Field offset: 0x29C
	private Quaternion 与丂一一丏丘不不丌; //Field offset: 0x2AC

	public TurretControllerScene_Artillery_Tower() { }

	protected virtual void LateUpdate() { }

	public virtual void ShotArtillery(Vector2[] 丗专丁丙丛丙丝丗丂) { }

	protected virtual void Update() { }

	protected virtual void 丁丘且丐上丟东丒丏() { }

	private float 丆丑丐丛下丄丗不上(float 丌三世一世不丘丒一, float 不丅丄丏丘不丛七丞) { }

	protected virtual void 丐上丐丘世丘丄丞丆() { }

	protected virtual void 丝丁东万丌丟丄丝丄() { }

}
