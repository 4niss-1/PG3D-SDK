//Type is in global namespace

internal sealed class FortSpawnMob : FortEquipObject, 专东与丐丛丈丌丏丙
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<BaseBot> <>9__23_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 业丒且丛丗丏丅七一(BaseBot x) { }

	}

	[CompilerGenerated]
	private sealed class 业丗丒丈丟丞丞丙丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortSpawnMob <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 业丗丒丈丟丞丞丙丐(int <>1__state) { }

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

	private const string 丗丅丂丝丞与丛丕丙; //Field offset: 0x0
	[SerializeField]
	internal List<String> _spawnBot; //Field offset: 0xD8
	public int maxCountSpawnMob; //Field offset: 0xE0
	public float timeForSpawnMob; //Field offset: 0xE4
	[SerializeField]
	private float _patrolRadius; //Field offset: 0xE8
	private List<BaseBot> 万三丈丁丞丐丙世上; //Field offset: 0xF0
	public bool isEnemy; //Field offset: 0xF8
	public GameObject isEnemySprite; //Field offset: 0x100
	public Transform healthBar; //Field offset: 0x108
	public TextMesh nickLabel; //Field offset: 0x110
	private int 与一且丂丈且丂丅业; //Field offset: 0x118
	private Coroutine 丗丞东丕丑丙丛丂丐; //Field offset: 0x120
	[SerializeField]
	private Transform _pointSpawn; //Field offset: 0x128
	private string 七一丏与丈丗且丐丟; //Field offset: 0x130
	[CompilerGenerated]
	private int <丂丏丏丙丆丐丌丐丗>k__BackingField; //Field offset: 0x138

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

	public override bool 丙七丛丁丕丙丙世不
	{
		 get { } //Length: 3
	}

	public override float 业丘七业专丝东丕丏
	{
		 get { } //Length: 7
	}

	public FortSpawnMob() { }

	public override void ApplyDamage(float 丟丄丒万专丙且丄丙, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛 = 0, string 丕丘专丝万丟丂丐丟 = "", int 丙丌丛万丏世丄与丁 = 0, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	private void Awake() { }

	public override bool get_isLivingTarget() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_transform() { }

	public float GetGamePlayForBaseGamePlay(int 丕世世丄下一丂且丝, int 丑且丑丛丗丐丛丘丂) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 且丈丂下万专丆丅丅) { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	private void Update() { }

	internal void 万万下三丟丛丅东丂() { }

	private void 丌丅丛丒上丏丐三丆() { }

	private void 丏世与万丟与丁业丏(BotAiController 上丗丞丂万一丞丑丗) { }

	private void 丑丞丛业一丒丁丐丑(string 丐专丕丟丟一丞丌万) { }

	[IteratorStateMachine(typeof(业丗丒丈丟丞丞丙丐))]
	private IEnumerator 丒丄不丐丂丈丗丑丂() { }

	internal virtual void 丒丙丝上世丟丙丏丑(byte 丅丐丝与一丌丛丑丒, BaseEquipmentController 丕丌七丞下丙丞丅丐) { }

	private void 丒丙丟世丘丛丟丛万(BotAiController 上丗丞丂万一丞丑丗) { }

	internal bool 世丈丞丘一专丞丆丁(string 丐专丕丟丟一丞丌万) { }

	private void 丙丑与丌不上丁丛丒(BotAiController 上丗丞丂万一丞丑丗) { }

	private void 业七丑丘与丆丝七与() { }

	private void 丞世丁且上丐丘丌万() { }

	internal virtual void 丞丞丈专东丈丝丕上(float 丝丑丑业不丞丑丌三, int 丞丛世世丏丗丙上不 = 0, 丟下丆三丈三丞丆三 下一丌丕丑丑丅与丅 = 0) { }

}
