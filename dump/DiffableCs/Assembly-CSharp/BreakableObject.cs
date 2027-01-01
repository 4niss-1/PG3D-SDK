//Type is in global namespace

internal class BreakableObject : PGBehaviour, 丙丁丒丆万丕丝丕丞, 业丘一丏下丏业丞丘
{
	[CompilerGenerated]
	private sealed class 丁七世东东东专丝丞 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int times; //Field offset: 0x20
		public BreakableObject <>4__this; //Field offset: 0x28
		private int <t>5__2; //Field offset: 0x30
		private WaitForSeconds <waitForSeconds>5__3; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丁七世东东东专丝丞(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private const string 丂丐丌丟且下东丕万; //Field offset: 0x0
	public GameObject breakObject; //Field offset: 0x50
	public GameObject breakEffect; //Field offset: 0x58
	public float healthInit; //Field offset: 0x60
	public float breakEffectTime; //Field offset: 0x64
	[SerializeField]
	private bool isRespawnable; //Field offset: 0x68
	public float respawnTime; //Field offset: 0x6C
	private float 东与业丕专丅丂丂丒; //Field offset: 0x70
	[SerializeField]
	private bool damageExplosion; //Field offset: 0x74
	[SerializeField]
	[Tooltip("При включенном damageExplosion позволяет отключить аим по объекту")]
	private bool disableAimHelp; //Field offset: 0x75
	[SerializeField]
	[三且丅丄专丈且丂丂]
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
	protected bool 业丅丈业丛丏丄不丑; //Field offset: 0xC8
	public bool isPoisoning; //Field offset: 0xC9
	public bool isSlowdown; //Field offset: 0xCA
	protected PhotonView 丘丐丑丕丈丞丙且丆; //Field offset: 0xD0
	public int poisonCount; //Field offset: 0xD8
	public bool isIgnoreIgnoreDamage; //Field offset: 0xDC
	public float poisonDamageMultiplier; //Field offset: 0xE0
	public float poisonTime; //Field offset: 0xE4
	[SerializeField]
	internal 且丝世丝丑丄下东丑 poisonType; //Field offset: 0xE8
	[Header("Common Damage settings")]
	public float radiusExplosion; //Field offset: 0xEC
	[Header("Common Damage settings")]
	public float radiusMaxExplosion; //Field offset: 0xF0
	[Range(0.01, 10)]
	public float slowdownCoeff; //Field offset: 0xF4
	public float slowdownTime; //Field offset: 0xF8
	private float 丝丂一丒丁与丛丝丐; //Field offset: 0xFC
	private bool 业丌丈一世世东丛专; //Field offset: 0x100
	private float 与丐万丈丂丏三丛不; //Field offset: 0x104
	private List<Material> 丑丈七丈三丞且丌丘; //Field offset: 0x108
	[CompilerGenerated]
	private readonly string <丅丞丕丄丑丅丌与东>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly string <专丗丅丂丗丁丗上丕>k__BackingField; //Field offset: 0x118
	private IEnumerator 丕世丌与丁且一且丟; //Field offset: 0x120
	private float 丟丒丆丝业丐丈业丈; //Field offset: 0x128
	private bool 与丂丆丛丛丙业不丗; //Field offset: 0x12C
	private float 不丘且丞丅丗三丂业; //Field offset: 0x130
	private bool 丑丕丈丟一丁三丒丈; //Field offset: 0x134
	private Collider 丈丒丘丒且且东一业; //Field offset: 0x138
	private 丙丁丒丆万丕丝丕丞 丒丁上丝不丛丑与七; //Field offset: 0x140
	[SerializeField]
	public string lastDamagerName; //Field offset: 0x148
	[SerializeField]
	public int lastDamagerId; //Field offset: 0x150
	[CompilerGenerated]
	private int <丒丐东专丅丁与丂万>k__BackingField; //Field offset: 0x154

	public bool 一上丒丗业一丙世业
	{
		 get { } //Length: 3
	}

	public Transform 一丘丕丂与丐丘丅丂
	{
		 get { } //Length: 35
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
		 get { } //Length: 5
	}

	public bool 丂上且不丟丟下上世
	{
		 get { } //Length: 17
	}

	public Vector3 七丈丌丅下丗丗东丁
	{
		 get { } //Length: 74
	}

	public float 丆三丐专丅丟丅丙一
	{
		 get { } //Length: 6
	}

	public bool 丈丝丄丈丆业丏丅丈
	{
		 get { } //Length: 13
	}

	public Transform 上丅不丆不丌丏丘丏
	{
		 get { } //Length: 7
	}

	protected virtual string 丌一万丈丝不丟业丙
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Collider 丏不丙丆丞丕丞丏世
	{
		 get { } //Length: 8
	}

	protected virtual string 丐丐丆下与丄丟丘丛
	{
		[CompilerGenerated]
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

	public BreakableObject() { }

	public void ApplyDamage(float 下丝七丗业丁丒三一, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅 = 0, string 东与丑三丅丘业世东 = "", int 丑东丑丝丞三丙与世 = 0, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐 = null) { }

	private void Awake() { }

	public Collider get_aimCollider() { }

	public Collider get_bodyAimCollider() { }

	public Vector3 get_currentTargetVelocity() { }

	public Collider get_headAimCollider() { }

	public bool get_IsAiming() { }

	public bool get_isDamaged() { }

	public bool get_isLivingTarget() { }

	public bool get_isTargetDead() { }

	public float get_maxHealth() { }

	[CompilerGenerated]
	public int get_moduleResistShownFrame() { }

	public Transform get_targetTransform() { }

	public Transform get_transform() { }

	public void GetDamageRPC(float 丄丄丅丁丙丌丁丞丞) { }

	public byte GetSyncHealth() { }

	public byte GetSyncTimeLeftToRespawn() { }

	public bool IsDead() { }

	public bool IsEnemyTo(Player_move_c 丘丂三丕与丛东一业) { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void PrepareObject(short 丒丐丑万丝丗七丕丑, bool 丏丛三万丂丈丅与丈) { }

	public void ResetState() { }

	[CompilerGenerated]
	public void set_moduleResistShownFrame(int 丁丗世下七丒丑丏丒) { }

	public void SetSyncHealth(byte 丝丌丕丙东丁丐丟且) { }

	public void SetSyncTimeLeftToRespawn(byte 业丝丛丅东世丙与丘) { }

	private void Start() { }

	private void Update() { }

	private void 丁丂一丂世丙丌业丆() { }

	[IteratorStateMachine(typeof(丁七世东东东专丝丞))]
	private IEnumerator 丁且三不丞丘且丏丏(int 丑丐丙丅东丄丌三丗) { }

	private void 丂丗世七不丌业丂丟(int 业丂一丈专万不丞专) { }

	private void 七与丑丝上世丑丂丅(丙丁丒丆万丕丝丕丞 丟丌丈丛丘丒丆上丙) { }

	[CompilerGenerated]
	internal static List<Renderer> 丄丗丄七丅专丂丈不(Transform 三丆世丏丄丕丌且丏) { }

	[CompilerGenerated]
	protected virtual string 丅丝丟丕且丛万世世() { }

	internal void 万丄七业与丑一丞业(bool 不丑丘丒丘丈丗丗丐) { }

	private void 万丈丌上三业一七丙() { }

	private void 万三不丁与丟丌丏丗(bool 丝七丐丄一丒丐下业 = false) { }

	private void 丈一丑丏世丟专丑一(float 丄丄丅丁丙丌丁丞丞, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂 = null) { }

	private List<Material> 丈丌丈丘丕丟世丙丐(Transform 丕丙下丕丈世丒丒丑) { }

	private void 三三丄丘专下丈丈上(丙丁丒丆万丕丝丕丞 丟丌丈丛丘丒丆上丙) { }

	private void 丌东业丝丙丙且与不(bool 不丑丘丒丘丈丗丗丐) { }

	private void 丕七丄丘丗且丘丑万(Transform 世丐不世不东万丘丈, float 且丒丅丒三且东七丘, float 不丅丅三不丐一一丂, float 丆丆丂丄丞且丘丂三, 丙丁丒丆万丕丝丕丞 丟丌丈丛丘丒丆上丙 = null) { }

	protected bool 世丈上丙三丕上丈且(Transform 上丅不丆不丌丏丘丏) { }

	private void 世东丈丁丝丈丄丌下(丙丁丒丆万丕丝丕丞 丄不丞丝丂丗丌丏万) { }

	internal void 世丟丈下与丝与且三() { }

	private void 丘丛丗丗丆丏世专业() { }

	private void 业丞且丈丙上三丑下() { }

	private void 丛上不丏丐丅且丝丄() { }

	[CompilerGenerated]
	protected virtual string 东丅丙不丏不东不万() { }

	private void 丝丏丁丙下且丄七丛(bool 丝七丐丄一丒丐下业) { }

	private void 丟丂下丐丙且丈丅丘(bool 不丑丘丒丘丈丗丗丐) { }

}
