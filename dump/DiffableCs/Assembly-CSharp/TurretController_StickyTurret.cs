//Type is in global namespace

internal sealed class TurretController_StickyTurret : TurretController_Tower
{
	[Header("Sticky turret special params")]
	[SerializeField]
	private Transform rotateObject; //Field offset: 0x1F8
	[SerializeField]
	private Transform movementObject; //Field offset: 0x200
	[SerializeField]
	private Transform dublicateTower; //Field offset: 0x208
	[SerializeField]
	private float radiusDetectForPlacement; //Field offset: 0x210
	[SerializeField]
	private Transform aimObject; //Field offset: 0x218
	[SerializeField]
	private float deltaDistance; //Field offset: 0x220
	[SerializeField]
	private Transform[] rayGroundPoints; //Field offset: 0x228
	[SerializeField]
	private StickyTurretShot stickyTurretShot; //Field offset: 0x230
	private bool 丗丌丁丈与丘与丙丟; //Field offset: 0x238
	private 专东与丐丛丈丌丏丙 丂丛丗丆丅丏丕丁丕; //Field offset: 0x240
	[SerializeField]
	private SelfExplosionComponent selfExplosion; //Field offset: 0x248
	private bool 与丗七丘丏丕丟且业; //Field offset: 0x250
	[SerializeField]
	private float deltaRotateSpeed; //Field offset: 0x254

	public TurretController_StickyTurret() { }

	public virtual void StartTurret() { }

	private float 丆丑丐丛下丄丗不上(float 丌三世一世不丘丒一, float 不丅丄丏丘不丛七丞) { }

	protected virtual void 丐上丐丘世丘丄丞丆() { }

	protected virtual void 丐丐与丆丏业上丘丘() { }

	protected virtual void 丒三丘丆丛一东专丐() { }

	protected virtual void 丕丐世丑丅丆丏丁上(Quaternion 专丐丆七丘丗丘丅丛) { }

	private bool 丘专丝一丁丁丑世下() { }

	protected virtual void 丙且丑且丅丒丟七丙() { }

	private void 业丐丒三丗万丂世丆() { }

	private void 丛丒丐与丕上丑丝丁(bool 丑丆世丄万专三下丟) { }

	protected virtual void 丝丁东万丌丟丄丝丄() { }

}
