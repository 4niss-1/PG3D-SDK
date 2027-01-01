//Type is in global namespace

internal sealed class DevDummyController : MonoBehaviour, 丙丁丒丆万丕丝丕丞, 业丘一丏下丏业丞丘, 丂与一丂丁丟丘丏丈, 丞丑丘下丗丞丏丕丟
{
	[CompilerGenerated]
	private sealed class 专丛丅世丗丙与业上 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DevDummyController <>4__this; //Field offset: 0x20
		public bool isPoison; //Field offset: 0x28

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
		public 专丛丅世丗丙与业上(int <>1__state) { }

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
	private Action<丅丙丈丙丅丝丙专丒> 三丆三下七丗丆丐丘; //Field offset: 0x20
	[CompilerGenerated]
	private Action<丂与一丂丁丟丘丏丈> 丛丌三丄丑丁丗丘丗; //Field offset: 0x28
	[CompilerGenerated]
	private Action<丆且下丄三一丆不丅> 丐丁丁丐丒上丂业丕; //Field offset: 0x30
	public Collider _aimCollider; //Field offset: 0x38
	public Collider _bodyAimCollider; //Field offset: 0x40
	public Collider _headAimCollider; //Field offset: 0x48
	public Animation _animation; //Field offset: 0x50
	private Collider 一丆丈万丁丄丕不丌; //Field offset: 0x58
	private SkinnedMeshRenderer 丂世丙业丘丟丐丗三; //Field offset: 0x60
	private Texture 上丌三东丝丈丂丅七; //Field offset: 0x68
	private float[] 丅东丏业丟一业丏丁; //Field offset: 0x70
	private int 且丆专一三丞丌万丝; //Field offset: 0x78
	[SerializeField]
	private Texture hitTexture; //Field offset: 0x80
	[SerializeField]
	private Texture poisonHitTexture; //Field offset: 0x88
	[SerializeField]
	private TextMesh damagesTextMesh; //Field offset: 0x90
	[SerializeField]
	private Transform healthBar; //Field offset: 0x98
	[SerializeField]
	private float healthOnRespawn; //Field offset: 0xA0
	[SerializeField]
	private float maxHitPoints; //Field offset: 0xA4
	[SerializeField]
	private int takenDamagesCapacity; //Field offset: 0xA8
	internal List<GameObject> 丛丒丘丛万世丁丑丐; //Field offset: 0xB0
	private readonly string 丙下丗丑且丟丆与丞; //Field offset: 0xB8
	private float 东丅丛世丁丌七东丌; //Field offset: 0xC0
	private string 丈丂一专万丟下丙丙; //Field offset: 0xC8
	public bool isFriendly; //Field offset: 0xD0
	[SerializeField]
	private bool needShowExplosion; //Field offset: 0xD1
	[SerializeField]
	private GameObject explosionGameObject; //Field offset: 0xD8
	[Header("Sniper Dummy")]
	[SerializeField]
	private bool _isSniperDummy; //Field offset: 0xE0
	[SerializeField]
	private float _timeForHide; //Field offset: 0xE4
	[SerializeField]
	private float _currentTimeForHide; //Field offset: 0xE8
	private bool 丙业丅业三万丕丈下; //Field offset: 0xEC
	[SerializeField]
	private bool _respawnAtStartPoint; //Field offset: 0xED
	[SerializeField]
	private MovingDummy _moveDummy; //Field offset: 0xF0
	[SerializeField]
	private bool DoNotTouchThis; //Field offset: 0xF8
	[SerializeField]
	private string _keyLocalizeName; //Field offset: 0x100
	[SerializeField]
	private Transform SumDamagesIndicationHolder; //Field offset: 0x108
	private Shader 业丏丙丕专丈三丈丝; //Field offset: 0x110
	private Shader 丑丕丑丞丛专丁丟专; //Field offset: 0x118
	[CompilerGenerated]
	private int <丒丐东专丅丁与丂万>k__BackingField; //Field offset: 0x120

	public event Action<丅丙丈丙丅丝丙专丒> 三丆三下七丗丆丐丘
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<丆且下丄三一丆不丅> 丐丁丁丐丒上丂业丕
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<丂与一丂丁丟丘丏丈> 丛丌三丄丑丁丗丘丗
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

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

	public Transform 丁丝丞业不丅七万专
	{
		 get { } //Length: 8
	}

	public bool 丂七丝丛丙且丙丕丅
	{
		 get { } //Length: 102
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
		 get { } //Length: 35
	}

	public Collider 丏不丙丆丞丕丞丏世
	{
		 get { } //Length: 5
	}

	public Collider 专丈丑丗世专万丄丘
	{
		 get { } //Length: 5
	}

	private bool 且丛业丈丕下丐丆丄
	{
		 get { } //Length: 133
	}

	public Collider 业丅且丄万专丂丛丝
	{
		 get { } //Length: 5
	}

	public float 业业一三与丝业丈下
	{
		 get { } //Length: 9
	}

	public Vector3 丟丝一丏一丌与丆丄
	{
		 get { } //Length: 86
	}

	public DevDummyController() { }

	[CompilerGenerated]
	public void add_OnDamagedByMe(Action<丅丙丈丙丅丝丙专丒> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnHealedByMe(Action<丆且下丄三一丆不丅> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnHidedFromView(Action<丂与一丂丁丟丘丏丈> 丁丗世下七丒丑丏丒) { }

	public void AddHealthFromWeaponOnline(丌七下丌丛丙与东丌 丕丏丛下与丕丅丈且) { }

	public void ApplyDamage(float 下丝七丗业丁丒三一, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅 = 0, string 东与丑三丅丘业世东 = "", int 丑东丑丝丞三丙与世 = 0, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐 = null) { }

	private void Awake() { }

	public Collider get_aimCollider() { }

	public Collider get_bodyAimCollider() { }

	public Vector3 get_currentTargetVelocity() { }

	public float get_DamageIndicationHeightOffset() { }

	public Collider get_headAimCollider() { }

	public bool get_IsAiming() { }

	public bool get_isLivingTarget() { }

	public bool get_isTargetDead() { }

	public float get_maxHealth() { }

	[CompilerGenerated]
	public int get_moduleResistShownFrame() { }

	public Vector3 get_MyTransformPosition() { }

	public Transform get_SumDamagesIndicatorPlaceHolder() { }

	public Transform get_targetTransform() { }

	public Transform get_transform() { }

	public bool IsDead() { }

	public bool IsEnemyTo(Player_move_c 丘丂三丕与丛东一业) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnDamagedByMe(Action<丅丙丈丙丅丝丙专丒> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnHealedByMe(Action<丆且下丄三一丆不丅> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnHidedFromView(Action<丂与一丂丁丟丘丏丈> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void set_moduleResistShownFrame(int 丁丗世下七丒丑丏丒) { }

	public void SetTexture(Texture 丗丑丁丄丒丂万不且) { }

	public void SetXRayShader(bool 业专丅专丂丙丘丁丐) { }

	private void Update() { }

	private void 丈丙且丏不上丟不丈() { }

	private void 三丞且专三丞丅丞丅(七丙丗专丂丆丙专丗 丗与丙丗丌丅且丌丗) { }

	private bool 丌丏丆丘丂丌丐丑丒() { }

	[IteratorStateMachine(typeof(专丛丅世丗丙与业上))]
	private IEnumerator 世丑七丌丁万丘丆世(bool 丕一丁不不七一丙丗) { }

}
