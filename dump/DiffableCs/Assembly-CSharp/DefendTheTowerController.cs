//Type is in global namespace

internal sealed class DefendTheTowerController : VTableHolder, 业丐丌专七丞丙丘丌
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<bool> <>9__155_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丗丌丆丆丗丒丞丆丞() { }

	}

	[CompilerGenerated]
	private sealed class 丂丒上下不丙不丄丆 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DefendTheTowerController <>4__this; //Field offset: 0x20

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
		public 丂丒上下不丙不丄丆(int <>1__state) { }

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

	public enum 上下丛三东丄上下一
	{
		None = 0,
		WavesDone = 1,
		PlayersDead = 2,
		TargetDestroyed = 3,
	}

	internal enum 丑丒上一丂与丈丂丒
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
	private sealed class 世丐上丁与丐丑下丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private PlayerArrowToPortalController <arrow>5__2; //Field offset: 0x20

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
		public 世丐上丁与丐丑下丏(int <>1__state) { }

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

	private const string 丅丐丑丁丁丘丂一上; //Field offset: 0x0
	public static DefendTheTowerController Instance; //Field offset: 0x0
	private const int 七丑丞专丛丅丛一丘; //Field offset: 0x0
	private readonly string 且丝丒丈东丗且丟下; //Field offset: 0x30
	public List<DefendTheTowerWaveBonus> waveBonuses; //Field offset: 0x38
	public Dictionary<string, DefendTheTowerMobSettings> mobsSettings; //Field offset: 0x40
	public List<DefendTheTowerWave> waves; //Field offset: 0x48
	internal List<丐上丛丘三不下业丑> 丏丐专丁丁世丕丞丝; //Field offset: 0x50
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
	internal 丅万丟丂丆丙且一丂 丑万专专丝丙丛丞一; //Field offset: 0x90
	private AttackingWaves 丑丝一丑丂丂丁下东; //Field offset: 0xD0
	internal 不丞丅下丒世丛东丂 丆七三丟丒专丅丈东; //Field offset: 0xD8
	internal 上丐丙丒与东丘万丗 丗上丛丏七丁丂业与; //Field offset: 0xE0
	internal 丞东专丘丒丌不丁一 一世丛七不且丄丏丏; //Field offset: 0xE8
	internal 丞东专丘丒丌不丁一 专丑七东上丗丈丛丑; //Field offset: 0xF0
	internal 丞东专丘丒丌不丁一 丕与业丝上丛丑丛东; //Field offset: 0xF8
	internal 丞东专丘丒丌不丁一 丛万上业东丙丏上与; //Field offset: 0x100
	internal 丞东专丘丒丌不丁一 业业下丂丞万丆丁丐; //Field offset: 0x108
	internal 丞东专丘丒丌不丁一 万丝丁丘专丟世业世; //Field offset: 0x110
	internal 丞东专丘丒丌不丁一 丒三丞丟不丛丁丅万; //Field offset: 0x118
	private Dictionary<int, 丞东专丘丒丌不丁一> 专一丆丘且东丁丞不; //Field offset: 0x120
	internal bool 丞丟七专丏不丐且丛; //Field offset: 0x128
	private int 与业丄丁东丐丆三丄; //Field offset: 0x12C
	private bool 丅丙七丟丁丈不丒不; //Field offset: 0x130
	private float 与丁与丝且丅丘一且; //Field offset: 0x134
	private 丗丆丆丟丏上丏七丙[] 丆丛专世七下丈七丈; //Field offset: 0x138
	internal int 丁丌上丅下不一业与; //Field offset: 0x140
	internal int 丑专不丏不丙且一专; //Field offset: 0x144
	internal int 丙丈下专丑丐专专不; //Field offset: 0x148
	internal float 丂丗与世上丒且且丒; //Field offset: 0x14C
	internal List<DefendTheTowerScoreEventData> 且丐丆上丂丑丂丕一; //Field offset: 0x150
	internal 丘业丘丕丁不丕丄丏 丛上世丄丏丐丌丑七; //Field offset: 0x158
	private float 丛不丕丐且专丁业且; //Field offset: 0x160
	private float 三与东丄丙丗下丄丌; //Field offset: 0x164
	private List<string> 丅丁丟三丒丅丙万丁; //Field offset: 0x168
	internal 东三专丂与与丂丅丞 丕丁丈丙丙丝丝世丗; //Field offset: 0x170
	[SerializeField]
	internal List<丒万丈丏丘上一丄专> squadInfo; //Field offset: 0x178
	private bool 丁丞丅丈上一丈丅丗; //Field offset: 0x180
	private Dictionary<丞东专丘丒丌不丁一, double> 丘丂丈与丙丝专丞专; //Field offset: 0x188
	private Dictionary<int, string> 七丂业不丈丁丒业且; //Field offset: 0x190
	private bool 丐且东业下丝三丟一; //Field offset: 0x198
	private int 丑丐丛与专丛丈丌下; //Field offset: 0x19C
	private float 世丐万丝不与与丛丗; //Field offset: 0x1A0
	private readonly Dictionary<BaseBot, float> 丛七丞丙三丄东丆丅; //Field offset: 0x1A8
	private readonly List<BaseBot> 丐丆丝与业一丐丐世; //Field offset: 0x1B0
	private 丑丒上一丂与丈丂丒 业丞与七丕丈七且丝; //Field offset: 0x1B8
	private float 丗丕三丁丒世丆丞万; //Field offset: 0x1BC
	private int 丛丂上丑东七七丄丝; //Field offset: 0x1C0
	private string 专丕三下上丛万丂丕; //Field offset: 0x1C8

	internal int 丄丌不不丞一丙丗丐
	{
		 get { } //Length: 31
	}

	private bool 丈专不与丅丈丌且世
	{
		 get { } //Length: 23
	}

	internal bool 丈且丞与世丄丁万且
	{
		 get { } //Length: 11
	}

	internal bool 丌丕丕丒业世丁丅丈
	{
		 get { } //Length: 83
	}

	internal double 丌业丒丒丞丈丁丆丏
	{
		 get { } //Length: 392
	}

	internal bool 与业丞丟丞三万丏业
	{
		 get { } //Length: 262
		 set { } //Length: 244
	}

	private bool 丐丅丌丅丆上丒丛丕
	{
		 get { } //Length: 341
	}

	internal static int 丐万丄三丐丗丟上业
	{
		 get { } //Length: 386
	}

	public double 丑业下丒专一万丛丄
	{
		 get { } //Length: 101
	}

	private bool 专丌丐且丏且丘丘东
	{
		 get { } //Length: 143
	}

	internal int 丗丝下上一丑丁丐丛
	{
		 get { } //Length: 32
	}

	internal 丑丒上一丂与丈丂丒 丕丟丟万丈丌丅丞丈
	{
		 get { } //Length: 8
	}

	internal int 丘且万丏万丈丄上一
	{
		 get { } //Length: 250
		 set { } //Length: 227
	}

	private bool 丝丌丑丈丅丌丘丞丂
	{
		 get { } //Length: 3
	}

	internal int 丝丛丂丂不七丛丘丙
	{
		 get { } //Length: 32
	}

	internal int 丞丘丛且丗丌且且丗
	{
		 get { } //Length: 386
		 set { } //Length: 259
	}

	public bool 丟一万三东丑丆丄丏
	{
		 get { } //Length: 67
	}

	internal float 丟丁专丆下丗丂专丌
	{
		 get { } //Length: 112
	}

	private static DefendTheTowerController() { }

	public DefendTheTowerController() { }

	private void Awake() { }

	public void FillAllValues() { }

	public bool get_canPause() { }

	public double get_timeLeftToWave() { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void RegisterKillWithWeaponCategory(int 丕万丘丒世万丌丌业) { }

	private void Update() { }

	private void 一丛业下丞丙丝丏不(三丞丑专不不丂下万 丞丙三丒丅丆丛一专) { }

	internal void 丁一丘业丈丝丌七一() { }

	internal List<丅万丟丂丆丙且一丂> 丁丁丄丕世与丞三丁() { }

	internal float 丁下且丏丑丁丂东丆() { }

	internal void 丁丒丌下丆丛丈万业() { }

	internal bool 丁且丘丕丟丒上三丝() { }

	internal 丑丒上一丂与丈丂丒 丂丌丛不丅下世丛且() { }

	private void 丂丗丟丄与丘丘业丏() { }

	private bool 丂且上丙丝与东万丒() { }

	private static int 丂丕丄丒下不丛东丑(List<int> 万下丈万下丑丄丕丑, Random 丄上丅上丁丗丒丛丂) { }

	internal 丑丒上一丂与丈丂丒 丂丙下专丌丄丑丈丝() { }

	private 丞东专丘丒丌不丁一 丄丈丌丄一丅不丄丆(string 七丌专丆世不下丟丏) { }

	internal static List<DefendTheTowerWave> 丅专丗与丙七丅丞东(三丞丑专不不丂下万 丈丑丛且丌丄上东丄) { }

	internal void 丅丟丆丙丝丂专丄丂(string 丗下丗世丗七专丄丟) { }

	internal static int 丆与万丟丛丝丞上丑() { }

	private void 丆世丙丌丙丂丝上丈(string 东丆与丁丒专丘丏七, out 丞东专丘丒丌不丁一 丛丄丄丌专东专一丅) { }

	internal int 万丅业丛丟丞丛丁万() { }

	internal void 万丕与丌丂与丁东丑(int 丁丗世下七丒丑丏丒) { }

	internal int 三与且丞丆三丙丛丏() { }

	internal double 上与丒丈丛七世丌万() { }

	internal void 上丐不七丑丘一丅且() { }

	private void 上丘丙丄万丂丄丌丛() { }

	internal bool 上东一世丅与丁丅世() { }

	internal void 上丟丝丅丈且丘丑万() { }

	internal void 下丄丏与与上专丏丄() { }

	internal static List<丂丌业丏丑万丆七且> 下下丙丆万三世且丘(三丞丑专不不丂下万 丈丑丛且丌丄上东丄) { }

	private void 下世丈不丌万专丈丟() { }

	internal void 丌丈下丗丕丞丟与丙() { }

	internal DefendTheTowerMobSettings 丌三丐不丑七上七下(string 不丟丏丑丆丄丝丛丑) { }

	internal void 丌世东丆丘专东不东(int 丁丗世下七丒丑丏丒) { }

	private bool 丌丘一世丑丆丑丆丂() { }

	internal void 与丁三世丄丟丄丟丕() { }

	private static 丏且不丘上丄三与东 与丌不丙丝与丞丒丆(业下丘且丗丙丆丄丒 丂上丛丏丘专专丆丟, Random 丄上丅上丁丗丒丛丂) { }

	private void 与世三丙东丞不上东() { }

	private void 丏丁三丙丅世丝丏丆() { }

	internal void 丏三丘下上且丆不丆() { }

	private 丗丆丆丟丏上丏七丙[] 丐丒下上世丐一丏万() { }

	private void 丐且丘且不丞下丙专() { }

	private void 丐东丑丄丑一丑丅丂() { }

	internal static string 丑丈丞业万上世丁东() { }

	private void 丑专丙丑丒丂七丑万() { }

	private void 丑专丟丌一七世丙丟() { }

	internal void 丑丕丒丛丒与东东七() { }

	[CompilerGenerated]
	private void 丑丛丛丌与丂东丞东() { }

	internal int 丒丟与丗七万丆丞东() { }

	internal void 专一丛丕下一丈丙丙(丗丆丆丟丏上丏七丙 丏丑丗且三与丝上不) { }

	internal void 专丗丒万万丞丛丞与(string 丄七丏丝万万丈三且, float 丐业丁丞不丕且与七) { }

	internal int 专丞丅丛与下丝七丐() { }

	private void 丗丁一万丝丅世专三(Hashtable 丛与丂丒丐丝专丅业) { }

	internal byte[] 且与业下上丟丝丙丛(string 丗下丗世丗七专丄丟, int 上丗丐丒丈丛上丘丏) { }

	internal void 且丕丐专世丗业丌丑(上下丛三东丄上下一 七丅丏不世且七丗专) { }

	internal void 丕丆上丒丂丂丁与三(AttackingWaves 丁丗世下七丒丑丏丒) { }

	private void 丕三丁丄丂上丈丐且() { }

	internal 万丅上丘下丂丄下丐[] 丕丙丆丄万上丂丙七(byte[] 丈丏丝七丙专七丆上) { }

	private void 丕丞万且丟丆专丕丞() { }

	[IteratorStateMachine(typeof(世丐上丁与丐丑下丏))]
	private IEnumerator 丕丞丞三万丄丞丛三() { }

	internal bool 世不丆丙七业七丈丑() { }

	internal void 世丑业丛万三一东丘(丗丆丆丟丏上丏七丙 丏丑丗且三与丝上不) { }

	internal void 世且东丁下三上丙丁() { }

	private void 丘丆丞丂丆丝业万丐() { }

	private void 丘丌万丐七世丞且丆() { }

	internal void 丘丘丞丏丘世丗专丛() { }

	internal int 丘丞丁七丅下丒丅且() { }

	private void 丙丈下丁不丏丅丄三(丞东专丘丒丌不丁一 丝丑丙业一丑世丑丕) { }

	private void 丙丑丄三丆东丈专一() { }

	private void 丙丝丕三丂一丙丂与() { }

	internal void 业丅丈丗丄不专七专() { }

	internal 丐上丛丘三不下业丑 业丑丅丘丒七业丟丏(byte 丒丐丑万丝丗七丕丑) { }

	internal Nullable<丏不丗丞丆丅一丑七> 业丗三专丒丏丄万与(int 丒丐丑万丝丗七丕丑) { }

	private bool 丛丂上业上且丙丁下() { }

	private void 丛业丏丆丌丒丑丘丈() { }

	private int 东丟丝丏丆丟七三丏(string 丗下丗世丗七专丄丟) { }

	internal void 丝三上一丏东丝丐丂(int 丕万丘丒世万丌丌业) { }

	internal void 丝三上一丏东丝丐丂(string 丕丙下丕丈世丒丒丑) { }

	private void 丝丐丁丝丙与丟上丕(BaseBot 丐丑七丘丞丂三三丞) { }

	private void 丞丌业专丈丄世丂业(丑丒上一丂与丈丂丒 丄丞丑丟丌丏丆丛下) { }

	internal void 丞丘丙专丙不丕上丞(bool 丁丗世下七丒丑丏丒) { }

	private void 丞东丆上丁丆丌世丈() { }

	private bool 丟丈丂世丈不业丏丂() { }

	internal void 丟上丆丕丗丂丄丒上() { }

	private void 丟丑丄丌丕丞专丄丕() { }

	[IteratorStateMachine(typeof(丂丒上下不丙不丄丆))]
	private IEnumerator 丟丙丞丐世七丑万七() { }

}
