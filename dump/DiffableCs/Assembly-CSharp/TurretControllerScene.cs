//Type is in global namespace

internal class TurretControllerScene : FortEquipObject, 专东与丐丛丈丌丏丙, 丑丁丏丝丗丁丛丈丈
{
	[CompilerGenerated]
	private sealed class 丐丐丗丗下下不丐与 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretControllerScene <>4__this; //Field offset: 0x30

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
		public 丐丐丗丗下下不丐与(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 世七丁一丟丐丙上丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurretControllerScene <>4__this; //Field offset: 0x20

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
		public 世七丁一丟丐丙上丘(int <>1__state) { }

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

	[SerializeField]
	protected float ignoreTargetRadius; //Field offset: 0xD8
	[Header("Additional damage settings")]
	[SerializeField]
	protected bool isMainGun; //Field offset: 0xDC
	[SerializeField]
	protected 世丆业三下丟一丙丈 typeDead; //Field offset: 0xE0
	[SerializeField]
	internal 万丅上丏丈世丙丝丗 poisonType; //Field offset: 0xE4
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
	protected bool 万一丒丕丌万丞下丒; //Field offset: 0x180
	[HideInInspector]
	public bool isEnemyTurret; //Field offset: 0x181
	protected float 丘丝丝丑丟丈七丆丈; //Field offset: 0x184
	protected float 东丏丟丁丁丌一东一; //Field offset: 0x188
	private int 与上丝上丌丑丂丝上; //Field offset: 0x18C
	private int 下丝丞不且丄丕一上; //Field offset: 0x190
	private int 丛丟丐东丘不丐丞丄; //Field offset: 0x194
	private int 丆与丟世丆丆丛下下; //Field offset: 0x198
	private int 与一且丂丈且丂丅业; //Field offset: 0x19C
	private bool 世下丂与丑三万丝世; //Field offset: 0x1A0
	private BoxCollider 万丟丟丑一丆丑丒丑; //Field offset: 0x1A8
	private bool 丄丌丈下丛丑且丌三; //Field offset: 0x1B0
	public float destroyTurretTime; //Field offset: 0x1B4
	protected string 丌三丝丂丅丘丗丂丙; //Field offset: 0x1B8
	private bool 丄丞一丑丘丑丙万丏; //Field offset: 0x1C0
	protected AudioSource 丅且丁一丗下丟丈丏; //Field offset: 0x1C8
	private string 七一丏与丈丗且丐丟; //Field offset: 0x1D0
	[CompilerGenerated]
	private int <丂丏丏丙丆丐丌丐丗>k__BackingField; //Field offset: 0x1D8
	protected Dictionary<专东与丐丛丈丌丏丙, Single> 丁丙七一丗丞一不丕; //Field offset: 0x1E0
	[SerializeField]
	private Material _material; //Field offset: 0x1E8
	private Material 下丁下丕不丗七与丅; //Field offset: 0x1F0
	[SerializeField]
	private List<Renderer> _renderers; //Field offset: 0x1F8

	public override bool 丂丑丏丛丟丛丒丄丌
	{
		 get { } //Length: 111
	}

	private float 七丐丈七丏丏丟丑丛
	{
		private get { } //Length: 40
	}

	public override Collider 万丆丌上丞丒丟丄业
	{
		 get { } //Length: 8
	}

	public float 丈丒丛丅丟丗丅丆丝
	{
		 get { } //Length: 114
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

	protected float 与且丁与东不丙丞不
	{
		 get { } //Length: 26
	}

	public override Vector3 丐上丝丅丒世三丕丛
	{
		 get { } //Length: 74
	}

	protected float 丐与丝东东下丛世下
	{
		 get { } //Length: 7
	}

	public float 丒丌丕丐丙丏丐专丑
	{
		 get { } //Length: 40
	}

	public float 且丄丘丐与丘七丑丅
	{
		 get { } //Length: 26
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
		 get { } //Length: 7
	}

	public override Collider 丝丄丌专且一东上且
	{
		 get { } //Length: 8
	}

	public override Transform 丞丈丗下上丕丈七丕
	{
		 get { } //Length: 35
	}

	protected float 丞下丘丄下与丙专专
	{
		 get { } //Length: 362
	}

	public TurretControllerScene() { }

	public virtual void Activate() { }

	public override void ApplyDamage(float 丟丄丒万专丙且丄丙, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛 = 0, string 丕丘专丝万丟丂丐丟 = "", int 丙丌丛万丏世丄与丁 = 0, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	public virtual void AttackTargetRPC(bool 专丗丂丂丐丝丙专下 = false) { }

	protected override void Awake() { }

	public virtual void Deactivate() { }

	public void DeactivateDelayed() { }

	public override Collider get_aimCollider() { }

	public override Collider get_bodyAimCollider() { }

	public override Vector3 get_currentTargetVelocity() { }

	public override Collider get_headAimCollider() { }

	public float get_IgnoreRadius() { }

	public override bool get_IsAiming() { }

	public override bool get_isLivingTarget() { }

	public override bool get_isTargetDead() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public float get_SplashRadius() { }

	public override Transform get_targetTransform() { }

	public float get_TimeEffect() { }

	public override Transform get_transform() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 且丈丂下万专丆丅丅) { }

	protected override void LateUpdate() { }

	public void MeKill(string 丛丌不丁三上丄丆七, int 丅一一业丂丂且东下) { }

	public void MeKillRPC(int 丞丛世世丏丗丙上不) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丒丂丐丘丂三丅丐丕) { }

	protected override void Start() { }

	public override void StartDeactivate(bool 丙丛丐且与下丒丐丗) { }

	public void SynchHealth(float 丌丞丒与丅万丛三丏) { }

	protected override void Update() { }

	private void 丁丈丆丗丂丗丄丙丂() { }

	protected override void 丁丘且丐上丟东丒丏() { }

	[IteratorStateMachine(typeof(丐丐丗丗下下不丐与))]
	private IEnumerable 丂世与丁丂丅不丅不(float 世专丏丘丌下业与丄) { }

	private float 七丙三丑丟丗东丄丁() { }

	protected float 丅一业丞丂且下不丑() { }

	protected override void 丆丁一不专专世丅万() { }

	private void 丆丆不丌世丏丝丂丅() { }

	protected float 三丒丟丛不世世丗世() { }

	protected bool 丏上丄丒业丑丂丕丒(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万) { }

	protected override void 丐上丐丘世丘丄丞丆() { }

	protected override void 丒三丘丆丛一东专丐() { }

	internal virtual void 丒丙丝上世丟丙丏丑(byte 丅丐丝与一丌丛丑丒, BaseEquipmentController 丕丌七丞下丙丞丅丐) { }

	private void 专业丟丅万世丅丆丕() { }

	protected override void 专丞世不丐丟丆一丆() { }

	protected void 丗业万丑丅七上一丕(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万) { }

	[IteratorStateMachine(typeof(世七丁一丟丐丙上丘))]
	protected IEnumerator 丙丄一一下下与三丝() { }

	protected override void 丙且丑且丅丒丟七丙() { }

	private void 业七丑丘与丆丝七与() { }

	protected float 东业三丕丐丆丑上上() { }

	protected override void 丝丁东万丌丟丄丝丄() { }

	private void 丞丘丏丏三丁丁不丞() { }

	internal virtual void 丞丞丈专东丈丝丕上(float 丝丑丑业不丞丑丌三, int 丞丛世世丏丗丙上不 = 0, 丟下丆三丈三丞丆三 下一丌丕丑丑丅与丅 = 0) { }

}
