//Type is in global namespace

internal sealed class PlantTheBombController : VTableHolder, 丂丘东丈三丏专丈专
{
	internal enum 丁业丆丈丝丄丄丆丂 : int
	{
		Waiting = 0,
		InRound = 1,
		NotInRound = 2,
		ChangingSides = 3,
		End = 4,
		None = 5,
	}

	internal enum 丆丝业丟东丁丌丌三 : int
	{
		None = 0,
		KillWin = 1,
		BombExplodeWin = 2,
		TimedOutWin = 3,
		TimedOutDraw = 4,
		BombDefuseWin = 5,
	}

	[CompilerGenerated]
	private sealed class 丐丂七丅丗丏且丗且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlantTheBombController <>4__this; //Field offset: 0x20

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
		public 丐丂七丅丗丏且丗且(int <>1__state) { }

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

	private enum 东与与上一丁万丆丄 : byte
	{
		notActivated = 0,
		activated = 1,
		defused = 2,
		exploded = 3,
	}

	private enum 丝丏万下丛丁丗上且 : int
	{
		none = 0,
		plantingMyCommand = 1,
		plantingEnemyCommand = 2,
		defusing = 3,
	}

	internal static PlantTheBombController 下专专丆丞下东丂万; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32, Int32> 丑上不与丆丆丄三丙; //Field offset: 0x8
	private string 丐丂丗专下不丞七丌; //Field offset: 0x30
	internal double 专世上世不丗不丘丛; //Field offset: 0x38
	internal int 世丑丅与世上丏东一; //Field offset: 0x40
	internal bool 丙下且丟丁下丈下丆; //Field offset: 0x44
	internal bool 专三下七且丅丂丝专; //Field offset: 0x45
	private double 万丞丘上七丄丏一丏; //Field offset: 0x48
	private double 万丅丈丟丒丕丆不丄; //Field offset: 0x50
	private double 三丅丛丂上丐三丒业; //Field offset: 0x58
	private double 业丙丗丅丟丛丙丑丟; //Field offset: 0x60
	private double 丐上丄丗丏丆业下丑; //Field offset: 0x68
	internal double 专丑丁东且丌丌丟丏; //Field offset: 0x70
	internal double 丘丑丂东丈且丗丕不; //Field offset: 0x78
	private bool 丐丝丝丞丙丞丐丘丙; //Field offset: 0x80
	private 丝丏万下丛丁丗上且 上丝丌丐丗东丛三东; //Field offset: 0x84
	private 东与与上一丁万丆丄 丄丄丙世丞丁丝上一; //Field offset: 0x88
	private byte 专与三丄丟丆丞万丞; //Field offset: 0x89
	[SerializeField]
	private PlantingZone zoneA; //Field offset: 0x90
	[SerializeField]
	private PlantingZone zoneB; //Field offset: 0x98
	[SerializeField]
	private PlantedBomb plantedBomb; //Field offset: 0xA0
	private bool 且丆丐与不万下丑丟; //Field offset: 0xA8
	private double 丄丂东不丑与丒丗丆; //Field offset: 0xB0
	private double 不丑且丞丌丝丗丕丒; //Field offset: 0xB8
	private double 丁丅丟丏丟不七丌不; //Field offset: 0xC0
	private bool 七丏丈丘丑且丑万丌; //Field offset: 0xC8
	private bool 丟且丆丈业丗下且丁; //Field offset: 0xC9
	private 丁业丆丈丝丄丄丆丂 丂丝丝三丐丐丆丆不; //Field offset: 0xCC
	private double 上上丛丄丛丏丘不丛; //Field offset: 0xD0
	private double 丗丒丆七丙丐万丞丟; //Field offset: 0xD8
	private double 丞丂三丈且丌丞一业; //Field offset: 0xE0
	private double 且丏业丏丕不一一丂; //Field offset: 0xE8

	internal static event Action<Int32, Int32> 丑上不与丆丆丄三丙
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal 丁业丆丈丝丄丄丆丂 丁与专丝万丐且七丆
	{
		internal get { } //Length: 401
		internal set { } //Length: 259
	}

