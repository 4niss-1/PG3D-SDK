//Type is in global namespace

internal class FortTrap : FortEquipObject, 专东与丐丛丈丌丏丙
{
	public float destroyTime; //Field offset: 0xD8
	public GameObject trapObject; //Field offset: 0xE0
	protected int 丂丐下丆丟丌丏丅丗; //Field offset: 0xE8
	protected bool 丄丞一丑丘丑丙万丏; //Field offset: 0xEC
	public float _timeEffect; //Field offset: 0xF0
	[CompilerGenerated]
	private int <丂丏丏丙丆丐丌丐丗>k__BackingField; //Field offset: 0xF4

	public float 丂与丑丙丒丘丗且丟
	{
		 get { } //Length: 21
	}

	public override int 上丏丒三且丐丕丄三
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override Transform 丌丁丘丁与丞丅上三
	{
		 get { } //Length: 35
	}

	public float 丒丌丕丐丙丏丐专丑
	{
		 get { } //Length: 9
	}

	public override bool 丙七丛丁丕丙丙世不
	{
		 get { } //Length: 3
	}

	public override float 业丘七业专丝东丕丏
	{
		 get { } //Length: 7
	}

	public float 丞丐七丝丏东上万丆
	{
		 get { } //Length: 21
	}

	public FortTrap() { }

	public virtual void Activate() { }

	public override void ApplyDamage(float 丟丄丒万专丙且丄丙, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛 = 0, string 丕丘专丝万丟丂丐丟 = "", int 丙丌丛万丏世丄与丁 = 0, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	public void DeactivateDelayed() { }

	public override void DetectedTarget() { }

	public override void DetectTargets() { }

	public float get_detectRadius() { }

	public float get_effectRadius() { }

	public override bool get_isLivingTarget() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public float get_TimeEffect() { }

	public override Transform get_transform() { }

	public float GetGamePlayForBaseGamePlay(int 丕世世丄下一丂且丝, int 丑且丑丛丗丐丛丘丂) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 且丈丂下万专丆丅丅) { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	public override void StartDeactivate() { }

	public void Update() { }

	internal virtual void 丞丞丈专东丈丝丕上(float 丝丑丑业不丞丑丌三, int 丞丛世世丏丗丙上不 = 0, 丟下丆三丈三丞丆三 下一丌丕丑丑丅与丅 = 0) { }

}
