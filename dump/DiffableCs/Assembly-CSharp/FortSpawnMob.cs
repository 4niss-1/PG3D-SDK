//Type is in global namespace

internal sealed class FortSpawnMob : FortEquipObject, 丙丁丒丆万丕丝丕丞
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<BaseBot> <>9__23_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丐一丅丙东丌丟丈丝(BaseBot x) { }

	}

	[CompilerGenerated]
	private sealed class 丄丞丟丒世七专丈丒 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortSpawnMob <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 丄丞丟丒世七专丈丒(int <>1__state) { }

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

	private const string 丒东丞丑丑丌丌专三; //Field offset: 0x0
	[SerializeField]
	internal List<string> _spawnBot; //Field offset: 0xD8
	public int maxCountSpawnMob; //Field offset: 0xE0
	public float timeForSpawnMob; //Field offset: 0xE4
	[SerializeField]
	private float _patrolRadius; //Field offset: 0xE8
	private List<BaseBot> 丒丟七世丅丄丟丆万; //Field offset: 0xF0
	public bool isEnemy; //Field offset: 0xF8
	public GameObject isEnemySprite; //Field offset: 0x100
	public Transform healthBar; //Field offset: 0x108
	public TextMesh nickLabel; //Field offset: 0x110
	private int 丅丒与东三丞丙丘与; //Field offset: 0x118
	private Coroutine 上丈上丒业上丏丑丐; //Field offset: 0x120
	[SerializeField]
	private Transform _pointSpawn; //Field offset: 0x128
	private string 丟丞丛丝丗上七丌丆; //Field offset: 0x130
	[CompilerGenerated]
	private int <丒丐东专丅丁与丂万>k__BackingField; //Field offset: 0x138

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

	public float 丆三丐专丅丟丅丙一
	{
		 get { } //Length: 7
	}

	public FortSpawnMob() { }

	public void ApplyDamage(float 下丝七丗业丁丒三一, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅 = 0, string 东与丑三丅丘业世东 = "", int 丑东丑丝丞三丙与世 = 0, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐 = null) { }

	private void Awake() { }

	public bool get_isLivingTarget() { }

	public float get_maxHealth() { }

	[CompilerGenerated]
	public int get_moduleResistShownFrame() { }

	public Transform get_transform() { }

	public float GetGamePlayForBaseGamePlay(int 丛丝丈丘专与与丅上, int 专东丘丙丂东一丄丘) { }

	public bool IsDead() { }

	public bool IsEnemyTo(Player_move_c 丘丂三丕与丛东一业) { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void set_moduleResistShownFrame(int 丁丗世下七丒丑丏丒) { }

	private void Start() { }

	private void Update() { }

	internal void 丅丗专与下丞丗上丝() { }

	private void 丆丕七业三世业丂丌() { }

	private void 丆业东丛丑世丁上丑(BotAiController 七丂不丙不三丁丌丑) { }

	internal bool 万万三七丛丕专万世(string 丗下丗世丗七专丄丟) { }

	private void 丈丆丑丟丘一丈丟不(string 丗下丗世丗七专丄丟) { }

	private void 三三一丌一丏丞专万(BotAiController 七丂不丙不三丁丌丑) { }

	internal override void 三丝万丂下世丕丒丁(float 丛丁丈丗丘不丝丂丕, int 丌下丑下丆丑且丙万 = 0, 七丙丗专丂丆丙专丗 丙上丈业不东上与下 = 0) { }

	private void 下丙丆丅丏丈世丒丝(BotAiController 七丂不丙不三丁丌丑) { }

	private void 不专丄丆世丌不一丟() { }

	[IteratorStateMachine(typeof(丄丞丟丒世七专丈丒))]
	private IEnumerator 丘丘丁丗丌丈上三下() { }

	private void 丛丝丗七丗丄丞丞丙() { }

	internal override void 丝丐丙丆丁业丗丟世(byte 不丟丏丑丆丄丝丛丑, BaseEquipmentController 丈业丁丄业业上一万) { }

}
