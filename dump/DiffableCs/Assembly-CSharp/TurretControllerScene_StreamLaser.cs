//Type is in global namespace

internal sealed class TurretControllerScene_StreamLaser : TurretControllerScene_Tower
{
	private enum 丘丁丑丕不东丐丟下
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
	private 丘丁丑丕不东丐丟下 一七丛丄东下丛不丂; //Field offset: 0x2C8
	private List<LineRenderer> 丆丛业丆丟丑丛上与; //Field offset: 0x2D0
	private List<RayAndExplosionsStackItem> 丘一三丑丏丛丘丕东; //Field offset: 0x2D8
	private double 丑万丟下丝三丆丐业; //Field offset: 0x2E0
	private float 丑丂丗世东丞丆丝东; //Field offset: 0x2E8
	private float 丏丞丈丅丟七丗不丒; //Field offset: 0x2EC

	public TurretControllerScene_StreamLaser() { }

	public override void AttackTargetsRPC(double 丑丒不三上丕丛下万) { }

	protected override void Awake() { }

	private void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public override void StartDeactivate(bool 丟丅东丏丟丗丙业七) { }

	protected override void Update() { }

	private void 万业丁丛丗丗丞丁丈() { }

	private void 下丆东丅与丑丕丟下() { }

	private void 与三丛一丙一专丐丌() { }

	private void 与丞与上丂丐丛与丗() { }

	private void 丐丝万七丆丙丂丙万() { }

	protected override void 世世丏丌丘丕下专丂() { }

	private void 丟不下丆丐三丙丆丗() { }

}
