//Type is in global namespace

internal sealed class PlantTheBombController : VTableHolder, 业丐丌专七丞丙丘丌
{
	public enum 上下丛三东丄上下一
	{
		None = 0,
		KillWin = 1,
		BombExplodeWin = 2,
		TimedOutWin = 3,
		TimedOutDraw = 4,
		BombDefuseWin = 5,
	}

	[CompilerGenerated]
	private sealed class 丌丅丕下丏丕与丅一 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlantTheBombController <>4__this; //Field offset: 0x20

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
		public 丌丅丕下丏丕与丅一(int <>1__state) { }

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

	private enum 丕丏万丌一丞丒丅一
	{
		none = 0,
		plantingMyCommand = 1,
		plantingEnemyCommand = 2,
		defusing = 3,
	}

	public enum 丘上丟专丙丐一与丆
	{
		Waiting = 0,
		InRound = 1,
		NotInRound = 2,
		ChangingSides = 3,
		End = 4,
		None = 5,
	}

	private enum 东下丞丙专丑专下丗
	{
		notActivated = 0,
		activated = 1,
		defused = 2,
		exploded = 3,
	}

	internal static PlantTheBombController 丞丙丞丈东丝丛丅专; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<int, int> 丞丑七丄丏七丁一丅; //Field offset: 0x8
	private string 下丛不与世丗丏丘丑; //Field offset: 0x30
	internal double 丏与一丟丕丗丞丌丑; //Field offset: 0x38
	internal int 万丝下丅不东万不丙; //Field offset: 0x40
	internal bool 丁丘丆丙一东丛下丕; //Field offset: 0x44
	internal bool 丂丆七丘丞与丂丂丞; //Field offset: 0x45
	private double 上丟丛丟东丂不丆丂; //Field offset: 0x48
	private double 丅丞世业丅上三丞万; //Field offset: 0x50
	private double 丑三丙丟专与上丁丁; //Field offset: 0x58
	private double 不不下丈丈丆丌丆丒; //Field offset: 0x60
	private double 丏丂丐丕丞三万丁不; //Field offset: 0x68
	internal double 专丟丐且丕丝不丝丆; //Field offset: 0x70
	internal double 丁丒万丆丒丅丌丙丗; //Field offset: 0x78
	private bool 一丄三丘万丒不丌丛; //Field offset: 0x80
	private 丕丏万丌一丞丒丅一 丏七丙丁丏七七业丒; //Field offset: 0x84
	private 东下丞丙专丑专下丗 丛丙丟丌丞万丗下丟; //Field offset: 0x88
	private byte 不丘丅丑与丌业丐丟; //Field offset: 0x89
	[SerializeField]
	private PlantingZone zoneA; //Field offset: 0x90
	[SerializeField]
	private PlantingZone zoneB; //Field offset: 0x98
	[SerializeField]
	private PlantedBomb plantedBomb; //Field offset: 0xA0
	private bool 丌三业丌丛丏丄丙且; //Field offset: 0xA8
	private double 丆丄丐丒与丄专丙下; //Field offset: 0xB0
	private double 丌丘且丄世丂丄丌丂; //Field offset: 0xB8
	private double 与丞专丞业专业丕丑; //Field offset: 0xC0
	private bool 丕七丛丙丛七丈丘丗; //Field offset: 0xC8
	private bool 上丕丒丐不丄丛业不; //Field offset: 0xC9
	private 丘上丟专丙丐一与丆 下七丒丟一丆丈东丕; //Field offset: 0xCC
	private double 下丂丞业世丐世万专; //Field offset: 0xD0
	private double 丐丄专万万专丝丐丐; //Field offset: 0xD8
	private double 一上丅东丟丁一丕东; //Field offset: 0xE0
	private double 丛丘丆丅丑丄且丂上; //Field offset: 0xE8

	internal static event Action<int, int> 丞丑七丄丏七丁一丅
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public bool 一丑丂丛丝丞不丄丛
	{
		 get { } //Length: 46
	}

	public bool 丁丁丑世与东且世丙
	{
		 get { } //Length: 862
	}

	internal int 丁世丝专丒丈上丂七
	{
		 get { } //Length: 378
		 set { } //Length: 259
	}

	public double 丁丘丄不丑丞丐三万
	{
		 get { } //Length: 110
	}

	private int 丂丒丂与丌丒三丗丘
	{
		 get { } //Length: 219
	}

	internal float 丄丒专丞三丅业下且
	{
		 get { } //Length: 10
	}

	internal int 丅丏丌丌七丐丌七丘
	{
		 get { } //Length: 389
		 set { } //Length: 259
	}

	public static bool 丈丆世下专不丁丆丘
	{
		 get { } //Length: 261
	}

	internal int 丈丟丗丏万与丞丝丂
	{
		 get { } //Length: 389
		 set { } //Length: 259
	}

	internal 丘上丟专丙丐一与丆 三专丌万丟东丁上东
	{
		 get { } //Length: 401
		 set { } //Length: 259
	}

