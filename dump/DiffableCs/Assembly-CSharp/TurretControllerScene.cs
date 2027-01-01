//Type is in global namespace

internal class TurretControllerScene : FortEquipObject, 丙丁丒丆万丕丝丕丞, 业丘一丏下丏业丞丘
{
	[CompilerGenerated]
	private sealed class 丁丞丗丁丈丑七丞丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurretControllerScene <>4__this; //Field offset: 0x20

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
		public 丁丞丗丁丈丑七丞丏(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 专丘丌一三东丟丞丕 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretControllerScene <>4__this; //Field offset: 0x30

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
		public 专丘丌一三东丟丞丕(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	protected float ignoreTargetRadius; //Field offset: 0xD8
	[Header("Additional damage settings")]
	[SerializeField]
	protected bool isMainGun; //Field offset: 0xDC
	[SerializeField]
	protected 丈且丙丄下世丄世七 typeDead; //Field offset: 0xE0
	[SerializeField]
	internal 且丝世丝丑丄下东丑 poisonType; //Field offset: 0xE4
	[SerializeField]
	protected float poisonDamageMultipier; //Field offset: 0xE8
	[SerializeField]
	protected int poisonHitsCount; //Field offset: 0xEC
	[SerializeField]
	protected float poisonHitsDelay; //Field offset: 0xF0
	[Header("Slow Settings")]
	[SerializeField]
	private bool _slowTarget; //Field offset: 0xF4
	[SerializeField]
	private float _percentSlow; //Field offset: 0xF8
	[Header("Main sound settings")]
	public AudioClip turretActivSound; //Field offset: 0x100
	public AudioClip turretDeadSound; //Field offset: 0x108
	public AudioClip turretDeactivationSound; //Field offset: 0x110
	public AudioClip hitSound; //Field offset: 0x118
	[Header("Animation Settings")]
	public bool useIdleAnimation; //Field offset: 0x120
	[Header("Other")]
	public bool isCampaignTurret; //Field offset: 0x121
	public Renderer turretRenderer; //Field offset: 0x128
	public GameObject explosionAnimObj; //Field offset: 0x130
	public GameObject isEnemySprite; //Field offset: 0x138
	public Transform healthBar; //Field offset: 0x140
	public TextMesh nickLabel; //Field offset: 0x148
	public Material inactiveMaterial; //Field offset: 0x150
	public Animation animation; //Field offset: 0x158
	public bool setMaterialsForEnemy; //Field offset: 0x160
	public Material[] enemyMaterials; //Field offset: 0x168
	public GameObject workingSound; //Field offset: 0x170
	public GameObject workingParticle; //Field offset: 0x178
	protected bool 丝丝东丞丝丞丝世与; //Field offset: 0x180
	[HideInInspector]
	public bool isEnemyTurret; //Field offset: 0x181
	protected float 丈一丕丞一七丗丟丄; //Field offset: 0x184
	protected float 与万且万丁丝丘丂丛; //Field offset: 0x188
	private int 丛丟专丛丐万丑业丗; //Field offset: 0x18C
	private int 丞丂丅世丒上丞不不; //Field offset: 0x190
	private int 下丆一丑丒东丙与丟; //Field offset: 0x194
	private int 下丐东丅三丂丒丅丟; //Field offset: 0x198
	private int 丅丒与东三丞丙丘与; //Field offset: 0x19C
	private bool 上丐丏丝七丐且丑上; //Field offset: 0x1A0
	private BoxCollider 东丝丝丘丄一且丁丆; //Field offset: 0x1A8
	private bool 丄下丄丟下丏丂业下; //Field offset: 0x1B0
	public float destroyTurretTime; //Field offset: 0x1B4
	protected string 上丐东不丟丒丕一丁; //Field offset: 0x1B8
	private bool 丐丅三七东丅上丐丕; //Field offset: 0x1C0
	protected AudioSource 丁丒一丆七与丒丗丏; //Field offset: 0x1C8
	private string 丟丞丛丝丗上七丌丆; //Field offset: 0x1D0
	[CompilerGenerated]
	private int <丒丐东专丅丁与丂万>k__BackingField; //Field offset: 0x1D8
	protected Dictionary<丙丁丒丆万丕丝丕丞, float> 专三丙七丕丞丐丁丐; //Field offset: 0x1E0
	[SerializeField]
	private Material _material; //Field offset: 0x1E8
	private Material 丑且丐丆丛与丙丙丙; //Field offset: 0x1F0
	[SerializeField]
	private List<Renderer> _renderers; //Field offset: 0x1F8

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
		 get { } //Length: 111
	}

	public bool 丂上且不丟丟下上世
	{
		 get { } //Length: 3
	}

	public Vector3 七丈丌丅下丗丗东丁
	{
		 get { } //Length: 74
	}

	protected float 七世万丘且丞丕丅丏
	{
		 get { } //Length: 362
	}

	public float 七丙丑丄世丘丅丐丄
	{
		 get { } //Length: 26
	}

	protected float 丄且业丄业丑丗三丂
	{
		 get { } //Length: 26
	}

	public float 丆三丐专丅丟丅丙一
	{
		 get { } //Length: 7
	}

	public Transform 上丅不丆不丌丏丘丏
	{
		 get { } //Length: 35
	}

	public float 与丒七丞七丂不万且
	{
		 get { } //Length: 40
	}

	public Collider 丏不丙丆丞丕丞丏世
	{
		 get { } //Length: 8
	}

	private float 专丄不丞丑丂丐丞丟
	{
		 get { } //Length: 40
	}

	public Collider 专丈丑丗世专万丄丘
	{
		 get { } //Length: 8
	}

	public float 丕丘万丆丙丐丌丂丈
	{
		 get { } //Length: 114
	}

	protected float 丘与丅丅三丒丟丕丌
	{
		 get { } //Length: 7
	}

	public Collider 业丅且丄万专丂丛丝
	{
		 get { } //Length: 8
	}

	public TurretControllerScene() { }

	public override void Activate() { }

	public virtual void ApplyDamage(float 下丝七丗业丁丒三一, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅 = 0, string 东与丑三丅丘业世东 = "", int 丑东丑丝丞三丙与世 = 0, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐 = null) { }

	public override void AttackTargetRPC(bool 与丞丅丆丕丗下专丝 = false) { }

	protected virtual void Awake() { }

	public override void Deactivate() { }

	public void DeactivateDelayed() { }

	public Collider get_aimCollider() { }

	public Collider get_bodyAimCollider() { }

	public Vector3 get_currentTargetVelocity() { }

	public Collider get_headAimCollider() { }

	public float get_IgnoreRadius() { }

	public bool get_IsAiming() { }

	public bool get_isLivingTarget() { }

	public bool get_isTargetDead() { }

	public float get_maxHealth() { }

	[CompilerGenerated]
	public int get_moduleResistShownFrame() { }

	public float get_SplashRadius() { }

	public Transform get_targetTransform() { }

	public float get_TimeEffect() { }

	public Transform get_transform() { }

	public bool IsDead() { }

	public virtual bool IsEnemyTo(Player_move_c 丘丂三丕与丛东一业) { }

	protected virtual void LateUpdate() { }

	public void MeKill(string 丝不丟丛丅丂业丝业, int 丕丂下下东一下丆丝) { }

	public void MeKillRPC(int 丌下丑下丆丑且丙万) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	[CompilerGenerated]
	public void set_moduleResistShownFrame(int 丁丗世下七丒丑丏丒) { }

	protected virtual void Start() { }

	public virtual void StartDeactivate(bool 丟丅东丏丟丗丙业七) { }

	public void SynchHealth(float 下丘丕丏且七一万丛) { }

	protected virtual void Update() { }

	private void 一下丞丌与丑丛丑丈() { }

	protected float 丁一丑丝丄丂丒丑七() { }

	protected virtual void 丁与丌丟丅丒上丑丑() { }

	private void 丄丑丌丙丞上上下一() { }

	protected float 丆丂专丂丅上专七丏() { }

	protected virtual void 丈丙丁上与丂丑丝与() { }

	internal override void 三丝万丂下世丕丒丁(float 丛丁丈丗丘不丝丂丕, int 丌下丑下丆丑且丙万 = 0, 七丙丗专丂丆丙专丗 丙上丈业不东上与下 = 0) { }

	protected virtual void 下丑专丙丝下丐丄丘() { }

	protected bool 丌丂丝丂丘上丛丘专(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑) { }

	protected float 不丅丕专三丅丗丙不() { }

	private void 不专丄丆世丌不一丟() { }

	private float 丑与一上丟丕丄丕丑() { }

	protected void 丑且不上七与丗一丈(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑) { }

	private void 丗一丁丁丐丝丅与一() { }

	protected virtual void 丗丑一上上丁丄丌丛() { }

	[IteratorStateMachine(typeof(丁丞丗丁丈丑七丞丏))]
	protected IEnumerator 丗专丘丙丅丞东丗丕() { }

	protected virtual void 世世丏丌丘丕下专丂() { }

	protected virtual void 业七一丟且世丛七丘() { }

	protected virtual void 业丑丒丏丞丕不专不() { }

	[IteratorStateMachine(typeof(专丘丌一三东丟丞丕))]
	private IEnumerable 东丝一七丟专丌丒万(float 东丄三丑丁丁丌丏丙) { }

	internal override void 丝丐丙丆丁业丗丟世(byte 不丟丏丑丆丄丝丛丑, BaseEquipmentController 丈业丁丄业业上一万) { }

	private void 丞专丆丕丗不世不丁() { }

}
