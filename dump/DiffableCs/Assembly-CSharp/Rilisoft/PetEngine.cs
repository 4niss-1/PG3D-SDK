namespace Rilisoft;

internal class PetEngine : StateMachine<丘丌丁丏东丞丆丅丂>, 专东与丐丛丈丌丏丙, 丂丘东丈三丏专丈专, 丑丁丏丝丗丁丛丈丈, 三丅丂丒丈丗丅丅三
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Transform> <>9__205_0; //Field offset: 0x8
		public static Action<Transform> <>9__205_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void 丗一丘世东三世与丄(Transform t) { }

		internal void 世与业三丐下丁专东(Transform t) { }

	}

	internal class 丅东东万专东业丏丂 : 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂>
	{
		private bool 东丆丕丞丄丆丝丝丙; //Field offset: 0x20
		private PetEngine 丅丂上专丑业且丂业; //Field offset: 0x28

		public 丅东东万专东业丏丂(PetEngine 丅且下丛一丏世丗不) { }

		public virtual void In(丘丌丁丏东丞丆丅丂 万丗一且丒万丕七丘) { }

		public virtual void Out(丘丌丁丏东丞丆丅丂 七丁丟丄专万丆上万) { }

		public virtual void Update() { }

	}

	internal class 上丏丝丟一丈丏丏且 : 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂>
	{
		private PetEngine 丅丂上专丑业且丂业; //Field offset: 0x20

		public 上丏丝丟一丈丏丏且(PetEngine 丅且下丛一丏世丗不) { }

		public virtual void In(丘丌丁丏东丞丆丅丂 万丗一且丒万丕七丘) { }

		private void 丆且丌一丘丑下专且() { }

		private void 丗丘丘丏丁丘丘丗丅() { }

	}

	internal class 下上丏丑与世丁一丗 : 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂>
	{
		private float 丆丅丛丑丘丗丆东业; //Field offset: 0x20
		private float 东万丗三七且丑丐丗; //Field offset: 0x24
		private Transform 丈且且丙丞下丑丒一; //Field offset: 0x28
		private PetEngine 丅丂上专丑业且丂业; //Field offset: 0x30

		public 下上丏丑与世丁一丗(PetEngine 丅且下丛一丏世丗不) { }

		public virtual void In(丘丌丁丏东丞丆丅丂 万丗一且丒万丕七丘) { }

		public virtual void Out(丘丌丁丏东丞丆丅丂 七丁丟丄专万丆上万) { }

		public virtual void Update() { }

		private void 与三不丈三世与世丆() { }

	}

	[CompilerGenerated]
	private sealed class 丑业与丁与业业丗丒 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public PetEngine <>4__this; //Field offset: 0x28
		private IEnumerator<丘万世丅丂且万丐丅> <request>5__2; //Field offset: 0x30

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
		public 丑业与丁与业业丗丒(int <>1__state) { }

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

	internal class 丒丁丙丅万丌丁上丛 : 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂>
	{
		private PetEngine 丅丂上专丑业且丂业; //Field offset: 0x20

		public 丒丁丙丅万丌丁上丛(PetEngine 丅且下丛一丏世丗不) { }

		public virtual void In(丘丌丁丏东丞丆丅丂 万丗一且丒万丕七丘) { }

		public virtual void Update() { }

	}

	[CompilerGenerated]
	private sealed class 丒丑上世丐丕丒且丒 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public PetEngine <>4__this; //Field offset: 0x28
		private Action applyDamage; //Field offset: 0x30
		public Action <>3__applyDamage; //Field offset: 0x38
		private CancellationToken token; //Field offset: 0x40
		public CancellationToken <>3__token; //Field offset: 0x48
		private float <partTime>5__2; //Field offset: 0x50
		private int <hitsElapsed>5__3; //Field offset: 0x54
		private WaitForSeconds <waitForSeconds>5__4; //Field offset: 0x58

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
		public 丒丑上世丐丕丒且丒(int <>1__state) { }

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
	private sealed class 且丈丛丘丄丗一万且 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public PetEngine <>4__this; //Field offset: 0x28
		private float <timeLeft>5__2; //Field offset: 0x30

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
		public 且丈丛丘丄丗一万且(int <>1__state) { }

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
	private sealed class 丙丑丞丁丑不东专丅
	{
		public PetEngine <>4__this; //Field offset: 0x10
		public float attackDamage; //Field offset: 0x18
		public 专东与丐丛丈丌丏丙 damageable; //Field offset: 0x20
		public bool isCrit; //Field offset: 0x28

		public 丙丑丞丁丑不东专丅() { }

		internal void 丙东丛七丞丟丕丏丘() { }

	}

	internal class 业丛丗丕丏丅丝上丘 : 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂>
	{
		private PetEngine 丅丂上专丑业且丂业; //Field offset: 0x20

		public 业丛丗丕丏丅丝上丘(PetEngine 丅且下丛一丏世丗不) { }

		public virtual void In(丘丌丁丏东丞丆丅丂 万丗一且丒万丕七丘) { }

		public virtual void Out(丘丌丁丏东丞丆丅丂 七丁丟丄专万丆上万) { }

		public virtual void Update() { }

	}

	[CompilerGenerated]
	private sealed class 丛丅丒丏丘业丗世七
	{
		public bool animationPlaying; //Field offset: 0x10

		public 丛丅丒丏丘业丗世七() { }

		internal void 上专丕东专且专专丞() { }

		internal bool 丌丘业三丄三丙丝世() { }

	}

	[CompilerGenerated]
	private sealed class 丛丐三上上丌丟丝丑 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float runAfterSecs; //Field offset: 0x24
		public float <>3__runAfterSecs; //Field offset: 0x28
		private Action act; //Field offset: 0x30
		public Action <>3__act; //Field offset: 0x38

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
		public 丛丐三上上丌丟丝丑(int <>1__state) { }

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

	private const float 丒一东丅丗与上丟丐; //Field offset: 0x0
	internal 丑丁丏丝丗丁丛丈丈 与不东三七丝丛万丝; //Field offset: 0x70
	private GameObject 丂业与丄丌丕丌东丞; //Field offset: 0x78
	[SerializeField]
	internal bool isPetStone; //Field offset: 0x80
	[丟世世三下一七丆丄]
	private 丟丞专丕丕与三三业 东且三丐专不丕丘丆; //Field offset: 0x88
	internal string 丂丆丝专丞三丏丅万; //Field offset: 0x90
	[SerializeField]
	protected PetInfo _info; //Field offset: 0x98
	[SerializeField]
	public Transform _lookPoint; //Field offset: 0xA0
	[SerializeField]
	public PetEffectHandler EffectShow; //Field offset: 0xA8
	[SerializeField]
	public PetEffectHandler EffectHide; //Field offset: 0xB0
	[SerializeField]
	private ObjectsActivatorManager attackEffects; //Field offset: 0xB8
	[SerializeField]
	protected float PlayProfileAnimationAfterSecs; //Field offset: 0xC0
	[Range(0, 1)]
	[SerializeField]
	protected float ToRunSpeedPercent; //Field offset: 0xC4
	protected bool 一丌丒丕丂丞世三丗; //Field offset: 0xC8
	internal NavMeshAgent 一丅三且丏丝丞丈丌; //Field offset: 0xD0
	public List<PetAnimation> Animations; //Field offset: 0xD8
	[Header("-== Sounds ==-")]
	public AudioClip ClipWalk; //Field offset: 0xE0
	public AudioClip ClipAttack; //Field offset: 0xE8
	public AudioClip ClipReceiveDamage; //Field offset: 0xF0
	public AudioClip ClipDeath; //Field offset: 0xF8
	public AudioClip ClipTap; //Field offset: 0x100
	[SerializeField]
	[Tooltip("Проигрывает звук атаки в начале анимации, если не отмечено, то по ивенту Custom1")]
	private bool _playAttackSoundFromStart; //Field offset: 0x108
	[Header("-== from script setted ==-")]
	[SerializeField]
	[丟世世三下一七丆丄]
	private Player_move_c _owner; //Field offset: 0x110
	[丟世世三下一七丆丄]
	protected Transform 业丅丌丝东丕丈丗丙; //Field offset: 0x118
	[丟世世三下一七丆丄]
	protected Player_move_c 丅丄七丈丟与丌专丒; //Field offset: 0x120
	protected TargetScanner 丈东万丟丞业丅世三; //Field offset: 0x128
	public Collider BodyCollider; //Field offset: 0x130
	public Collider HeadCollider; //Field offset: 0x138
	internal Transform 丆丈丟下丏丗下丟下; //Field offset: 0x140
	[丟世世三下一七丆丄]
	protected NetworkPetEngineSynch 世三一万三丐丗上丒; //Field offset: 0x148
	[SerializeField]
	[丟世世三下一七丆丄]
	private GameObject _model; //Field offset: 0x150
	[SerializeField]
	[丟世世三下一七丆丄]
	private Animation _animator; //Field offset: 0x158
	[SerializeField]
	[丟世世三下一七丆丄]
	private AnimationHandler _animationHandler; //Field offset: 0x160
	[SerializeField]
	[丟世世三下一七丆丄]
	private PetHighlightComponent _highlightComponentComponentValue; //Field offset: 0x168
	[CompilerGenerated]
	private bool <丞丈三丟丄丘丆丛丁>k__BackingField; //Field offset: 0x170
	[SerializeField]
	[丟世世三下一七丆丄]
	private bool _isMine; //Field offset: 0x171
	public PhotonView photonView; //Field offset: 0x178
	private AdvancedEffects 丞丅三丑丐丄三丝丅; //Field offset: 0x180
	private float 丂丑丗下丄世业且与; //Field offset: 0x188
	[SerializeField]
	[丟世世三下一七丆丄]
	private float _immortalStartTime; //Field offset: 0x18C
	private PetHealingComponent 一丙丗专丐丙业上不; //Field offset: 0x190
	[丟世世三下一七丆丄]
	internal bool 丌与世业丕丙丆丁业; //Field offset: 0x198
	[CompilerGenerated]
	private int <丂丏丏丙丆丐丌丐丗>k__BackingField; //Field offset: 0x19C
	[SerializeField]
	[丟世世三下一七丆丄]
	private PetAnimation _currAnimation; //Field offset: 0x1A0
	[SerializeField]
	private bool NOT_SCALE_ANIMS; //Field offset: 0x1A8
	private bool 丑三丕丘丈下丕丕与; //Field offset: 0x1A9
	[SerializeField]
	[丟世世三下一七丆丄]
	private float _stayTime; //Field offset: 0x1AC
	[CompilerGenerated]
	private bool <丙丈丛东丒丈丙业万>k__BackingField; //Field offset: 0x1B0
	protected Nullable<Vector3> 丝丈丝丅丏丏不丗且; //Field offset: 0x1B4
	[SerializeField]
	[丟世世三下一七丆丄]
	private float _acceleration; //Field offset: 0x1C4
	[SerializeField]
	[丟世世三下一七丆丄]
	private float _speed; //Field offset: 0x1C8
	private float 丙一丝专三世丞丄三; //Field offset: 0x1CC
	private float 一丑丏丐丑丂丙丛下; //Field offset: 0x1D0
	private Vector3 丁七不丙与与丅丕丑; //Field offset: 0x1D4
	[CompilerGenerated]
	private Vector3 <七丐丛丂三不不专下>k__BackingField; //Field offset: 0x1E0
	private bool 丝丙丟丛丂与丑丒业; //Field offset: 0x1EC
	private float 世丘三专丟丄一丒丈; //Field offset: 0x1F0
	private CancellationTokenSource 世不丐丈世丁丁丗与; //Field offset: 0x1F8
	[CompilerGenerated]
	private bool <丈三与丟丐丟与丑丄>k__BackingField; //Field offset: 0x200
	private Coroutine 丛丐七丁专三丄丁丄; //Field offset: 0x208
	private Coroutine 三丝与丟与丟丆丑专; //Field offset: 0x210
	private bool 丝且丐丒业与世丏与; //Field offset: 0x218
	private AudioSource 业业丏丟丙三且丅丟; //Field offset: 0x220
	private AudioSource 丗专东丛丘丟丂下丄; //Field offset: 0x228
	protected bool 上丂丒三丝世丕丝且; //Field offset: 0x230

	internal override Vector3 一丈下三丄丛世丏七
	{
		internal get { } //Length: 74
	}

	internal bool 一下业三且丁丐丛丅
	{
		internal get { } //Length: 19
	}

	internal PetInfo 丁丈丒不东丟丗丏丄
	{
		internal get { } //Length: 8
	}

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 丁下专丏丞丘万丏世
	{
		 get { } //Length: 137
	}

	internal bool 丁丐丛丏下丛丑与业
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	protected bool 丁丝丑且丘不丌丘七
	{
		 get { } //Length: 68
	}

	public override bool 丂丑丏丛丟丛丒丄丌
	{
		 get { } //Length: 3
	}

	internal bool 丄丅且丐丞丄业业且
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 丅丌丅丙丁不丌丂与
	{
		 get { } //Length: 137
	}

	internal float 丆三上七专七丟东七
	{
		internal get { } //Length: 293
	}

	public override Collider 万丆丌上丞丒丟丄业
	{
		 get { } //Length: 8
	}

	internal AudioSource 三上丑丆且丆东丂与
	{
		internal get { } //Length: 176
	}

	protected TargetScanner 三与万上丟丞丌丅万
	{
		 get { } //Length: 169
	}

	protected override Nullable<Vector3> 上三专三丒且丏丛丐
	{
		 get { } //Length: 215
	}

	public override int 上丏丒三且丐丕丄三
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal override bool 下万下三丝丞丟一丆
	{
		internal get { } //Length: 3
	}

	public override Collider 下万丝专丁且三世丁
	{
		 get { } //Length: 8
	}

	internal bool 丌丁一丟丕丑业丈丟
	{
		internal get { } //Length: 8
	}

	public override Transform 丌丁丘丁与丞丅上三
	{
		 get { } //Length: 35
	}

	internal float 丌丅丕丒丄丄专丘七
	{
		internal get { } //Length: 32
		internal set { } //Length: 84
	}

	internal bool 丌上丄且丈丅专三丞
	{
		internal get { } //Length: 18
		internal set { } //Length: 51
	}

	internal float 丌丙专丛东丘丆万七
	{
		internal get { } //Length: 312
	}

	internal float 与丈不下丒不丅丌丑
	{
		internal get { } //Length: 119
	}

	internal float 与不丁三丞丝三丗且
	{
		internal get { } //Length: 9
		private set { } //Length: 9
	}

	internal float 与业与丁不丄三一丂
	{
		internal get { } //Length: 9
		private set { } //Length: 9
	}

	public override Vector3 丐上丝丅丒世三丕丛
	{
		 get { } //Length: 25
	}

	internal AudioSource 丑万下万丛丅三丘三
	{
		internal get { } //Length: 176
	}

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 丑丛世丛丅丂丗丒东
	{
		 get { } //Length: 3
	}

	private PetHighlightComponent 专丈丆丁丙丁万下丕
	{
		private get { } //Length: 173
	}

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 专上丙丑丕丌业丆丕
	{
		 get { } //Length: 137
	}

	internal bool 专丞丁丌丆东业丄丗
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 丗丄七三丆丄丆下丈
	{
		 get { } //Length: 3
	}

	internal Animation 丗丐丂一丛世一丛丝
	{
		internal get { } //Length: 173
	}

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 且丒专万业丘与世丛
	{
		 get { } //Length: 137
	}

	internal bool 世七丟丂丗丏且丒且
	{
		internal get { } //Length: 42
	}

	public override bool 世且不丏丌万东丁丒
	{
		 get { } //Length: 3
	}

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 丘丁丘上七丟丌丂专
	{
		 get { } //Length: 137
	}

	internal Player_move_c 丘丕丂丑丐专三丝且
	{
		internal get { } //Length: 8
		private set { } //Length: 19
	}

	public override bool 丙七丛丁丕丙丙世不
	{
		 get { } //Length: 3
	}

	internal AnimationHandler 业丗东丁丗丘上丞不
	{
		internal get { } //Length: 173
	}

	public override float 业丘七业专丝东丕丏
	{
		 get { } //Length: 32
	}

	internal GameObject 丛一丝丘丕且与一丒
	{
		internal get { } //Length: 470
	}

	internal bool 丛丄丒业丌万丁丟不
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal Vector3 丛丅丐一不丄丛专与
	{
		[CompilerGenerated]
		internal get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	internal float 东丌与丂丛丝丑丛丙
	{
		internal get { } //Length: 181
	}

	private float 东丏丈且一丏丏世不
	{
		private get { } //Length: 67
	}

	public override Collider 丝丄丌专且一东上且
	{
		 get { } //Length: 8
	}

	public override Transform 丞丈丗下上丕丈七丕
	{
		 get { } //Length: 35
	}

	internal float 丟丂丞丁一丄丒丙东
	{
		internal get { } //Length: 9
		private set { } //Length: 9
	}

	internal PetEngine() { }

	public override void AddHealthFromWeaponOnline(丅且丂丄丏丏丗七丈 丏丐丘万三丄丟丂世) { }

	public override void ApplyDamage(float 丟丄丒万专丙且丄丙, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛 = 0, string 丕丘专丝万丟丂丐丟 = "", int 丙丌丛万丏世丄与丁 = 0, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	protected override void Awake() { }

	public override float CalculateSpeedMultyplierByDistance() { }

	internal void Destroy() { }

	public override Collider get_aimCollider() { }

	public override Collider get_bodyAimCollider() { }

	internal override bool get_CanMoveToPlayer() { }

	public override Vector3 get_currentTargetVelocity() { }

	public override Collider get_headAimCollider() { }

	public override bool get_IsAiming() { }

	public override bool get_isLivingTarget() { }

	public override bool get_isTargetDead() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	internal override Vector3 get_MovePosition() { }

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> get_MoveToOwnerState() { }

	protected override Nullable<Vector3> get_MoveToTargetPosition() { }

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> get_MoveToTargetState() { }

	public override Transform get_targetTransform() { }

	public override Transform get_transform() { }

	public float GetGamePlayForBaseGamePlay(int 丕世世丄下一丂且丝, int 丑且丑丛丗丐丛丘丂) { }

	public override void HideModel() { }

	protected override void InitSM() { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 且丈丂下万专丆丅丅) { }

	public void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	protected void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丒丂丐丘丂三丅丐丕) { }

	public override void SetCollidersEnabled(bool 丂丟丞丑与丁丘丟一) { }

	private void SetTarget() { }

	public override void ShowModel() { }

	private void Start() { }

	public override void StopEngine() { }

	protected override void Update() { }

	protected override void WarpToOwner() { }

	internal bool 一丆三丕丟丅丟丗下() { }

	internal float 一专丟丘丒丟三且丂() { }

	[CompilerGenerated]
	internal void 一世丗丑丌一丕丙专(bool 丒丂丐丘丂三丅丐丕) { }

	protected TargetScanner 丁万丙东丏丟下丄丘() { }

	internal float 丁丌不与丙丙丕东万() { }

	protected void 丂且且丄丘丕丆丆丅(string 专万上丆丕丛丐丐丕) { }

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 七一三丆丈丆丑业专() { }

	internal PetInfo 丄丒丑丙世不世丏不() { }

	protected bool 丅丄业丗世下世丟三() { }

	[IteratorStateMachine(typeof(丒丑上世丐丕丒且丒))]
	protected IEnumerable 丅三世丞丟下丝丁下(Action 专丞七丒丟丙丛一丂, CancellationToken 丏丙七丙丘与丅丏不) { }

	internal GameObject 丅上与丏丂三丟丝且() { }

	internal void 丅下且丑丄丈丂业专(AudioClip 丆世丑丛丄丂丐上七) { }

	internal void 丅丛下丙与丅丕且丘() { }

	internal bool 丆丂三丝丑丟丌万丌() { }

	internal float 丆上与东上且丅丘与() { }

	private void 丆丌丆丒下三七丟三(float 丒丂丐丘丂三丅丐丕) { }

	internal void 丆丛丁丂东丕丑与丄(string 丅丐丝与一丌丛丑丒) { }

	private void 丆丝专丅东丈世世世() { }

	internal string 万丌丙丛丆丟丕东丏(丐上万丄业丑东且丟 丟丆丆丐丝丙万丑且) { }

	private float 万丏丞丆丈丝丞丕东() { }

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 万丙丌丒丞丘丙不三() { }

	internal void 丈丂丞丆丁东丘丒专(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丈丆丘丛丑丌东丟丛() { }

	[CompilerGenerated]
	private void 丈三丑一丙世与丞丝(bool 丒丂丐丘丂三丅丐丕) { }

	internal AnimationHandler 三万丝下丟丈下丌丅() { }

	internal void 三丟世丐丛丒丏丏丂(bool 丒丂丐丘丂三丅丐丕) { }

	private void 上丙丙丏业丐丁上丗(int 丞丛世世丏丗丙上不) { }

	private void 下一与丁且且不下不(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal Vector3 下七万一丛七世丝下() { }

	internal AudioSource 下丕不丑与丆业丏丐() { }

	private void 下东不丗丘丞丘丝丑(float 丌丞丒与丅万丛三丏) { }

	[CompilerGenerated]
	private void 丌丂丘丗丙且丕丆丂(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丌丈丘万业七丞丆丌() { }

	internal void 丌且三丕业丏丁丁丂() { }

	internal float 不丂世业世一丆丏丁() { }

	[CompilerGenerated]
	internal bool 不专一且与丛丘丙七() { }

	private void 与丁丆丂专丗专丑丅(string 专万上丆丕丛丐丐丕) { }

	private void 与丄丆丐一丁丝万丅() { }

	private void 与丅丒三世丐业丏丂(float 丒丂丐丘丂三丅丐丕) { }

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 与丏且丑且下业丏丛() { }

	internal void 与丏业丏且专丁丟丞(丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, int 丞丛世世丏丗丙上不) { }

	internal float 与丘丘丈一丟丞业不() { }

	internal float 丏且丐丛不三丅丕丝() { }

	internal override void 丏业丗丛且世丈丕丙(丐上万丄业丑东且丟 三东丂丑三丐业丕丆) { }

	protected void 丏丟丟丒上丌丙东丗(float 万丅丘丅丑一专丙丐) { }

	internal Player_move_c 丐七丑丁丅世丏丂丈() { }

	internal void 丐万丅三丐丗丐丕丗(float 丒丂丐丘丂三丅丐丕) { }

	internal float 丐丘丁丒上丅丄丆且() { }

	internal bool 丐丘与一三丘上万七() { }

	[CompilerGenerated]
	internal bool 丑丈业丂专不丗万不() { }

	internal float 丑不丞三丘与丏丟不(丐上万丄业丑东且丟 三东丂丑三丐业丕丆) { }

	internal float 丑不丞三丘与丏丟不(string 丌丕丁丒不丁一丕上) { }

	private void 丒一专业三丕丏业丑(float 丟丄丒万专丙且丄丙, int 丞丛世世丏丗丙上不) { }

	[CompilerGenerated]
	internal bool 丒丆丒丗丛丅东丌丙() { }

	private void 丒下上丄丝丙丁上下(Player_move_c 丒丂丐丘丂三丅丐丕) { }

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 丒下丌且业丞丆万丏() { }

	protected bool 丒丌下业丁东丅万丑(丐上万丄业丑东且丟 三东丂丑三丐业丕丆) { }

	protected override 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> 丒丑东丆七丘丈丛丘() { }

	[IteratorStateMachine(typeof(丛丐三上上丌丟丝丑))]
	private IEnumerable 丒且一丂丁丑万下七(float 丛丞丑上丑丞一专且, Action 丒一丅丁下丗丞丒与) { }

	internal Animation 丒且丁丌丌万七且且() { }

	internal bool 专万丞与不上下下专() { }

	internal AudioSource 专丒丐万丌上七上丗() { }

	private PetHighlightComponent 丗丄丛上业业丐不丂() { }

	protected bool 丗世丑丛下丁丑丐丌(GameObject 丗丛与丝丂丟业上丗, float 丂不东一丟丁丁丛丗 = 200) { }

	private void 丗丛丂丗专业丟丅丒(string 下且丈丈丏一丁上且, bool 专丅专一不丁一世下, bool 不丙丂丞丏丅丕丗与) { }

	internal void 丗东丆丛丁一业丆丏(float 且一丌与一丈丙且丟, string 丕丘专丝万丟丂丐丟) { }

	internal float 且丈丆丑东三丅且丏() { }

	internal void 且丕上万万丁东丂世() { }

	internal PetAnimation 世万丞丐丁丈丛丘一(丐上万丄业丑东且丟 丟丆丆丐丝丙万丑且) { }

	protected void 世丙丙东丐丏丅丞与() { }

	[CompilerGenerated]
	private void 世丝丛丅且下丗丈业() { }

	internal 丐上万丄业丑东且丟 世丟丝丝丛丒三一丄() { }

	internal bool 丘丄下丅丛不丅丅丐() { }

	internal float 丘丅丅丐丙七世丑丘(float 专丆丑丒三丑三丕丞) { }

	private void 丘丅丏且丐丑丝丝丅() { }

	protected void 丘与丈一丞与万丆丌(Transform 下丟世不一丐上丂丛) { }

	protected bool 丘业丟下世丈与丈丄(Vector3 丒不丈业丐丅专丟下, Vector3 丈与丞丟专丙丐丐丌, float 丕丑丄东丒丅丛丞丝) { }

	[IteratorStateMachine(typeof(丑业与丁与业业丗丒))]
	private IEnumerable 丘丝业世丟丅丈且丈() { }

	internal bool 业下丌丙下业丑东专() { }

	[CompilerGenerated]
	private void 业丑三丁业业丁丅丝(Vector3 丒丂丐丘丂三丅丐丕) { }

	internal void 业丙丞一丗丆丛专东() { }

	internal void 丛上丐丏专丘不三丞(float 丟丄丒万专丙且丄丙, int 丞丛世世丏丗丙上不 = 0) { }

	protected void 丛丌丙丞且丟专三丈() { }

	[IteratorStateMachine(typeof(且丈丛丘丄丗一万且))]
	private IEnumerable 丛丘世七丝世丅丅丐() { }

	internal void 丞丏下丌七丁丒丝丂(float 丛丞丑上丑丞一专且, Action 丒一丅丁下丗丞丒与) { }

	protected void 丟丐丂丝丑丌丛丐丏() { }

	private void 丟丛丛丄丞不丝与丞() { }

}
