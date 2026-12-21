//Type is in global namespace

internal sealed class DamagedExplosionObject : BaseExplosionObject, 专东与丐丛丈丌丏丙, 丑丁丏丝丗丁丛丈丈
{
	internal const string 一上专专丛丌丝丌业; //Field offset: 0x0
	private float 世不丅丛丘丆丌丅丌; //Field offset: 0x88
	[CompilerGenerated]
	private int <丂丏丏丙丆丐丌丐丗>k__BackingField; //Field offset: 0x8C
	private float 丌丄丄丏丏丈下丏丕; //Field offset: 0x90
	private bool 业丂东丑丄不三上丛; //Field offset: 0x94
	[Header("Damaged Effect settings")]
	public GameObject fireEffect; //Field offset: 0x98
	[Header("Damaged Health settings")]
	public float healthPoints; //Field offset: 0xA0
	private 专东与丐丛丈丌丏丙 丐丝丑东七丒丐万丈; //Field offset: 0xA8
	[Range(1, 100)]
	public float percentHealthForFireEffect; //Field offset: 0xB0
	public float timeToDestroyByFire; //Field offset: 0xB4

	public override bool 丂丑丏丛丟丛丒丄丌
	{
		 get { } //Length: 14
	}

	public override Collider 万丆丌上丞丒丟丄业
	{
		 get { } //Length: 8
	}

	public override int 上丏丒三且丐丕丄三
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override Collider 下万丝专丁且三世丁
	{
		 get { } //Length: 8
	}

	public override Transform 丌丁丘丁与丞丅上三
	{
		 get { } //Length: 5
	}

	public override Vector3 丐上丝丅丒世三丕丛
	{
		 get { } //Length: 74
	}

	public override bool 世且不丏丌万东丁丒
	{
		 get { } //Length: 3
	}

	public override bool 丙七丛丁丕丙丙世不
	{
		 get { } //Length: 3
	}

	public override float 业丘七业专丝东丕丏
	{
		 get { } //Length: 9
	}

	public override Collider 丝丄丌专且一东上且
	{
		 get { } //Length: 8
	}

	public override Transform 丞丈丗下上丕丈七丕
	{
		 get { } //Length: 5
	}

	public DamagedExplosionObject() { }

	public override void ApplyDamage(float 丟丄丒万专丙且丄丙, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛 = 0, string 丕丘专丝万丟丂丐丟 = "", int 丙丌丛万丏世丄与丁 = 0, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	public override Collider get_aimCollider() { }

	public override Collider get_bodyAimCollider() { }

	public override Vector3 get_currentTargetVelocity() { }

	public override Collider get_headAimCollider() { }

	public override bool get_IsAiming() { }

	public override bool get_isLivingTarget() { }

	public override bool get_isTargetDead() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_targetTransform() { }

	public override Transform get_transform() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 且丈丂下万专丆丅丅) { }

	public virtual bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丒丂丐丘丂三丅丐丕) { }

	private void Update() { }

	private void 丏丐丝丆上世丈丟丗(bool 丝丅丂丟与且丆丗丐) { }

	protected virtual void 丐丟且丑丌丑丅丐丝() { }

	private void 专丏三万丕丗丆丟丝(bool 丝丅丂丟与且丆丗丐) { }

	internal void 专丑丑丞丗丑七丈丐(float 丟丄丒万专丙且丄丙, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅 = null) { }

}
