namespace RilisoftBot;

internal class BaseShootingBot : BaseBot, 丕丛不丂丆上丁丅万, 丐丟下丈丙下七丕丝
{
	protected const int 下丅丘丟丙丘丐丟七; //Field offset: 0x0
	private bool 丕丗与专丅丏丛丏业; //Field offset: 0x328
	private int 丏万丁丁丕丌丏丌上; //Field offset: 0x32C
	private int 上不丛丏丕七丏世东; //Field offset: 0x330
	private int 丅丄丁丂丗丑且丈东; //Field offset: 0x334
	public bool isBossScaller; //Field offset: 0x338
	[Header("Shooting damage settings")]
	public GameObject bulletPrefab; //Field offset: 0x340
	protected GameObject[] 丙丅丈丏丁东丘丑专; //Field offset: 0x348
	protected GameObject[] 丙一且专丞丙上丈不; //Field offset: 0x350
	protected float 世丛业万丌丌七丅丝; //Field offset: 0x358
	public Transform[] firePoints; //Field offset: 0x360
	public Transform headPoint; //Field offset: 0x368
	public bool isFriendlyFire; //Field offset: 0x370
	public bool isSequentialShooting; //Field offset: 0x371
	[Header("Detect shot settings")]
	public float rangeShootingDistance; //Field offset: 0x374

	public bool 丅业丝丟丕丕丈丟丈
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public float 丕上丈丕丑丙丅丆且
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public BaseShootingBot() { }

	public override bool CheckEnemyInAttackZone(float 七丒丕丙七丁丈上丈) { }

	public bool get_p_isFriendlyFire() { }

	public float get_p_rangeShootingDistance() { }

	public override Vector3 GetHeadPoint() { }

	public override float GetMaxAttackDistance() { }

	public void set_p_isFriendlyFire(bool 丁丗世下七丒丑丏丒) { }

	public void set_p_rangeShootingDistance(float 丁丗世下七丒丑丏丒) { }

	protected override void 丁下东东丟丁不丁丂() { }

	protected GameObject 丁不丑丗且丑丞丆丁() { }

	internal override void 丂上东丕与丛丁不丒() { }

	protected virtual Transform 丄丑丒且丅丂丒丌丗() { }

	protected virtual void 丈不丘下丄丙丟专世(int 丐万且丂东丒丒下七) { }

	protected virtual void 丈与丅一且丄丒且丕() { }

	internal override void 丌丌丟丞丈丌下丛三() { }

	internal void 不丆丈丕世专丞丄万(GameObject 世丐不世不东万丘丈, float 不丄且世业丐且不丏, float 万世丈丄丄丈丗丆丐, float 不丅七丞与丕丘丙丐) { }

	protected virtual void 丐丄丟三丂丏丘业与(GameObject 世丐不世不东万丘丈, bool 丒丙丏一丐丟丟丆丝 = false, float 丏丏丑下世专上不丛 = 0, float 三丗丐丐丗一丗丂三 = 2, float 丏与一一丆丂世丐且 = 10) { }

	internal void 丒专丐丘丗东丂丘丈(GameObject 世丐不世不东万丘丈) { }

	protected virtual void 且丄丄丗万且丆丟丅() { }

	protected virtual void 世丙七七与丛七且丅(Transform 下下丒七东且丛业丕, GameObject 世丐不世不东万丘丈, bool 丒丙丏一丐丟丟丆丝 = false, float 丏丏丑下世专上不丛 = 0, float 三丗丐丐丗一丗丂三 = 2, float 丏与一一丆丂世丐且 = 10) { }

	protected GameObject 丛丂丞丈世且丛与专() { }

	protected override void 丝丐丙丆丁业丗丟世() { }

	internal string 丞万丗与万丅万世且() { }

}
