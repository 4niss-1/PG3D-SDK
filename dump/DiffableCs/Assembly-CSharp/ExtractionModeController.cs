//Type is in global namespace

internal sealed class ExtractionModeController : OnlineModeController
{
	[CompilerGenerated]
	private sealed class 丆丂丟丕丘下丌丕东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timeOut; //Field offset: 0x20
		public ExtractionModeController <>4__this; //Field offset: 0x28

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
		public 丆丂丟丕丘下丌丕东(int <>1__state) { }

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
	private sealed class 与丆丙与丒上丝丆三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ExtractionModeController <>4__this; //Field offset: 0x20
		public float startTimeOut; //Field offset: 0x28
		private PlayerSpawnPoint <point>5__2; //Field offset: 0x30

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
		public 与丆丙与丒上丝丆三(int <>1__state) { }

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
	private sealed class 丕下丗三丞丛丘世丐
	{
		public string name; //Field offset: 0x10

		public 丕下丗三丞丛丘世丐() { }

		internal bool 丅丆丌丛业丕三丟三(ExtractionMonster mb) { }

	}

	[CompilerGenerated]
	private sealed class 世且丏丐专丈丏丛丐
	{
		public string mobName; //Field offset: 0x10

		public 世且丏丐专丈丏丛丐() { }

		internal bool 三不丈专丗丒七上三(ExtractionMonster mb) { }

	}

