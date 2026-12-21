//Type is in global namespace

public sealed class BossController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丐业丄世东丏且丁丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BossController <>4__this; //Field offset: 0x20
		private float <elapsed>5__2; //Field offset: 0x28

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
		public 丐业丄世东丏且丁丌(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 且丐上丆丗丈专丏上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BossController <>4__this; //Field offset: 0x20
		private int <rndDamagebleNumber>5__2; //Field offset: 0x28
		private FortEquipObject <damageable>5__3; //Field offset: 0x30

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
		public 且丐上丆丗丈专丏上(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丘业丟七万世丙东不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BossController <>4__this; //Field offset: 0x20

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
		public 丘业丟七万世丙东不(int <>1__state) { }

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

	private const float 丄业丕丄丘一东丒丙; //Field offset: 0x0
	public const string TurretTarget; //Field offset: 0x0
	public const string BaseTarget; //Field offset: 0x0
	[SerializeField]
	private GameObject turretDamageEffect; //Field offset: 0x50
	[SerializeField]
	private GameObject shieldDamageEffect; //Field offset: 0x58
	[SerializeField]
	private GameObject shieldDamageEffectSecondPhase; //Field offset: 0x60
	[Header("Second phase")]
	public bool isSecondPhase; //Field offset: 0x68
	public float secondPhaseBossHP; //Field offset: 0x6C
	public float secondPhaseDamageRadius; //Field offset: 0x70
	public float idleDelay; //Field offset: 0x74
	public float duration; //Field offset: 0x78
	private Dictionary<Int32, Transform> 丐丈丅丆且丄丆丁丙; //Field offset: 0x80
	[SerializeField]
	private CampaignPartBase baseTransform; //Field offset: 0x88
	[SerializeField]
	private ShootingBot shootingBot; //Field offset: 0x90
	[SerializeField]
	private BotAiController bossAIController; //Field offset: 0x98
	[SerializeField]
	private Transform bossStartPosition; //Field offset: 0xA0
	[SerializeField]
	private Transform bossFinalPosition; //Field offset: 0xA8
	[SerializeField]
	private bool lockVerticalRotation; //Field offset: 0xB0
	private bool 丐丒丅丁丁上丘丄丘; //Field offset: 0xB1
	private Transform 丈丝丞丌丌丛丈丘七; //Field offset: 0xB8
	private bool 东丂丛丆不丈一丕丒; //Field offset: 0xC0
	private bool 丗业与七丘业丘世且; //Field offset: 0xC1
	[CompilerGenerated]
	private Action<String> 不丕丄丌丛丄丘一丏; //Field offset: 0xC8
	[CompilerGenerated]
	private Action 上且丆上下丆三上丕; //Field offset: 0xD0

	public event Action 上且丆上下丆三上丕
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action<String> 不丕丄丌丛丄丘一丏
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public Transform 下不三丑世且上丂丆
	{
		 get { } //Length: 8
	}

	public float 且丂丘丄下专丐丄丑
	{
		 get { } //Length: 46
	}

	public Transform 且丛丆万丆专上丌业
	{
		 get { } //Length: 32
	}

	public BossController() { }

	[CompilerGenerated]
	public void add_SetTurretMaxHealth(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_ShowBossTargetInUI(Action<String> 丒丂丐丘丂三丅丐丕) { }

	public void AddDamageable(int 丝下丟丄丄下三丛丏, Transform 丈丑丙业上丘丗七万) { }

	public Transform get_BossFinalPosition() { }

	public float get_BossHealth() { }

	public Transform get_BossTransform() { }

	[CompilerGenerated]
	public void remove_SetTurretMaxHealth(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_ShowBossTargetInUI(Action<String> 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丘业丟七万世丙东不))]
	private IEnumerator 丏丞业丁丆不万丒一() { }

	[IteratorStateMachine(typeof(且丐上丆丗丈专丏上))]
	private IEnumerator 专丂丏世丒丈东丛丙() { }

	[IteratorStateMachine(typeof(丐业丄世东丏且丁丌))]
	private IEnumerator 丕专业东上丙与丐丟() { }

	private void 丛丌丑丄丁丄专丕上() { }

	[CompilerGenerated]
	private int 丞专丐丛业丞业丆丁() { }

}
