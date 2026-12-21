namespace RilisoftBot;

internal class ShootingBot : BaseShootingBot, 不不丕世东丐世下丛, 丒专丌丂丑万东丆三, 丙丟不专业丑丝丞丐
{
	private const float 丁丄专一丞丈丗丗专; //Field offset: 0x0
	private float 丗丁丏丑丗丝丁丌万; //Field offset: 0x378
	public float angle; //Field offset: 0x37C
	private List<Transform> 丕丗丅丏丄丙丝丐丐; //Field offset: 0x380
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
	private bool 上世丝丅丅与上世丏; //Field offset: 0x3C8

	public override float 丄丑世丑丆丟丞且丌
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	internal bool 丅丒且丕与与专丅七
	{
		internal set { } //Length: 7
	}

	public override float 丆不七丕丂东丙万专
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public override bool 下丅丌丑丝与丕丈丝
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public override float 丕三丝丘丕一且丑上
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public override GameObject 丕下一与不世丕丅丌
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public ShootingBot() { }

	public override float get_p_damagePerHitMin() { }

	public override GameObject get_p_effectExplosion() { }

	public override bool get_p_isProjectileExplosion() { }

	public override float get_p_radiusExplosion() { }

	public override float get_p_speedBullet() { }

	public virtual bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public override void set_p_damagePerHitMin(float 丒丂丐丘丂三丅丐丕) { }

	public override void set_p_effectExplosion(GameObject 丒丂丐丘丂三丅丐丕) { }

	public override void set_p_isProjectileExplosion(bool 丒丂丐丘丂三丅丐丕) { }

	public override void set_p_radiusExplosion(float 丒丂丐丘丂三丅丐丕) { }

	public override void set_p_speedBullet(float 丒丂丐丘丂三丅丐丕) { }

	public void SetActiveHeadBodyCollider(bool 世丙丑丆丅丌万丟下) { }

	private void 丂丄与一东三三丄东(Vector3 不一丅丆上东且万丙, Vector3 丝丞世丏丆世丂丑丈, bool 丌东专丐专世且七丁 = false, float 七丄东丅万专万丛丏 = 0, float 三下丅丑三丏丞三一 = 2, float 丙丏丕丏七万专下丒 = 10) { }

	private BulletForBot 七丅不丐丕丂世且三() { }

	private void 丆丒专丘丄丘丟丏丆(GameObject 丗丛与丝丂丟业上丗, Vector3 东专丌丛丅三丄丗下, bool 丕且丞丟丁丆丈世丘) { }

	protected virtual void 万丄丅三丝业丒丒东(Transform 不一丅丆上东且万丙, GameObject 丗丛与丝丂丟业上丗, bool 丒专丕三专丏丒万一 = false, float 七丄东丅万专万丛丏 = 0, float 三下丅丑三丏丞三一 = 2, float 丙丏丕丏七万专下丒 = 10) { }

	private void 上丒下东下东丆丘上(Vector3 不一丅丆上东且万丙, Vector3 丝丞世丏丆世丂丑丈, bool 丕且丞丟丁丆丈世丘, bool 丒专丕三专丏丒万一 = false, float 七丄东丅万专万丛丏 = 0, float 三下丅丑三丏丞三一 = 2, float 丙丏丕丏七万专下丒 = 10) { }

	private float 下丒丘丅世丁丕与丑(Transform 丗丛与丝丂丟业上丗, Vector3 七万丁丞丒丒丘丛万) { }

	protected virtual void 丌专丛专东丛上丙丒() { }

	private float 丏七不丌丄且世丗丂() { }

	protected virtual void 丒丙丝上世丟丙丏丑() { }

	internal void 且丐上三七与不丝丑(bool 丒丂丐丘丂三丅丐丕) { }

	private BulletForBot 丘丌丕丒万上东丌上() { }

	protected virtual void 丝丆丟丟且丏一丆丆(int 丛丁下不丁丌业丆下) { }

}