	private const float 东丑丂东业下丝东丙; //Field offset: 0x0
	private const float 丙丑下丑上丈丑一东; //Field offset: 0x0
	private const float 不丌下丅上丘丙不且; //Field offset: 0x0
	private const float 丟丕丄且丗丄世丘丌; //Field offset: 0x0
	[SerializeField]
	private AudioSourcesManager audioManager; //Field offset: 0x330
	[SerializeField]
	internal AudioClip portaliumPickUpSound; //Field offset: 0x338
	public ModeStartCondition startCondition; //Field offset: 0x340
	private 丟与丏丈七七万丞上 丗业上下专业丏丗丟; //Field offset: 0x348
	private string 丛丛丌丈丟三丛丗不; //Field offset: 0x350
	private string 丑与丈丅丏一上丘三; //Field offset: 0x358
	private string 丐上丘丁丑丐专与丗; //Field offset: 0x360
	private byte 丗与丞世丕丗专丌上; //Field offset: 0x368
	private byte 专丆丟丕丂丌丅丒丅; //Field offset: 0x369
	private bool 丈丐与丐丂下一丗东; //Field offset: 0x36A
	private bool 下丘不专丛三世世世; //Field offset: 0x36B
	internal List<且丈丆丕丒丒且丁与> 三丟与三丗万丟与与; //Field offset: 0x370
	private 丛丛丐丘一丅丂丞丘 丒丘万下丟专丟不丝; //Field offset: 0x378
	[CompilerGenerated]
	private bool <丌丈丞东丐丈丞下丞>k__BackingField; //Field offset: 0x380
	[CompilerGenerated]
	private bool <丁丅且七丙丄丆三丞>k__BackingField; //Field offset: 0x381
	[CompilerGenerated]
	private float <且丌与丞丗世一丙世>k__BackingField; //Field offset: 0x384
	[CompilerGenerated]
	private float <丅丙丈丌丅一一与业>k__BackingField; //Field offset: 0x388
	[CompilerGenerated]
	private float <下丂万业丂丆丕丐丙>k__BackingField; //Field offset: 0x38C
	private 三丅丂丏丐丁东丐丌 且丛下丈丕丐丙丞丆; //Field offset: 0x390
	private 且东专上丑与不丘丁 丂丘丝丂丅丐万东丑; //Field offset: 0x398
	private float 且七不业丒专丙东丑; //Field offset: 0x3A0
	[SerializeField]
	[Tooltip("Расстояние на котором работает индикация шагов")]
	private float _stepsDetection; //Field offset: 0x3A4
	[SerializeField]
	[Tooltip("Расстояние на котором работает индикация выстрелов")]
	private float _shotsDetection; //Field offset: 0x3A8
	[SerializeField]
	[Tooltip("Задержка секунд перед стартом игрока для показа камеры уровня")]
	private float _startTimeOut; //Field offset: 0x3AC
	internal int 业丕丞丅业丝上专一; //Field offset: 0x3B0
	internal int 丁丐丕万丕丌三丛丆; //Field offset: 0x3B4
	internal int 丑业丙丄七丟且一丟; //Field offset: 0x3B8
	internal int 万丘业丅丐丟丗丅专; //Field offset: 0x3BC
	internal List<Int32> 丝七不与丆丆业下丛; //Field offset: 0x3C0
	internal int 丁专丟丝丈三上丗丒; //Field offset: 0x3C8
	internal 丛丆上丒丅不与丐丝 丙七丛且丞丙丂丝丄; //Field offset: 0x3D0
	internal List<ExtractionMonster> 上下丐丝丛东专丘丞; //Field offset: 0x3D8
	internal DateTime 丌丒丅丁七丅不不东; //Field offset: 0x3E0
	internal DateTime 业丒丕丗丅丏丛世丏; //Field offset: 0x3E8
	internal string 丗与业与东丈世上丕; //Field offset: 0x3F0
	internal string 世下丒丞丞丄丈七一; //Field offset: 0x3F8
	internal bool 三且丘丆七东一丞一; //Field offset: 0x400
	internal List<丒下七丛丂丄丌一丛> 丛下且且丂东业三丅; //Field offset: 0x408
	internal Dictionary<String, 丅一三丝丅丗丅不三> 丞世丁丐专丅丄丐丏; //Field offset: 0x410
	internal int 专下丏丑东丐东业丞; //Field offset: 0x418
	internal Dictionary<Int32, ExtractionWeaponSettings> 世丄东丝丙三丆三丞; //Field offset: 0x420
	internal Dictionary<Int32, MultiplicatorPointSettings> 丏丁不世丏三丙丒丙; //Field offset: 0x428
	internal int 丘世丏丌一丙万丑丈; //Field offset: 0x430
	internal double 业丘丝丆上丆三丞丛; //Field offset: 0x438
	internal double 丂丈下丌与丆东丑三; //Field offset: 0x440
	internal int 丈丂世专不业丐世丒; //Field offset: 0x448
	internal int 丏丄丛且丛三丌丞丁; //Field offset: 0x44C
	[CompilerGenerated]
	private float <上丈丆七丌丛东不丐>k__BackingField; //Field offset: 0x450
	[CompilerGenerated]
	private bool <丗丐丌丄丅丈下业不>k__BackingField; //Field offset: 0x454
	private int 不世丒丛且丕七丙丁; //Field offset: 0x458
	private bool 万丅专丑丏丝丄丕与; //Field offset: 0x45C
	internal int 丐丑专丙万丁下丗丙; //Field offset: 0x460
	public string shopEquipedArmor; //Field offset: 0x468
	private int 三上丗丐下丑一业且; //Field offset: 0x470
	internal bool 丟丅丈东与丙且东丅; //Field offset: 0x474

	public 丛丛丐丘一丅丂丞丘 一丅丂业下丅一业业
	{
		 get { } //Length: 136
	}

	internal bool 丂丒万一丟丌丁上且
	{
		internal get { } //Length: 19
	}

	private bool 七丅丐丟丌专丗丂下
	{
		private get { } //Length: 193
	}

	public int 丅丞丘下丗万丟丞与
	{
		 get { } //Length: 369
	}

	internal virtual bool 丆丑丑丄与丒丏丄与
	{
		internal get { } //Length: 3
	}

	internal double 万丙世专丒丌丒丌丐
	{
		internal get { } //Length: 43
	}

	internal double 丌七丕丗七世丈东且
	{
		internal get { } //Length: 65
	}

	internal int 丌丞丈丟丈业万丌丄
	{
		internal get { } //Length: 162
	}

	private 且东专上丑与不丘丁 与与丅业且丌一丒丂
	{
		private get { } //Length: 139
	}

