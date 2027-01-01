namespace RilisoftBot;

internal class ShootingBot : BaseShootingBot, 世与丟丂专丕丟丆与, 丕丛不丂丆上丁丅万, 丐丟下丈丙下七丕丝
{
	private const float 丘丞世一丏东下丌丗; //Field offset: 0x0
	private float 下不丂业专与世丂万; //Field offset: 0x378
	public float angle; //Field offset: 0x37C
	private List<Transform> 丅丅丈丈且上与丏世; //Field offset: 0x380
	public float damagePerHitMin; //Field offset: 0x388
	public GameObject effectExplosion; //Field offset: 0x390
	public float force; //Field offset: 0x398
	[Header("Automatic bullet speed settings")]
	public bool isCalculateSpeedBullet; //Field offset: 0x39C
	[Header("Physics shot settings")]
	public bool isMoveByPhysics; //Field offset: 0x39D
	[Header("Explosion damage settings")]
	public bool isProjectileExplosion; //Field offset: 0x39E
	public float radiusExplosion; //Field offset: 0x3A0
	[Header("Shooting sound settings")]
	public AudioClip shootingSound; //Field offset: 0x3A8
	public float speedBullet; //Field offset: 0x3B0
	[SerializeField]
	private SphereCollider headCollider; //Field offset: 0x3B8
	[SerializeField]
	private BoxCollider bodyCollider; //Field offset: 0x3C0
	private bool 一东丙丂丌丐丅丗专; //Field offset: 0x3C8

	internal bool 丄与东丄丗丅丂丗丌
	{
		 set { } //Length: 7
	}

	public float 丈七丘世丌丞丐丝丁
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public bool 上七丈丒下丌下丄东
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public float 专世七且丏丐且下丁
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public GameObject 丗丛丛丄丈丄丁业丕
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public float 丘丕丒丌丞丄不且丛
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public ShootingBot() { }

	public float get_p_damagePerHitMin() { }

	public GameObject get_p_effectExplosion() { }

	public bool get_p_isProjectileExplosion() { }

	public float get_p_radiusExplosion() { }

	public float get_p_speedBullet() { }

	public override bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void set_p_damagePerHitMin(float 丁丗世下七丒丑丏丒) { }

	public void set_p_effectExplosion(GameObject 丁丗世下七丒丑丏丒) { }

	public void set_p_isProjectileExplosion(bool 丁丗世下七丒丑丏丒) { }

	public void set_p_radiusExplosion(float 丁丗世下七丒丑丏丒) { }

	public void set_p_speedBullet(float 丁丗世下七丒丑丏丒) { }

	public void SetActiveHeadBodyCollider(bool 丗丗七丕万丗丄丞丂) { }

	private float 一万且丘丒且丆丗下(Transform 世丐不世不东万丘丈, Vector3 丘丘丒下且七下丄丁) { }

	protected override void 丁下东东丟丁不丁丂() { }

	private void 丂丂下丆业与东东丞(Vector3 下下丒七东且丛业丕, Vector3 丂七丅三丕且丆世一, bool 万丘一丁丅丞不一万 = false, float 丏丏丑下世专上不丛 = 0, float 三丗丐丐丗一丗丂三 = 2, float 丏与一一丆丂世丐且 = 10) { }

	private BulletForBot 丆丗丈丙三丘世丝业() { }

	protected override void 丈不丘下丄丙丟专世(int 丐万且丂东丒丒下七) { }

	internal void 丐丝上丁万万丗专专(bool 丁丗世下七丒丑丏丒) { }

	private BulletForBot 丑丘与丟一且丅上丟() { }

	protected override void 世丙七七与丛七且丅(Transform 下下丒七东且丛业丕, GameObject 世丐不世不东万丘丈, bool 丒丙丏一丐丟丟丆丝 = false, float 丏丏丑下世专上不丛 = 0, float 三丗丐丐丗一丗丂三 = 2, float 丏与一一丆丂世丐且 = 10) { }

	private float 丙丛丒世上东丐丌与() { }

	private void 丛丙丞丕丕业万丒与(GameObject 世丐不世不东万丘丈, Vector3 丆丐丗丐丅万丟不且, bool 丗丄丏丂丁上不丑下) { }

	private void 丛东丕丐丂丅丆丑丞(Vector3 下下丒七东且丛业丕, Vector3 丂七丅三丕且丆世一, bool 丗丄丏丂丁上不丑下, bool 丒丙丏一丐丟丟丆丝 = false, float 丏丏丑下世专上不丛 = 0, float 三丗丐丐丗一丗丂三 = 2, float 丏与一一丆丂世丐且 = 10) { }

	protected override void 丝丐丙丆丁业丗丟世() { }

}