	internal bool 丄与下丝丙丂三丆七
	{
		internal get { } //Length: 340
	}

	public bool 丅一一丝与世丈世上
	{
		 get { } //Length: 1181
	}

	public static bool 丅世丘丅丐丂丞丅丁
	{
		 get { } //Length: 621
	}

	public static int 丈丆业一丁万丂不丄
	{
		 get { } //Length: 477
	}

	private bool 丈丝上丈丌三丁且丐
	{
		private get { } //Length: 69
	}

	public bool 下丈丕丄丘上上丂丌
	{
		 get { } //Length: 46
	}

	public bool 下下万七下丘三业丈
	{
		 get { } //Length: 136
	}

	internal float 下丏且丗三丐丏丝三
	{
		internal get { } //Length: 10
	}

	private int 不丐上不业丞丝业丒
	{
		private get { } //Length: 219
	}

	public bool 与丟一丌丐三丕丒丙
	{
		 get { } //Length: 46
	}

	public Player_move_c 丏丌丏丝丁世丙万下
	{
		 get { } //Length: 426
	}

	public bool 丑与且丅七丒丑东且
	{
		 get { } //Length: 11
	}

	public static int 丑丑丛世上丏丒不丑
	{
		 get { } //Length: 477
	}

	internal int 丑业丐丁三丐与丆丅
	{
		internal get { } //Length: 389
		internal set { } //Length: 259
	}

	public bool 丒七丅上丒丒丆专东
	{
		 get { } //Length: 405
	}

	public float 丒三丅一丂万丈丘丛
	{
		 get { } //Length: 64
	}

	internal 丆丝业丟东丁丌丌三 丒下丐丑万丕丝丄丅
	{
		internal get { } //Length: 401
		internal set { } //Length: 259
	}

	internal double 丒丕丐不丛丕一七丝
	{
		internal get { } //Length: 379
		internal set { } //Length: 262
	}

	internal int 专不丗万专万丐上东
	{
		internal get { } //Length: 392
		internal set { } //Length: 259
	}

	internal double 丗世丛丂世丟上丄且
	{
		internal get { } //Length: 379
		internal set { } //Length: 262
	}

	public bool 且丂世上与东丏与上
	{
		 get { } //Length: 870
	}

	private bool 丕七不东丏丐丗丂丙
	{
		private get { } //Length: 373
	}

	internal int 世不丆丆丐且世丅丛
	{
		internal get { } //Length: 378
		internal set { } //Length: 259
	}

	internal int 丘七丞丄业万丂丘丆
	{
		internal get { } //Length: 378
		internal set { } //Length: 259
	}

	internal int 丘丄丗上下东丞上三
	{
		internal get { } //Length: 389
		internal set { } //Length: 259
	}

	public double 丘业丌东丄丐三丒丂
	{
		 get { } //Length: 110
	}

	public bool 丙丐丝万上丄丙万丕
	{
		 get { } //Length: 862
	}

	internal float 丙丑丑丕丞与丑丐丂
	{
		internal get { } //Length: 10
	}

	public bool 业丈下丟丂丞七丁丞
	{
		 get { } //Length: 120
	}

	internal bool 丛丁三与丂专丂丏三
	{
		internal get { } //Length: 388
	}

	public double 丝丆丙丕丏丆世丒三
	{
		 get { } //Length: 127
	}

	public static bool 丝丈专上丅下万丕丈
	{
		 get { } //Length: 650
	}

	public bool 丝丌丞三七丟丁东万
	{
		 get { } //Length: 1190
	}

	public static bool 丝丕丕丂丏下上丛丕
	{
		 get { } //Length: 261
	}

	internal static bool 丞丁丂万三丁下丒丂
	{
		internal get { } //Length: 616
	}

	private static PlantTheBombController() { }

	public PlantTheBombController() { }

	private void Awake() { }

	public void FillAllValues() { }

	public static bool get_BlockControls() { }

	public static bool get_BlockScoreAndKillStreak() { }

	public Player_move_c get_BombActorPlayerMoveC() { }

	public double get_goTimer() { }

	public bool get_IsBombDefused() { }

