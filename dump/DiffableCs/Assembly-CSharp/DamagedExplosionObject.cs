//Type is in global namespace

internal sealed class DamagedExplosionObject : BaseExplosionObject, 丙丁丒丆万丕丝丕丞, 业丘一丏下丏业丞丘
{
	internal const string 东东万丘丘丅一与丄; //Field offset: 0x0
	private float 与丐万丈丂丏三丛不; //Field offset: 0x88
	[CompilerGenerated]
	private int <丒丐东专丅丁与丂万>k__BackingField; //Field offset: 0x8C
	private float 丝丂一丒丁与丛丝丐; //Field offset: 0x90
	private bool 业丌丈一世世东丛专; //Field offset: 0x94
	[Header("Damaged Effect settings")]
	public GameObject fireEffect; //Field offset: 0x98
	[Header("Damaged Health settings")]
	public float healthPoints; //Field offset: 0xA0
	private 丙丁丒丆万丕丝丕丞 丒丁上丝不丛丑与七; //Field offset: 0xA8
	[Range(1, 100)]
	public float percentHealthForFireEffect; //Field offset: 0xB0
	public float timeToDestroyByFire; //Field offset: 0xB4

	public bool 一上丒丗业一丙世业
	{
		 get { } //Length: 3
	}

	public Transform 一丘丕丂与丐丘丅丂
	{
		 get { } //Length: 5
	}

	public int 丁世且与丛丑丗业东
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool 丂七丝丛丙且丙丕丅
	{
		 get { } //Length: 14
	}

	public bool 丂上且不丟丟下上世
	{
		 get { } //Length: 3
	}

	public Vector3 七丈丌丅下丗丗东丁
	{
		 get { } //Length: 74
	}

	public float 丆三丐专丅丟丅丙一
	{
		 get { } //Length: 9
	}

	public Transform 上丅不丆不丌丏丘丏
	{
		 get { } //Length: 5
	}

	public Collider 丏不丙丆丞丕丞丏世
	{
		 get { } //Length: 8
	}

	public Collider 专丈丑丗世专万丄丘
	{
		 get { } //Length: 8
	}

	public Collider 业丅且丄万专丂丛丝
	{
		 get { } //Length: 8
	}

	public DamagedExplosionObject() { }

	public void ApplyDamage(float 下丝七丗业丁丒三一, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅 = 0, string 东与丑三丅丘业世东 = "", int 丑东丑丝丞三丙与世 = 0, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐 = null) { }

	public Collider get_aimCollider() { }

	public Collider get_bodyAimCollider() { }

	public Vector3 get_currentTargetVelocity() { }

	public Collider get_headAimCollider() { }

	public bool get_IsAiming() { }

	public bool get_isLivingTarget() { }

	public bool get_isTargetDead() { }

	public float get_maxHealth() { }

	[CompilerGenerated]
	public int get_moduleResistShownFrame() { }

	public Transform get_targetTransform() { }

	public Transform get_transform() { }

	public bool IsDead() { }

	public bool IsEnemyTo(Player_move_c 丘丂三丕与丛东一业) { }

	public override bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	[CompilerGenerated]
	public void set_moduleResistShownFrame(int 丁丗世下七丒丑丏丒) { }

	private void Update() { }

	protected override void 丅丂东专七丝丛一下() { }

	private void 万丄七业与丑一丞业(bool 不丑丘丒丘丈丗丗丐) { }

	internal void 丈一丑丏世丟专丑一(float 下丝七丗业丁丒三一, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂 = null) { }

	private void 丟丂下丐丙且丈丅丘(bool 不丑丘丒丘丈丗丗丐) { }

}
