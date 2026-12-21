//Type is in global namespace

internal class BreakableObject : PGBehaviour, 专东与丐丛丈丌丏丙, 丑丁丏丝丗丁丛丈丈
{
	[CompilerGenerated]
	private sealed class 丐丐丑业丅丕丄丛丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int times; //Field offset: 0x20
		public BreakableObject <>4__this; //Field offset: 0x28
		private int <t>5__2; //Field offset: 0x30
		private WaitForSeconds <waitForSeconds>5__3; //Field offset: 0x38

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丐丐丑业丅丕丄丛丑(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private const string 上世丛七万万丛丝业; //Field offset: 0x0
	public GameObject breakObject; //Field offset: 0x50
	public GameObject breakEffect; //Field offset: 0x58
	public float healthInit; //Field offset: 0x60
	public float breakEffectTime; //Field offset: 0x64
	[SerializeField]
	private bool isRespawnable; //Field offset: 0x68
	public float respawnTime; //Field offset: 0x6C
	private float 七丟七丄东丘丘丙不; //Field offset: 0x70
	[SerializeField]
	private bool damageExplosion; //Field offset: 0x74
	[SerializeField]
	[Tooltip("При включенном damageExplosion позволяет отключить аим по объекту")]
	private bool disableAimHelp; //Field offset: 0x75
	[SerializeField]
	[丟世世三下一七丆丄]
	public float health; //Field offset: 0x78
	[HideInInspector]
	public short myIndex; //Field offset: 0x7C
	[HideInInspector]
	public bool isKilled; //Field offset: 0x7E
	[Header("For instantly destroyed state")]
	[SerializeField]
	private bool needKeepDestroyedState; //Field offset: 0x7F
	[SerializeField]
	private AnimationClip destroyedAnimationClip; //Field offset: 0x80
	[Header("For show damage for object")]
	[SerializeField]
	[Tooltip("Использовать ли шейдер разрушаемости для показа повреждений")]
	private bool needShowDestructionPercent; //Field offset: 0x88
	[SerializeField]
	[Tooltip("Используется для определения степени повреждений от процента ХП объекта")]
	private AnimationCurve destructionCurve; //Field offset: 0x90
	[SerializeField]
	[Tooltip("Должен ли мерцать объект при получении урона")]
	private bool needShowBlinkingWhenDamage; //Field offset: 0x98
	[SerializeField]
	[Tooltip("Как часто может мерцать объект (раз в сколько секунд)")]
	private float intervalFramesForBlinking; //Field offset: 0x9C
	[Header("For damage explosion")]
	public GameObject explosionEffect; //Field offset: 0xA0
	public GameObject fireEffect; //Field offset: 0xA8
	[Range(1, 100)]
	public float percentHealthForFireEffect; //Field offset: 0xB0
	public float timeToDestroyByFire; //Field offset: 0xB4
	public float damagePercent; //Field offset: 0xB8
	[Header("Common Settings")]
	public GameObject explosionObject; //Field offset: 0xC0
	protected bool 七丝业丏丄一丈业丈; //Field offset: 0xC8
	public bool isPoisoning; //Field offset: 0xC9
	public bool isSlowdown; //Field offset: 0xCA
	protected PhotonView 丙一丝丑下丑丞丈与; //Field offset: 0xD0
	public int poisonCount; //Field offset: 0xD8
	public bool isIgnoreIgnoreDamage; //Field offset: 0xDC
	public float poisonDamageMultiplier; //Field offset: 0xE0
	public float poisonTime; //Field offset: 0xE4
	[SerializeField]
	internal 万丅上丏丈世丙丝丗 poisonType; //Field offset: 0xE8
	[Header("Common Damage settings")]
	public float radiusExplosion; //Field offset: 0xEC
	[Header("Common Damage settings")]
	public float radiusMaxExplosion; //Field offset: 0xF0
	[Range(0.01, 10)]
	public float slowdownCoeff; //Field offset: 0xF4
	public float slowdownTime; //Field offset: 0xF8
	private float 丌丄丄丏丏丈下丏丕; //Field offset: 0xFC
	private bool 业丂东丑丄不三上丛; //Field offset: 0x100
	private float 世不丅丛丘丆丌丅丌; //Field offset: 0x104
	private List<Material> 丒丞下与丁丁丘业丌; //Field offset: 0x108
	[CompilerGenerated]
	private readonly string <丙丟丒且丏丟丛丘丈>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly string <不丛万七丈且丂丄丏>k__BackingField; //Field offset: 0x118
	private IEnumerator 三一丗丝丘丑丁丏丗; //Field offset: 0x120
	private float 一丙丛丆世丌丏丕丝; //Field offset: 0x128
	private bool 上且丂丙不东不三且; //Field offset: 0x12C
	private float 丒与万与三丒丕丟丁; //Field offset: 0x130
	private bool 丕丆三丝且丁下业丂; //Field offset: 0x134
	private Collider 业丈丈一丌丌丘三丑; //Field offset: 0x138
	private 专东与丐丛丈丌丏丙 丐丝丑东七丒丐万丈; //Field offset: 0x140
	[SerializeField]
	public string lastDamagerName; //Field offset: 0x148
	[SerializeField]
	public int lastDamagerId; //Field offset: 0x150
	[CompilerGenerated]
	private int <丂丏丏丙丆丐丌丐丗>k__BackingField; //Field offset: 0x154

	public override bool 丂丑丏丛丟丛丒丄丌
	{
		 get { } //Length: 5
	}

	protected override string 丄丘丕丂丌万丝不丂
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override Collider 万丆丌上丞丒丟丄业
	{
		 get { } //Length: 8
	}

	protected override string 三下东丄东丅七丄与
	{
		[CompilerGenerated]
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
		 get { } //Length: 35
	}

	public override Vector3 丐上丝丅丒世三丕丛
	{
		 get { } //Length: 74
	}

	public override bool 世且不丏丌万东丁丒
	{
		 get { } //Length: 17
	}

	public override bool 丙七丛丁丕丙丙世不
	{
		 get { } //Length: 3
	}

	public bool 丙丝丄丅丛丙丏上丞
	{
		 get { } //Length: 13
	}

	public override float 业丘七业专丝东丕丏
	{
		 get { } //Length: 6
	}

	public override Collider 丝丄丌专且一东上且
	{
		 get { } //Length: 8
	}

	public override Transform 丞丈丗下上丕丈七丕
	{
		 get { } //Length: 7
	}

	public BreakableObject() { }

	public override void ApplyDamage(float 丟丄丒万专丙且丄丙, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛 = 0, string 丕丘专丝万丟丂丐丟 = "", int 丙丌丛万丏世丄与丁 = 0, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	private void Awake() { }

	public override Collider get_aimCollider() { }

	public override Collider get_bodyAimCollider() { }

	public override Vector3 get_currentTargetVelocity() { }

	public override Collider get_headAimCollider() { }

	public override bool get_IsAiming() { }

	public bool get_isDamaged() { }

	public override bool get_isLivingTarget() { }

	public override bool get_isTargetDead() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_targetTransform() { }

	public override Transform get_transform() { }

	public void GetDamageRPC(float 不七业丕丆上丆丕下) { }

	public byte GetSyncHealth() { }

	public byte GetSyncTimeLeftToRespawn() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 且丈丂下万专丆丅丅) { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public void PrepareObject(short 丄三东丂丘丅丅丄一, bool 丅丏业丒丕东丁丁丆) { }

	public void ResetState() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丒丂丐丘丂三丅丐丕) { }

	public void SetSyncHealth(byte 业丐丌丁丕三丂七丝) { }

	public void SetSyncTimeLeftToRespawn(byte 丏丁丆一丌丆丄丈丗) { }

	private void Start() { }

	private void Update() { }

	private void 丂一丂丒丈丆丐上丛(Transform 丗丛与丝丂丟业上丗, float 且丟专东丆七一丗上, float 丆丗丙丐东丂丛丅丐, float 下丈丛且下且丒万丐, 专东与丐丛丈丌丏丙 与一业丞丂且丆丘丌 = null) { }

	[CompilerGenerated]
	protected override string 丂三且不丕东丞专丒() { }

	private List<Material> 七丏丁丈丆且上丒丐(Transform 东世丂丗丄丏丁不丝) { }

	protected bool 丄丘下丝东丌丝一世(Transform 丞丈丗下上丕丈七丕) { }

	[CompilerGenerated]
	internal static List<Renderer> 丈丏丝丕业丒一东七(Transform 丝上且丘丘且丁东丟) { }

	private void 上万丑丈丏丌丙不丐(bool 丈丏一丒丑丈丄东丗) { }

	private void 丏丐丝丆上世丈丟丗(bool 丝丅丂丟与且丆丗丐) { }

	private void 丏丕东丙业专业万丁() { }

	[CompilerGenerated]
	protected override string 丒丂下不丈三东七丐() { }

	private void 丒丏丕下世丝丆专丌() { }

	internal void 专丏三万丕丗丆丟丝(bool 丝丅丂丟与且丆丗丐) { }

	private void 专丑丑丞丗丑七丈丐(float 不七业丕丆上丆丕下, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅 = null) { }

	private void 专丒万东与丛万业且(专东与丐丛丈丌丏丙 与一业丞丂且丆丘丌) { }

	private void 丕丒上七万丈丅丗且() { }

	private void 丕专业丑一上世丞丈(专东与丐丛丈丌丏丙 业东上丂丌丒丘丂丞) { }

	private void 丕丗丄丌上业下不丙(bool 丈丏一丒丑丈丄东丗 = false) { }

	private void 丘丆丗丘专丝万万与() { }

	private void 丘丏七丒一丅丏丁丂(bool 丝丅丂丟与且丆丗丐) { }

	internal void 业丆一丐不与丕丄七() { }

	private void 丛丅世丛丂上丞上业() { }

	private void 丞下业一丕丒丞东丅(专东与丐丛丈丌丏丙 与一业丞丂且丆丘丌) { }

	private void 丞东丝三万业丘丅业(int 丁下丐丞丅不丛东丛) { }

	[IteratorStateMachine(typeof(丐丐丑业丅丕丄丛丑))]
	private IEnumerator 丟不丙三丐丏不万丙(int 丘丏丏丙丕丌丐七一) { }

}