	public bool get_isEnemyTeamBomberRole() { }

	public bool get_isEnemyTeamWithBombIcon() { }

	public bool get_isEnemyTeamWithCuttersIcon() { }

	public bool get_isGo() { }

	public bool get_isInRound() { }

	public bool get_isMyTeamBomberRole() { }

	public bool get_isMyTeamWithBombIcon() { }

	public bool get_isMyTeamWithCuttersIcon() { }

	public bool get_isShowGo() { }

	public float get_myRespawnCooldown() { }

	public static bool get_ReduceSensitiviity() { }

	public static int get_teamOnePlayersAlive() { }

	public static int get_teamTwoPlayersAlive() { }

	public double get_timeLeft() { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	private void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public int SelectBomberCommand(int 世东世丗丐东且丅专) { }

	[IteratorStateMachine(typeof(丐丂七丅丗丏且丗且))]
	private IEnumerator Start() { }

	private void Update() { }

	internal float 一丁专丞丄丄与上且() { }

	private void 一七丑丁丁且丝丂丏() { }

	private void 一丅丛丒三万东丙丝(丆丝业丟东丁丌丌三 丈万业丈丒丐且丒与, int 丟丒丝世丂丂不丕下) { }

	private void 一丏丄丛专东丂东丈() { }

	private void 一丛世丌丏丟丆丈上() { }

	private void 丁丁且丑丄下不东丐() { }

	internal void 丁丏丞丝丞丝七丐三(double 丒丂丐丘丂三丅丐丕) { }

	internal int 丁丕丌丈丗丁丛丆七() { }

	internal void 丂丂丅专丏丞丕丄丗(int 丒丂丐丘丂三丅丐丕) { }

	private void 丂丅丒丁丄与丄丒丁() { }

	internal void 丂与与丏专上丁丌丑() { }

	internal void 丂丏丐丒与世丌丛丗(PlantingZone 丒丑一且三业丗丏且) { }

	private void 丂丒丟丆万世业丆丙(丝丏万下丛丁丗上且 丁丄专业三丝业世丙) { }

	private void 七万丝丄丗丐丛丁且(int 丞与专上七丒丝丆上) { }

	internal static bool 七丌丝丗下丞丑丙丌() { }

	private PlantingZone 七丐丕万七丑下丅世(int 丄三东丂丘丅丅丄一) { }

	private int 七丕东丐丏丐万业丗() { }

	private void 丄业不丗丙七丟丌一() { }

	[CompilerGenerated]
	internal static void 丄业丑不一丅丄丄不(Action<Int32, Int32> 丒丂丐丘丂三丅丐丕) { }

	private void 丅丘丛下且丁丅丈丒() { }

	private void 丅丙丗丂丑不丏丕丘() { }

	private void 丅丝与丞一丄丌丗丑() { }

	internal float 丆丈丌三丌丑专丈丙() { }

	internal void 丆丐丑与丑丛东丗丞(int 丒丂丐丘丂三丅丐丕) { }

	private void 丆丕万业三上丈丂与() { }

	internal void 万丌丐业丂三丑且丟() { }

	private void 万世丘七丑丟丌万七() { }

	internal void 丈丄丅业丒丘丑丘世() { }

	private void 丈上世丈上丂丑丗一() { }

	internal bool 丈下一丈七业丒丄东() { }

	private void 丈下丏丌且业丛丒丁(Hashtable 丄丛丅万三三丌丐不) { }

	private void 三丆不万丒丅丆丝与() { }

	internal void 三丕业业一三丅丁一(int 丒丂丐丘丂三丅丐丕) { }

	private void 三东七丆七丌丈不丝() { }

	private void 上丆丁丄丐丄丐丛下() { }

	private void 上不丝丄丟丆丕业世(丆丝业丟东丁丌丌三 万丌一丌丟丑丝丆上, int 丟丒丝世丂丂不丕下) { }

	internal PlantingZone 上丒丅丙七丛专丂丛() { }

	private void 上专丌下丞丞东丘丐() { }

	private void 下丄丑丑三丕三丕丞() { }

	private void 下万丌丅丈丌世上三() { }

	private void 下且一丗一丘专丐丌() { }

	private void 丌丕七丁丕丛不东与() { }

	internal int 不七丕丆七丏丗丂一() { }

	private void 不丄不丝丄丆东不世() { }

	private int 不万三下丑且丞与丟() { }

	private void 不丒丑丛一七丂与一() { }

	internal int 不丕丑一丏丈万丆丞() { }

	private void 不丝丑专丟丁丄东三(int 丝丑七丌万丁丆七丏) { }

	internal void 与丈丌丏上与丒专丞() { }

	private bool 与专丐丙丕丄丟丄业() { }

	private void 与世丅专丞上丕丘丅(int 丌丝丞丁丟丈业万丏, int 丝丑七丌万丁丆七丏) { }

	private void 丏丒丂丗丕一丘丕丌() { }

	private void 丐丈丝丝丑丐东丑丆(bool 丁丏丟丝丗万丒丂不 = false) { }

	internal void 丑一丕丐东不七丐丂(丆丝业丟东丁丌丌三 丒丂丐丘丂三丅丐丕) { }

	private void 丑丄东丕丛丏东一丐() { }

	private void 丑三与万丑丆丘丑丟() { }

	private void 丒丁万与一丙丂丞三() { }

	internal void 丒丞丌丈下丑丟三丌(int 丒丂丐丘丂三丅丐丕) { }

	private void 专一丟专世丝丒万丈(int 丝丑七丌万丁丆七丏) { }

	internal int 专丆丙丐三丛丆万上() { }

	internal double 专且丆丛丁丂丏七丙() { }

	private void 专业东丈丏三丁丌丟() { }

	private void 丗丄不丆东丝丏专丙() { }

	private void 丗丛丏丙丁世丙丘丅() { }

	internal 丆丝业丟东丁丌丌三 且丂世丕万专七丄不() { }

	internal double 且丆丑丏丒业丌丕丘() { }

	private void 丕丏丑丝丘丆上丟下() { }

	private bool 丕丝丁不丅丞三丂与() { }

	private void 丘与丐三东业丂三丗() { }

	internal int 丘丗丑丌丈丟丈丄东() { }

	internal void 丙万丕丑丛业专丛三() { }

	internal void 丙丈业丙丌丘丞丐三() { }

	internal void 丙丈丞东丂下丅与丁() { }

	private void 丙三一世丁丒丛专丏() { }

	private void 丙丏丈丐丘与下三丞(int 丌丝丞丁丟丈业万丏, int 丝丑七丌万丁丆七丏) { }

	private void 丙丏且丄丞丏世丕业(int 丝丑七丌万丁丆七丏) { }

	private void 丙丏东丂丐三丂下七() { }

	internal void 丙丒专下丏世丄丙与(Player_move_c 且丈丂下万专丆丅丅) { }

	private void 丙东下专七一丏丕一() { }

	private void 业一丙丅丏且丈且丗() { }

	private void 业与不且且丝与丑丙() { }

	internal bool 业丐专下丌不丂丞丛() { }

	internal 丁业丆丈丝丄丄丆丂 业丐丝专丏丁丙世丈() { }

	private void 业丗三丟丟丄七丙不(丁业丆丈丝丄丄丆丂 世丐丏丛东丈丒与万) { }

	internal float 业丟业与丑万丌丌且(float 丌丁业丒万与丄万七, bool 丑丏丟丅丞丑丁丕七 = false) { }

	private PlantingZone 丛丝丘丐丕丝丂丟丒() { }

	[CompilerGenerated]
	internal static void 东丆丘业业一不丙丙(Action<Int32, Int32> 丒丂丐丘丂三丅丐丕) { }

	internal void 东丌与东丞丄丆不一(int 丒丂丐丘丂三丅丐丕) { }

	private void 丝丝与丙三不丌丁丐() { }

	internal void 丝丞丘与丈丛不世且(double 丒丂丐丘丂三丅丐丕) { }

	internal void 丞与万世东世丕万丝() { }

	internal void 丞东业不丄与丏丆丈(丁业丆丈丝丄丄丆丂 丒丂丐丘丂三丅丐丕) { }

}
