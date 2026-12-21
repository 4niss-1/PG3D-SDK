//Type is in global namespace

internal sealed class DefendTheTowerController : VTableHolder, 丂丘东丈三丏专丈专
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__155_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丞丌且丏三丛不丗丆() { }

	}

	[CompilerGenerated]
	private sealed class 丅丄丕丘丂七世一丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DefendTheTowerController <>4__this; //Field offset: 0x20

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
		public 丅丄丕丘丂七世一丆(int <>1__state) { }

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

	internal enum 丆丝业丟东丁丌丌三 : byte
	{
		None = 0,
		WavesDone = 1,
		PlayersDead = 2,
		TargetDestroyed = 3,
	}

	public enum 丐东丙丈丌东丄下丁 : byte
	{
		None = 0,
		Waiting = 1,
		Briefing = 2,
		Wave = 3,
		Preparation = 4,
		EndNotification = 5,
		End = 6,
	}

	[CompilerGenerated]
	private sealed class 专丆业丅丒不业丛一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private PlayerArrowToPortalController <arrow>5__2; //Field offset: 0x20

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
		public 专丆业丅丒不业丛一(int <>1__state) { }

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

	private const string 丟上丙万东丒丛东三; //Field offset: 0x0
	public static DefendTheTowerController Instance; //Field offset: 0x0
	private const int 丞丐丌丒丒丅丙三丐; //Field offset: 0x0
	private readonly string 世三丒丝且丂丆一与; //Field offset: 0x30
	public List<DefendTheTowerWaveBonus> waveBonuses; //Field offset: 0x38
	public Dictionary<String, DefendTheTowerMobSettings> mobsSettings; //Field offset: 0x40
	public List<DefendTheTowerWave> waves; //Field offset: 0x48
	internal List<丏丘丑一三丈丄丙丌> 丈丈丛丏且丗世丕丘; //Field offset: 0x50
	public DefendTheTowerTrainParams trainParams; //Field offset: 0x58
	public float respawnTimer; //Field offset: 0x60
	public int livesAmount; //Field offset: 0x64
	public int livesRestoration; //Field offset: 0x68
	public float knockoutTime; //Field offset: 0x6C
	public float revivingTime; //Field offset: 0x70
	public float autoRespawnTimer; //Field offset: 0x74
	public float injuryHealingTime; //Field offset: 0x78
	public float injuryDamagePercent; //Field offset: 0x7C
	public int firstWaveDelay; //Field offset: 0x80
	public int waveDelay; //Field offset: 0x84
	public int mobSelfKillTimer; //Field offset: 0x88
	internal 七丗丛丁丗与三不万 东丌丈丐丑丟丏丞丐; //Field offset: 0x90
	private AttackingWaves 东丁丟丒丐丙丑三下; //Field offset: 0xD0
	internal 专丅不丟丛七丕丒丙 专东丛三三丆万丄世; //Field offset: 0xD8
	internal 不丌下丘丅丈丕丄丝 丕丒丁丈丁三丛丐一; //Field offset: 0xE0
	internal 丁丈不丘丆丛不丒丑 七丄丐业丞丗丙丝丗; //Field offset: 0xE8
	internal 丁丈不丘丆丛不丒丑 丗上丐丄业丌丞与专; //Field offset: 0xF0
	internal 丁丈不丘丆丛不丒丑 丈丁丆丈丟业七下且; //Field offset: 0xF8
	internal 丁丈不丘丆丛不丒丑 且丏丛世丒丆世丆丛; //Field offset: 0x100
	internal 丁丈不丘丆丛不丒丑 丐丏一丕丆丄业丌丌; //Field offset: 0x108
	internal 丁丈不丘丆丛不丒丑 东丟一一丞东丗丐丝; //Field offset: 0x110
	internal 丁丈不丘丆丛不丒丑 丐丈万丟丆万丝三上; //Field offset: 0x118
	private Dictionary<Int32, 丁丈不丘丆丛不丒丑> 丈且世万业丘丈三丁; //Field offset: 0x120
	internal bool 丆丌丅丏丈且东上丏; //Field offset: 0x128
	private int 丌丘丅不丁丏丁东丗; //Field offset: 0x12C
	private bool 一一与丐不专与丑丒; //Field offset: 0x130
	private float 且丘东丑专专丟丈下; //Field offset: 0x134
	private 丂世丝丑不东丏丘七[] 丐丕专三丐丐丘世丏; //Field offset: 0x138
	internal int 丕下一七三丂丑丄丈; //Field offset: 0x140
	internal int 丅七丛丒且世三世东; //Field offset: 0x144
	internal int 丂专丕东丘丙丂丈丂; //Field offset: 0x148
	internal float 丏七丅七丟且丅丒丐; //Field offset: 0x14C
	internal List<DefendTheTowerScoreEventData> 丗丘丌三丘上万不东; //Field offset: 0x150
	internal 东丙业万丝丘丟万且 七一丝丗专七丏丒上; //Field offset: 0x158
	private float 与丘丆丝丆丂丆丐丛; //Field offset: 0x160
	private float 丒丕与丄不丞业业丁; //Field offset: 0x164
	private List<String> 丑丄丂东东丑丈丈不; //Field offset: 0x168
	internal 万丕三下丞丛世丄丑 丕且丏且与七丞丑不; //Field offset: 0x170
	[SerializeField]
	internal List<且且与丑万丄上丗丛> squadInfo; //Field offset: 0x178
	private bool 丁三丆丆丗丈万下一; //Field offset: 0x180
	private Dictionary<丁丈不丘丆丛不丒丑, Double> 丛丈丛丏世丐与丞七; //Field offset: 0x188
	private Dictionary<Int32, String> 丘丙丟七三丆丗且丑; //Field offset: 0x190
	private bool 上一上丞丑上丄丞与; //Field offset: 0x198
	private int 丄丑下丄上东七万丅; //Field offset: 0x19C
	private float 世丙丙与丂丗丌丐丄; //Field offset: 0x1A0
	private readonly Dictionary<BaseBot, Single> 下专丘丛丙丑且丙且; //Field offset: 0x1A8
	private readonly List<BaseBot> 不丗且丟丄丄一三丕; //Field offset: 0x1B0
	private 丐东丙丈丌东丄下丁 专一丙东三丅丁丐丙; //Field offset: 0x1B8
	private float 丛丗丙丘丈与一丕丄; //Field offset: 0x1BC
	private int 丌丆丟丟丐丟丒且丘; //Field offset: 0x1C0
	private string 丒丅与丕丒丅丌丕万; //Field offset: 0x1C8

	internal static int 丁丞丏业下丈丒七一
	{
		internal get { } //Length: 386
	}

	internal bool 丂丒万一丟丌丁上且
	{
		internal get { } //Length: 11
	}

	public bool 丄业丛一丁一丛丞丁
	{
		 get { } //Length: 67
	}

	internal float 丅七不业世丄万丅丁
	{
		internal get { } //Length: 112
	}

	private bool 丈丟东丏上三丝丂万
	{
		private get { } //Length: 143
	}

	internal int 上世专与下丝万业丙
	{
		internal get { } //Length: 31
	}

	private bool 不万丄丄专丟丅丌丝
	{
		private get { } //Length: 23
	}

	private bool 与丐不丞下世丑丗业
	{
		private get { } //Length: 3
	}

	internal int 丐丐丐丁专上丐丑且
	{
		internal get { } //Length: 32
	}

	internal int 丐丑专丙万丁下丗丙
	{
		internal get { } //Length: 250
		internal set { } //Length: 227
	}

	internal bool 专丑丏丆三丛七不丁
	{
		internal get { } //Length: 262
		internal set { } //Length: 244
	}

	internal double 专专丝七丑东丄一丒
	{
		internal get { } //Length: 392
	}

	internal int 世丗丂丐丛丑专丒丙
	{
		internal get { } //Length: 386
		internal set { } //Length: 259
	}

	private bool 世丝丛丒七一东丏丐
	{
		private get { } //Length: 341
	}

	internal int 丘东七丞丄丟丌丗东
	{
		internal get { } //Length: 32
	}

	internal 丐东丙丈丌东丄下丁 丙世丄丑三丘丌丛三
	{
		internal get { } //Length: 8
	}

	public double 东与丟且专丒丙与丈
	{
		 get { } //Length: 101
	}

	internal bool 丞丟丌丂丒丂万丈一
	{
		internal get { } //Length: 83
	}

	private static DefendTheTowerController() { }

	public DefendTheTowerController() { }

	private void Awake() { }

	public void FillAllValues() { }

	public bool get_canPause() { }

	public double get_timeLeftToWave() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public void RegisterKillWithWeaponCategory(int 世专丞专专世专丆业) { }

	private void Update() { }

	internal bool 一丁一业丁丒业丟丙() { }

	private static 丆世专专丒万丙丕一 一七不一丗不丕丅丅(丘世上丄丑丈不丛七 丗丛丘丅丏专万丙丈, Random 东丐丌丏丂世丕下丌) { }

	internal int 一丟三东一七丘丏丘() { }

	internal void 丁丄丑丁丝专丁丟一() { }

	[IteratorStateMachine(typeof(专丆业丅丒不业丛一))]
	private IEnumerator 丁丒丏丝三丙东且丁() { }

	private void 丁专丕丈丄丝上万丕(丘丈丛丐下丕丒丆丐 一业丙上丝丞丈专丘) { }

	internal void 丁丕下丝与丟丗丛七() { }

	private void 七丆丄业丒与丏丟丑() { }

	internal void 七丛丂三上丝世东下() { }

	[IteratorStateMachine(typeof(丅丄丕丘丂七世一丆))]
	private IEnumerator 丄万且一专丂业业丟() { }

	internal 丈丗丁万丑丑下丈一[] 丄丌且丒丁东丈万丘(Byte[] 万丝上丛丐丏丕丏丅) { }

	internal static List<丈丗丐丐一丁丈丗七> 丄专三丗上万上丅且(丘丈丛丐下丕丒丆丐 东丄一丛上与丝丗丙) { }

	internal void 丄丗丑丄丂丂万丂东() { }

	internal 丐东丙丈丌东丄下丁 丅东丘丛上丑业上一() { }

	internal void 丆三丕丌丏丏丟丑七() { }

	internal void 丆丑丈丗丝丕上丐丐() { }

	internal void 丆丝三世丘专且一三(int 丒丂丐丘丂三丅丐丕) { }

	internal float 万丅丈丒丞三丒专丗() { }

	private void 万丈上丈上丏丂一业() { }

	internal bool 万丌丟不丅丘下与七() { }

	[CompilerGenerated]
	private void 万丞丛丟丗丕业且万() { }

	private void 丈丆下不丟丌且下万() { }

	private void 丈下丏丌且业丛丒丁(Hashtable 丄丛丅万三三丌丐不) { }

	internal void 三丄丒不丘业丏丒七(string 丁业丞万丌丄丘丕上, float 丄且丙丐上丞丅且丅) { }

	internal void 三上丝丄丝丘丅东丒(string 丐专丕丟丟一丞丌万) { }

	internal void 上上丐丙丑丗丘不上() { }

	internal void 上丒丈丝一不丝丈且(bool 丒丂丐丘丂三丅丐丕) { }

	private bool 下丄丂下丗丛七不上() { }

	private void 下丝丁丈一丝东东丈(丁丈不丘丆丛不丒丑 七丘丏丝万业丞丏七) { }

	private 丁丈不丘丆丛不丒丑 下丝丗丈与丅丛丗丈(string 万且丏丄丂丁丛丝丁) { }

	private 丂世丝丑不东丏丘七[] 丌且上丅丛且丙东丆() { }

	private void 与丄且丅丂丕丄丝丕() { }

	internal static List<DefendTheTowerWave> 与丘业丛业丘一丙世(丘丈丛丐下丕丒丆丐 东丄一丛上与丝丗丙) { }

	private void 与丛东世丑丄丐业万() { }

	private bool 与东不东丛丕一丑丝() { }

	internal void 丏下丆丞专世七东下() { }

	internal DefendTheTowerMobSettings 丏丕且丆丕丝业丙万(string 丅丐丝与一丌丛丑丒) { }

	internal Byte[] 丏丘丅世世丟专丁丝(string 丐专丕丟丟一丞丌万, int 丕丘上丏丟七一下七) { }

	internal void 丏丙丁丐丁丝不下丏(AttackingWaves 丒丂丐丘丂三丅丐丕) { }

	private void 丏丞专业业一丝东丝() { }

	internal static string 丐三丄业丝丅下世东() { }

	private void 丐丑丅丅世丝世业丄() { }

	internal int 丐业七丐专丛丟丆世() { }

	private void 丑丐与丙丑丒一丝丛() { }

	private void 丑丕丁三丐一丑万世() { }

	internal void 专业丂东丝丅丞三丐(丂世丝丑不东丏丘七 丆丕东丛万业丗业下) { }

	private static int 专业丑世下丘一丟三(List<Int32> 丏丟万一世丅三下丈, Random 东丐丌丏丂世丕下丌) { }

	private void 丗丕丂丅不丝丈丏丆() { }

	private void 且七丌东东丁丂丗丑() { }

	private bool 且且一丕三丈丞丕丅() { }

	internal List<七丗丛丁丗与三不万> 且丛丏丁丐专丈与丕() { }

	private void 丕丄丅丐与东丈丝丈(BaseBot 三专三与丝丏不丏丟) { }

	private void 丕下丏丞丛七且与业() { }

	internal void 丕丌丈丌丕丘丅丐东(string 东世丂丗丄丏丁不丝) { }

	internal void 丕丌丈丌丕丘丅丐东(int 世专丞专专世专丆业) { }

	internal int 世业与三丌丒丞丞丅() { }

	private void 丘丒与下丁万上与丌() { }

	internal int 丙丁丞不上世世丌下() { }

	internal void 丙丅丅丗丆丈一上上(丂世丝丑不东丏丘七 丆丕东丛万业丗业下) { }

	internal void 丙丈业丙丌丘丞丐三() { }

	internal Nullable<丐丏丗世丞东三上丄> 丙下三丁丗丟丝专丈(int 丄三东丂丘丅丅丄一) { }

	internal void 业一丙丅丙与丛丗丂() { }

	internal 丐东丙丈丌东丄下丁 业万丐丒不丑不三下() { }

	private void 业丐丂丞丟丒丈丌三(string 万丑丙丄丕业一不丏, out 丁丈不丘丆丛不丒丑 丛世业上丝且一丛专) { }

	private void 业丗三丟丟丄七丙不(丐东丙丈丌东丄下丁 世丐丏丛东丈丒与万) { }

	private int 业业丙丙丙专丁丂专(string 丐专丕丟丟一丞丌万) { }

	private void 丛丁上丑丛三丈丗丈() { }

	internal void 丛丒下与专丑不丈丏() { }

	private void 丛丗上丒业丁丝丈七() { }

	internal 丏丘丑一三丈丄丙丌 丛丟丏丐丑专世丄丐(byte 丄三东丂丘丅丅丄一) { }

	private void 东与三丞丁一东丛丈() { }

	internal void 丝七丟三丕丟上业丁() { }

	private bool 丝丆三世丕丞丄丑丂() { }

	internal void 丝丈丟丕与丟丛且一() { }

	internal static int 丞丈且专七丌东丂丅() { }

	private void 丞上丞丘万丟丗丟且() { }

	private void 丞丙丛且丏丆丘下丒() { }

	internal void 丟丂丗丟丞丑丁丆丘(int 丒丂丐丘丂三丅丐丕) { }

	internal int 丟七丄丌下万丛丑丈() { }

	internal double 丟七丗与三丅丒东七() { }

	internal void 丟七业东世丟丈上丌(丆丝业丟东丁丌丌三 丈万业丈丒丐且丒与) { }

	internal bool 丟丙丘丏丛丙不与上() { }

}