	public bool 三丛丑万丂丕丏丝丗
	{
		 get { } //Length: 405
	}

	public static int 下丙与与丕业世丛下
	{
		 get { } //Length: 477
	}

	public static bool 下丞东丐丒丛专丛业
	{
		 get { } //Length: 621
	}

	public bool 丌丏丐丕丄丆丟丄上
	{
		 get { } //Length: 1181
	}

	public bool 丌丞三丏丗专丒丄上
	{
		 get { } //Length: 870
	}

	internal int 不丌丗七且东丈丟丐
	{
		 get { } //Length: 378
		 set { } //Length: 259
	}

	public bool 丏丒上丕丏丂丌丂上
	{
		 get { } //Length: 136
	}

	internal bool 丏专丝丗丐七专七丙
	{
		 get { } //Length: 340
	}

	internal double 丒万一一丟东丁丐一
	{
		 get { } //Length: 379
		 set { } //Length: 262
	}

	public bool 丒上丛丕丛业东业东
	{
		 get { } //Length: 120
	}

	private bool 专丗三丘上丕三一专
	{
		 get { } //Length: 373
	}

	public bool 专丕丛丛与丅上丙东
	{
		 get { } //Length: 46
	}

	public bool 且丁三业丄专丁专丂
	{
		 get { } //Length: 1190
	}

	public bool 丕上七三且丙丁丅丛
	{
		 get { } //Length: 11
	}

	public float 世丌丆丐专不丑丄世
	{
		 get { } //Length: 64
	}

	private bool 丘丌丈丐三下丌专丐
	{
		 get { } //Length: 69
	}

	public static bool 丘不丅丞丈丄丄丐丆
	{
		 get { } //Length: 650
	}

	internal int 丘丏丟丈丒丝东丟下
	{
		 get { } //Length: 392
		 set { } //Length: 259
	}

	public Player_move_c 丛世三且丐丙丅业丕
	{
		 get { } //Length: 426
	}

	public static int 东三丄世丙丙下万丕
	{
		 get { } //Length: 477
	}

	internal double 东丛丕丗丕业丙丒丌
	{
		 get { } //Length: 379
		 set { } //Length: 262
	}

	public double 丝丄丑东专丆丂上丄
	{
		 get { } //Length: 127
	}

	internal static bool 丝万丐与不业丅丌七
	{
		 get { } //Length: 616
	}

	internal 上下丛三东丄上下一 丝丈丝丄专专丅丌丆
	{
		 get { } //Length: 401
		 set { } //Length: 259
	}

	internal bool 丟丄丛下专世丝且业
	{
		 get { } //Length: 388
	}