	internal bool 与丗丘三一丂丗且七
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 与业东丏专下丆丗业
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal float 丏丁丛七丁东且丛丈
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public static string 丏业丏业不丌七与专
	{
		 get { } //Length: 455
	}

	internal bool 丐丐丆丝不不丘丛专
	{
		internal get { } //Length: 55
	}

	internal int 丒丞业丆丒下丈上丟
	{
		internal get { } //Length: 250
		internal set { } //Length: 227
	}

	internal bool 专丑丏丆三丛七不丁
	{
		internal get { } //Length: 11
		internal set { } //Length: 28
	}

	internal bool 丗丝丙丛丆丑丞丈丈
	{
		internal get { } //Length: 55
	}

	internal float 丕丕世与与东不丙丘
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal bool 世丅与丑三丛丙丙丅
	{
		internal get { } //Length: 47
	}

	internal bool 世丞丌三下上丝万丈
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal float 丙三丄一丐丛丟专丛
	{
		internal get { } //Length: 9
	}

	internal float 业丐丆丈七且东丟丕
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal float 丛丘业丑丟丘与丅丗
	{
		internal get { } //Length: 9
	}

	internal float 东丁下丝世丕丂不丝
	{
		internal get { } //Length: 72
	}

	internal float 丞丞丌丅东丗丐丂且
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public ExtractionModeController() { }

	private void Awake() { }

	protected virtual void Destroy() { }

	public static string get_EquipedArmor() { }

	public int get_scoreForWanted() { }

	public 丛丛丐丘一丅丂丞丘 get_shop() { }

	public virtual void Initialize() { }

	public virtual void LocalEndMode(BaseConditionEndRound 丕世七丑丘丘丕丈万) { }

	public virtual void OnDisconnect() { }

	private void OnMasterClientSwitched(万不丝丐丝丘丈且丌 万丈丁丕下与丝丂丈) { }

	internal bool 一丁一业丁丒业丟丙() { }

	[CompilerGenerated]
	internal bool 一且下丐三丅三东丘() { }

	private void 丁丕下七丑丏一丞丟(bool 丂丂丌专丁专丛丙丐 = false) { }

	internal bool 七下丐万丞丞丌上七() { }

	internal float 丄丄七丆丝丟东丐丌() { }

	private void 丄丕丆丅与丞丂丆丑() { }

	internal ExtractionMonster 丄丝丛丏下丗丟三不(string 丆万丘丑七专丆七且) { }

	private void 丄丟丒业丂不不丟丁(bool 丄且东专丅丛丐一丏 = false) { }

	[IteratorStateMachine(typeof(丆丂丟丕丘下丌丕东))]
	private IEnumerator 丅东且丏上丅丅丝丏(float 丑七丕丟业上业东七) { }

	internal void 丆七丝丏业一三世下() { }

	private void 丆丄丂丛专丅丆万万(bool 丄且东专丅丛丐一丏 = false) { }

	internal bool 丆丟世万丒与丘丞丆() { }

	internal bool 万丌丟不丅丘下与七() { }

	private void 万丏丟丝丅丂三丈丝() { }

	internal virtual void 丈三丄丕丛业丑丁丆(AudioSourseOnOff 丛丞七不上丘丒丆上) { }

	private void 丈丐上丒丐丘丆丌丏() { }

	[CompilerGenerated]
	private void 丈丒业一万丄专丗专(float 丒丂丐丘丂三丅丐丕) { }

	internal virtual void 丈丞丟丂专丂丒丆丝() { }

	private void 上七不丘丕丐丌丑丛(bool 丄且东专丅丛丐一丏 = false) { }

	internal void 上丄三不不世与丁丙() { }

	internal void 上丒丈丝一不丝丈且(bool 丒丂丐丘丂三丅丐丕) { }

	internal PlayerSpawnPoint 上世丈丁不东丕丞丒() { }

	private void 上丘世万丗丒丝丐不() { }

	private void 上东丅丅且丑丁丄下() { }

