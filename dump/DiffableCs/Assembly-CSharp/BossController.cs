//Type is in global namespace

public sealed class BossController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丄丅七世丙丞业专丈 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BossController <>4__this; //Field offset: 0x20
		private int <rndDamagebleNumber>5__2; //Field offset: 0x28
		private FortEquipObject <damageable>5__3; //Field offset: 0x30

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
		public 丄丅七世丙丞业专丈(int <>1__state) { }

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
	private sealed class 丆万丝丂丝丌丄一丕 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BossController <>4__this; //Field offset: 0x20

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
		public 丆万丝丂丝丌丄一丕(int <>1__state) { }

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
	private sealed class 丈丒一七专世丘一丞 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BossController <>4__this; //Field offset: 0x20
		private float <elapsed>5__2; //Field offset: 0x28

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
		public 丈丒一七专世丘一丞(int <>1__state) { }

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

	private const float 三三丛万丞七丘与丘; //Field offset: 0x0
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
	private Dictionary<int, Transform> 丕世丁业三丐丙丘专; //Field offset: 0x80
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
	private bool 丞丞丆丗丝丁下丄丒; //Field offset: 0xB1
	private Transform 丄下丒丐丐丙上且丈; //Field offset: 0xB8
	private bool 丗丁世丁丝丘丕丛业; //Field offset: 0xC0
	private bool 丕上丂丗丒丆丌七丕; //Field offset: 0xC1
	[CompilerGenerated]
	private Action<string> 丗丛丕丆丅丝一丝上; //Field offset: 0xC8
	[CompilerGenerated]
	private Action 世下专丈与丅丛七丞; //Field offset: 0xD0

	public event Action<string> 丗丛丕丆丅丝一丝上
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public event Action 世下专丈与丅丛七丞
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public Transform 丄与东丌万丞与专万
	{
		 get { } //Length: 32
	}

	public float 且东不丙丑丂丗丌东
	{
		 get { } //Length: 46
	}

	public Transform 业丙丏东丘东丁一世
	{
		 get { } //Length: 8
	}

	public BossController() { }

	[CompilerGenerated]
	public void add_SetTurretMaxHealth(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_ShowBossTargetInUI(Action<string> 丁丗世下七丒丑丏丒) { }

	public void AddDamageable(int 丘丆东业丗丄三东丙, Transform 世一丆世丑丁丝丘丑) { }

	public Transform get_BossFinalPosition() { }

	public float get_BossHealth() { }

	public Transform get_BossTransform() { }

	[CompilerGenerated]
	public void remove_SetTurretMaxHealth(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_ShowBossTargetInUI(Action<string> 丁丗世下七丒丑丏丒) { }

	private void Start() { }

	private void Update() { }

	[CompilerGenerated]
	private int 丄丙丘丌丟丏东丐三() { }

	[IteratorStateMachine(typeof(丈丒一七专世丘一丞))]
	private IEnumerator 上上丄丙下与三专丗() { }

	[IteratorStateMachine(typeof(丄丅七世丙丞业专丈))]
	private IEnumerator 丐丈七丟丌专丂丞东() { }

	[IteratorStateMachine(typeof(丆万丝丂丝丌丄一丕))]
	private IEnumerator 丑丙丕丁丒业丘丟丐() { }

	private void 丟丈不丑丒丕七丘丞() { }

}