	internal float 丟三丁丏业业七七七
	{
		 get { } //Length: 10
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

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public int SelectBomberCommand(int 不丏一业不且世丁丙) { }

	[IteratorStateMachine(typeof(丌丅丕下丏丕与丅一))]
	private IEnumerator Start() { }

	private void Update() { }

	internal int 一丏万专业丈丟丏万() { }

	private bool 一业丂丆丂丅且且专() { }

	private void 丁丂万丈丞上七丅与() { }

	private void 丂丐丑上丙与丏丂丄() { }

	internal void 丂丑丑世万三业丙三(double 丁丗世下七丒丑丏丒) { }

	private void 丂丒丕丐丈不丂丅丆() { }

	private void 七且世一一丘一丏世(int 与丁丘丄丆万不丈丄, int 专业丙东丑七万且丕) { }

	[CompilerGenerated]
	internal static void 丅上三上丗丕且业丂(Action<int, int> 丁丗世下七丒丑丏丒) { }

	internal bool 丅丕与一丄丁三一丛() { }

	private void 万上丗东丙丂三三丐(丕丏万丌一丞丒丅一 丄丄丕专丗丒不丈专) { }

	internal void 万丌专七丈丙不丏丐() { }

	private void 丈丘七丂世丅丑丑丟() { }

	private void 三上上业与丗丈且丟(上下丛三东丄上下一 七丅丏不世且七丗专, int 丞丐与丏丙丕丏三丞) { }

	internal int 三下丂万丟丗丝丈三() { }

	private void 三丏丂且东丏丆上丘(int 与丁丘丄丆万不丈丄, int 专业丙东丑七万且丕) { }

	private void 上丑丑业丑丂专丙万() { }

	internal void 上丙丈东三丂丏下丒() { }

	internal void 上丟丝丅丈且丘丑万() { }

	[CompilerGenerated]
	internal static void 下丅丟丑丂丅丕丈业(Action<int, int> 丁丗世下七丒丑丏丒) { }

	internal void 下丕不丑一丝业丄丙(上下丛三东丄上下一 丁丗世下七丒丑丏丒) { }

	internal static bool 丌丈且与丅丘丞丐且() { }

	private void 丌丈且东丕丄丈三世() { }

	internal int 不丈丞丆丑丅丆东丄() { }

	private void 不与丆丕三丑上丘上() { }

	private void 不丕丘东三丙丐丆专() { }

	private void 不丘丛丄丑丌七丆世() { }

	private void 与万与丄不一丘丞丟(int 专业丙东丑七万且丕) { }

	private void 与丏丝丐万丝丘丏七() { }

	internal 丘上丟专丙丐一与丆 与丕世丛丅不丛丄上() { }

	internal int 丐丁一丙丘且业万丘() { }

	internal int 丐丈专丅丆东丈丒丗() { }

	private bool 丐不与一与一丗丒且() { }

	internal void 丑三不业丟丂东丙丕() { }

	internal double 丑丑丄万丙丙丌丈上() { }

	private void 丑且丅丂丟丕一丄丒() { }

	private void 丑且丐三丅丆东上业() { }

	private int 丒上丕丒且东丒不丂() { }

	private void 丒专丑丐丐丑丕丙东() { }

	private void 丒东丈丝丅与丁丙下() { }

	private void 专丁一丝丗世世下专() { }

	internal PlantingZone 专丈丈丛丈东丁下且() { }

	internal float 专上专丝丈丒专丏丌() { }

	internal void 专丑丐世三不上丈丅() { }

	private void 丗丁一万丝丅世专三(Hashtable 丛与丂丒丐丝专丅业) { }

	private void 丗不丄业丒丝丂一丐() { }

	private void 丗不丟丕三丒丂且一() { }

	private void 丗丙业丅丘三业世东() { }

	private void 丗丝丙丞东丗丅丆七() { }

	private int 且下且丞丒丗丆丝上() { }

	internal void 且丌丆丄丌丝丘与丁(int 丁丗世下七丒丑丏丒) { }

	private void 且丒丟丞不丐丝东丌() { }

	private void 且丛丅丂东下丟丅丐() { }

	internal double 丕一丄丝丑丒不丝丐() { }

	internal void 丕丌丞不丌业世一丁(丘上丟专丙丐一与丆 丁丗世下七丒丑丏丒) { }

	private void 丕与丕丐一丈万丐不(int 专业丙东丑七万且丕) { }

	private void 丕丒丘丝丆七与与丄() { }

	private void 丕丛七丛丈丑丄丆不() { }

	private PlantingZone 世万丟七丆与东与丘(int 丒丐丑万丝丗七丕丑) { }

	private void 丘一丏丒专上七东与() { }

	internal void 丘丅业一丛丄丌下丑() { }

	private void 丘下丄丟丂丒不专丘() { }

	private void 丘丒不世东丞丒丝丅() { }

	internal 上下丛三东丄上下一 丘且丟七丏七丞上丆() { }

	internal void 丘业丛丐上丐丈丂三(int 丁丗世下七丒丑丏丒) { }

	private void 丘丟丅东专丑且丏丛() { }

	private void 丙丄丞丏丐丌专丛世() { }

	internal float 丙万丞业万丕丗与丐() { }

	private void 丙丈丆丘丁丐丟不丏(int 且丌下一业丐三一丝) { }

	internal void 丙丐丈世丐丘专东丗(PlantingZone 下丄丌丙丂丅一丐丏) { }

	internal void 丙丟丌业丂丒且丑万(double 丁丗世下七丒丑丏丒) { }

	internal void 业三丑丕丒丞上专一(int 丁丗世下七丒丑丏丒) { }

	internal void 业丗丞丕丘一丑丏丒() { }

	internal float 业世七下不丂丝与不(float 丄丝且丄丕一丑丂上, bool 上丝且丝丄丝丁丁丟 = false) { }

	private void 业丙丟丕与丝丙丄丆(上下丛三东丄上下一 丘丁丒且丐丝丝专丕, int 丞丐与丏丙丕丏三丞) { }

	private void 丛三丆丐专且丏丙丁(bool 丁专丑丄丌丐丂丅丅 = false) { }

	private void 丛上丂丅丒下丝丈丝() { }

	private void 丛丒丑丞丘丆丈丈丘() { }

	private void 丛丛与且丅一丌丅与() { }

	private void 丛东万万丕七丒下丘() { }

	private void 东下丂丌一专丑上丌(int 专业丙东丑七万且丕) { }

	private PlantingZone 东与万丗丌丁丌丙东() { }

	internal void 东丐丟丑丌丄丑业丐(int 丁丗世下七丒丑丏丒) { }

	internal void 东专丙丛丙上丄丘不() { }

	private void 东丗与丞丌丝丄丟丒() { }

	private void 丝丂丄与万丈丐东丑() { }

	private void 丞丌业专丈丄世丂业(丘上丟专丙丐一与丆 丄丞丑丟丌丏丆丛下) { }

	internal void 丞丙丈丞丙丄与丑且(int 丁丗世下七丒丑丏丒) { }

	private void 丟丂丙三丌上世东一() { }

	internal void 丟不丅丟丙丛业世丑(Player_move_c 丘丂三丕与丛东一业) { }

	internal bool 丟丒丛丅丏业丘不丗() { }

	private void 丟丗丟丕丕万世且丐() { }

	private void 丟丙一世万丁丞与上() { }

}