	private void 下一丘丄丏下世世丒() { }

	internal int 下丁丅丟东丈业丏丂() { }

	[CompilerGenerated]
	internal bool 下且七东丛丏不七丑() { }

	[CompilerGenerated]
	internal bool 丌万丗丄丝东丆丐三() { }

	internal double 不丂丙丂下丏万丝丟() { }

	private void 不丝下世东丝与不丏() { }

	private void 与不丈世一下丗丅丙(NetworkStartTable 丂下与丞丏丟三且业) { }

	private void 丏丂丁与下东丕丁上() { }

	internal double 丏丅丐一七东东万丌() { }

	internal virtual bool 丏万且世丒丙下丈丈() { }

	[CompilerGenerated]
	private void 丏三不与丛丂下丑世(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal float 丏上丄下丑不万丌丄() { }

	internal static int 丏丒丌丐下丝丄丞下(int 丛丗丁丙丈一业一丈) { }

	internal int 丐丄丏上不不上丙万() { }

	[IteratorStateMachine(typeof(与丆丙与丒上丝丆三))]
	private IEnumerator 丐丏丝丒丗业丗丟世(float 丄丄且上丅与丅丒丙 = 2) { }

	internal float 丐丑丝丈下丄上且丄() { }

	internal float 丑丄且丈专东丄丈丆() { }

	internal float 丑丐丏丌专上专世丑() { }

	[CompilerGenerated]
	internal float 丑业丗丙专下不三丅() { }

	internal virtual bool 丒丈不丘一丛丛丈世() { }

	private void 丒世七丑丒丁丅丆丐() { }

	internal bool 专丒丐丏世丕三丈一() { }

	private void 丗丂世丄丗与不与丒() { }

	private void 丗七与丘丑丗丑丛丂() { }

	[CompilerGenerated]
	private void 丗丘丆一丟东丞丙不(float 丒丂丐丘丂三丅丐丕) { }

	private void 丗丙三丅丈三丆东丙(bool 丄且东专丅丛丐一丏 = false) { }

	[CompilerGenerated]
	internal float 且丞三丘丗不丅丂丕() { }

	internal void 丕丈丐东且世上万丘(NetworkStartTable 丂下与丞丏丟三且业) { }

	[CompilerGenerated]
	internal float 世丅丅且丙业世丌世() { }

	private void 世丟丞丂且丞与下专() { }

	protected virtual void 丘与丏丛万丐丂世不() { }

	internal virtual bool 丙丒丐丌世专业与丆(AudioSourseOnOff 丛丞七不上丘丒丆上) { }

	[CompilerGenerated]
	private void 丙丙丏丘丅丗与世丐(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 业三丄丂丏丄业丅丕(float 丒丂丐丘丂三丅丐丕) { }

	internal int 业业丙丙丙专丁丂专(string 丐专丕丟丟一丞丌万) { }

	protected virtual void 丛丂丑万丁七丅丐丗(Hashtable 丄丛丅万三三丌丐不) { }

	internal void 丛丄下丌丒三世丛丈(int 丒丂丐丘丂三丅丐丕) { }

	private void 东万世丐专业业丆三() { }

	private void 东与三丞丁一东丛丈() { }

	protected virtual void 东丝七且丕丅世丘不(bool 丄且东专丅丛丐一丏) { }

	private bool 丝不不丗上世丞丗丝() { }

	[CompilerGenerated]
	private void 丝丟与下下丗万丑丄(bool 丒丂丐丘丂三丅丐丕) { }

	private 且东专上丑与不丘丁 丞丑丒丆丛丘丟东丄() { }

	private void 丞丞世丛丞丂丕丂丏() { }

	protected virtual 丘丗丏丝七丘万七丐 丟三万丗丁丘不丝上(丆丆丐下丕丒丟不一 丁丆丑丝丟丑丄丞丒) { }

	internal bool 丟丏业丘丌丐万下万() { }

	[CompilerGenerated]
	private void 丟丞丗万丞丞丈东丑(float 丒丂丐丘丂三丅丐丕) { }

}
