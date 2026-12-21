//Type is in global namespace

internal sealed class TurretControllerScene_StreamLaser : TurretControllerScene_Tower
{
	private enum 一与丅丞丟丞丙万丄 : int
	{
		None = 0,
		Search = 1,
		Shoot = 2,
		Cooldown = 3,
	}

	[Header("Laser settings")]
	[SerializeField]
	private AudioClip shotClip; //Field offset: 0x2A0
	[SerializeField]
	private ParticleSystem[] gunFlashes; //Field offset: 0x2A8
	[SerializeField]
	private string rayName; //Field offset: 0x2B0
	[SerializeField]
	private float _timeReload; //Field offset: 0x2B8
	[SerializeField]
	private float _timeActivateShootTurret; //Field offset: 0x2BC
	[SerializeField]
	private List<Transform> _listPointFromShoot; //Field offset: 0x2C0
	private 一与丅丞丟丞丙万丄 下丗东业世东丞丁丑; //Field offset: 0x2C8
	private List<LineRenderer> 万丘东丐丑丁下丝丈; //Field offset: 0x2D0
	private List<RayAndExplosionsStackItem> 丝丁丛丘且上与丒万; //Field offset: 0x2D8
	private double 丒丕专专丗丌三且丅; //Field offset: 0x2E0
	private float 丄丈丆下丙且丕且丒; //Field offset: 0x2E8
	private float 上专东丞丌且丞丄世; //Field offset: 0x2EC

	public TurretControllerScene_StreamLaser() { }

	public virtual void AttackTargetsRPC(double 下丂万丑世丛丆七丝) { }

	protected virtual void Awake() { }

	private void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public virtual void StartDeactivate(bool 丙丛丐且与下丒丐丗) { }

	protected virtual void Update() { }

	private void 七丁丛丄三丌与不东() { }

	private void 丄业丆上且丈业一业() { }

	private void 与丏丛丄丗与一丒丏() { }

	private void 东世丆丝丆上世丞业() { }

	protected virtual void 丝丁东万丌丟丄丝丄() { }

	private void 丝七丕丅七丛东业丛() { }

	private void 丞丏丆万丟万丒业专() { }

}
