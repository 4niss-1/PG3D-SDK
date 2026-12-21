namespace RilisoftBot;

internal class BaseShootingBot : BaseBot, 丒专丌丂丑万东丆三, 丙丟不专业丑丝丞丐
{
	protected const int 丂与世丌一不不丄专; //Field offset: 0x0
	private bool 丁丝且三丙且丐丏丒; //Field offset: 0x328
	private int 与丙丕丛三丐丛丆丌; //Field offset: 0x32C
	private int 丟丐不丄上丒丒丐上; //Field offset: 0x330
	private int 丁丕丝丂专丅东丈丏; //Field offset: 0x334
	public bool isBossScaller; //Field offset: 0x338
	[Header("Shooting damage settings")]
	public GameObject bulletPrefab; //Field offset: 0x340
	protected GameObject[] 与丅世三不丘丅万一; //Field offset: 0x348
	protected GameObject[] 丈丏万丈且丄专一丄; //Field offset: 0x350
	protected float 丐三丄业东上丂万丄; //Field offset: 0x358
	public Transform[] firePoints; //Field offset: 0x360
	public Transform headPoint; //Field offset: 0x368
	public bool isFriendlyFire; //Field offset: 0x370
	public bool isSequentialShooting; //Field offset: 0x371
	[Header("Detect shot settings")]
	public float rangeShootingDistance; //Field offset: 0x374

	public override float 丙东丑不丌三丌丗丛
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public override bool 丛东丏业一七丅丅丅
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public BaseShootingBot() { }

	public virtual bool CheckEnemyInAttackZone(float 下丆七丙不专七丗业) { }

	public override bool get_p_isFriendlyFire() { }

	public override float get_p_rangeShootingDistance() { }

	public virtual Vector3 GetHeadPoint() { }

	public virtual float GetMaxAttackDistance() { }

	public override void set_p_isFriendlyFire(bool 丒丂丐丘丂三丅丐丕) { }

	public override void set_p_rangeShootingDistance(float 丒丂丐丘丂三丅丐丕) { }

	protected override void 万丄丅三丝业丒丒东(Transform 不一丅丆上东且万丙, GameObject 丗丛与丝丂丟业上丗, bool 丒专丕三专丏丒万一 = false, float 七丄东丅万专万丛丏 = 0, float 三下丅丑三丏丞三一 = 2, float 丙丏丕丏七万专下丒 = 10) { }

	internal string 三世丁丁丘世丒上丘() { }

	protected GameObject 下世业业丒丟东丝不() { }

	internal void 丌丂丌丑丅专上不丏(GameObject 丗丛与丝丂丟业上丗, float 丏专万七丛专且丒业, float 与丗丄七丛一丅丝丝, float 上丆丈丗且丝丙丞七) { }

	protected override void 丌丅丈丂东丛丑且丑() { }

	protected virtual void 丌专丛专东丛上丙丒() { }

	protected override Transform 不业丝与专丂与丙丅() { }

	protected GameObject 丑丅且丙丙丆丑丂丄() { }

	protected override void 丒丂丑专丝丛三东东(GameObject 丗丛与丝丂丟业上丗, bool 丒专丕三专丏丒万一 = false, float 七丄东丅万专万丛丏 = 0, float 三下丅丑三丏丞三一 = 2, float 丙丏丕丏七万专下丒 = 10) { }

	protected virtual void 丒丙丝上世丟丙丏丑() { }

	internal virtual void 丘上上丕三丒专丛丁() { }

	internal virtual void 丙丌与三丐不且丈丅() { }

	internal void 东专丛丛下丏丅三丂(GameObject 丗丛与丝丂丟业上丗) { }

	protected override void 丝丆丟丟且丏一丆丆(int 丛丁下不丁丌业丆下) { }

	protected override void 丝丐丌丘丁丑丝下丟() { }

}
