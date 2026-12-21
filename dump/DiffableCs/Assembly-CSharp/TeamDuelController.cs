//Type is in global namespace

internal sealed class TeamDuelController : MonoBehaviour, 丂丘东丈三丏专丈专
{
	internal enum 丌丄丑丌丙万丝与丑 : int
	{
		None = 0,
		Start = 1,
		Playing = 2,
		FinishedRound = 3,
		NewRound = 4,
		Finished = 5,
	}

	[CompilerGenerated]
	private sealed class 丌丑丞丄丒三业东东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TeamDuelController <>4__this; //Field offset: 0x20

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
		public 丌丑丞丄丒三业东东(int <>1__state) { }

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
	private sealed class 丘丙丁丁专丆丞丝丈 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TeamDuelController <>4__this; //Field offset: 0x30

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
		public 丘丙丁丁专丆丞丝丈(int <>1__state) { }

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

	internal static TeamDuelController 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	private const int 丘丆业且一丁丒一一; //Field offset: 0x0
	private const float 丗业下丁丑与上丑七; //Field offset: 0x0
	private const float 且丛下丈丕丐丙丞丆; //Field offset: 0x0
	private const float 丐世一三丂丞丟七专; //Field offset: 0x0
	private const float 一丏丌万不丈丕且且; //Field offset: 0x0
	private const int 丝丂丁丁丘世业丂万; //Field offset: 0x0
	private const int 丁上下丐七丝一且丂; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32> 丏丙七丑丂丑专丁丞; //Field offset: 0x8
	public 丌丄丑丌丙万丝与丑 roomStatus; //Field offset: 0x20
	private float 丛丛一丂丞世七与丄; //Field offset: 0x24
	private bool 丙丈丅丂丙专专丛丗; //Field offset: 0x28
	private float 丟丂七且七丗丕丙三; //Field offset: 0x2C
	private float 且丌丌丂丑业丌世且; //Field offset: 0x30
	private float 丒丒万丏丒丄丐丗世; //Field offset: 0x34
	private float 丘业丌东丄丐三丒丂; //Field offset: 0x38
	private PhotonView 丙一丝丑下丑丞丈与; //Field offset: 0x40
	[HideInInspector]
	public bool betsEnabled; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> blueTeam; //Field offset: 0x50
	[SerializeField]
	internal List<NetworkStartTable> redTeam; //Field offset: 0x58
	public List<万不丝丐丝丘丈且丌> connectingBlueTeam; //Field offset: 0x60
	public List<万不丝丐丝丘丈且丌> connectingRedTeam; //Field offset: 0x68
	internal List<NetworkStartTable> 东上下丈丒下丐丁丄; //Field offset: 0x70
	private List<万不丝丐丝丘丈且丌> 丆三七不丄东丈与万; //Field offset: 0x78
	public bool playerStarted; //Field offset: 0x80
	public int myTeamInDuel; //Field offset: 0x84
	private bool 丝丞与丟丁专丟不丛; //Field offset: 0x88
	private string 世丕世丙丛不一丞且; //Field offset: 0x90
	public int roundsPlayed; //Field offset: 0x98
	private Int32[] 丙一丄专丒丛丘丘丌; //Field offset: 0xA0
	public bool finalRound; //Field offset: 0xA8
	private bool 且丌一东丅丗丈世丂; //Field offset: 0xA9
	public bool isGo; //Field offset: 0xAA
	public bool showGoInterface; //Field offset: 0xAB
	public bool goInterfaceShowed; //Field offset: 0xAC
	private bool 丗丒丂且专丄下世丑; //Field offset: 0xAD
	private float 丏丙丐丅丌丄三三丅; //Field offset: 0xB0
	public bool myPlayerDead; //Field offset: 0xB4
	public bool roundEndFade; //Field offset: 0xB5
	private float 丙万丝丌七丄丈丘丞; //Field offset: 0xB8
	private bool 万丄丈世丙丅丞与七; //Field offset: 0xBC
	public bool spectatorModeStarted; //Field offset: 0xBD

	internal static event Action<Int32> 丏丙七丑丂丑专丁丞
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	private static int 七丈下丄下丞不丞丟
	{
		private get { } //Length: 102
	}

	public bool 丄业丛一丁一丛丞丁
	{
		 get { } //Length: 67
	}

	public int 万丞丅丝上丆丄下丈
	{
		 get { } //Length: 229
	}

	public int 丒丂丝东不业不丈下
	{
		 get { } //Length: 229
	}

	public bool 丒丗丟丌丘丈丆丄世
	{
		 get { } //Length: 64
	}

	public TeamDuelUI 丕丙三丒三丛丁专东
	{
		 get { } //Length: 151
	}

	public bool 世与世丒且丁丈专丁
	{
		 get { } //Length: 26
	}

	public bool 丛丘东业丆丑丆丙丁
	{
		 get { } //Length: 393
		 set { } //Length: 369
	}

	public float 丝丆丙丕丏丆世丒三
	{
		 get { } //Length: 6
	}

	public 丌丄丑丌丙万丝与丑 丟丝丌丘丏专丕与下
	{
		 get { } //Length: 260
		 set { } //Length: 365
	}

	public TeamDuelController() { }

	private void Awake() { }

	public int get_blueTeamWins() { }

	public bool get_calculateRatingOnNullPlayer() { }

	public bool get_canPause() { }

	public TeamDuelUI get_duelUI() { }

	public bool get_isMaster() { }

	public int get_redTeamWins() { }

	public 丌丄丑丌丙万丝与丑 get_roomStatusGlobal() { }

	public bool get_spawnSide() { }

	public float get_timeLeft() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public bool OnMyPlayerKilled() { }

	private void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public void set_roomStatusGlobal(丌丄丑丌丙万丝与丑 丒丂丐丘丂三丅丐丕) { }

	public void set_spawnSide(bool 丒丂丐丘丂三丅丐丕) { }

	private void Update() { }

	private static int 一专丌丟丒丒丑与丅() { }

	[CompilerGenerated]
	internal static void 丁七下丌三且丁丙丟(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	private void 丁丄丛丏万丆丘丞一() { }

	private void 丁丏丄丄丅丒丅丆丈() { }

	private void 七丛丏上三丙丙丒丟() { }

	internal void 丄丄上业丟丅丁丆丟(float 且丛下丈丕丐丙丞丆) { }

	internal void 丆丒丟丈丞上下丆丈(UISprite[] 丞七丌下丌丂丗丌丝) { }

	private void 万专专丙丕丗丆丆丕() { }

	private void 万丙丅丕三丈丟丙丕() { }

	internal void 丈丄上丒丗东丒专下() { }

	[IteratorStateMachine(typeof(丘丙丁丁专丆丞丝丈))]
	internal IEnumerable 丈丄上丒丗东丒专下(float 世专丏丘丌下业与丄) { }

	internal void 丈丞丟丂专丂丒丆丝() { }

	private int 上丅丑专丛业七丙七() { }

	private void 上不丝丄丟丆丕业世() { }

	[CompilerGenerated]
	internal static void 下丆不丝七下世业下(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	internal void 丌丆丁丂下丐丏一丂() { }

	internal void 不丁丒丐下丅七丝上(int 丏丄丂不世丏且上丐, int 业且丏丂下丆丟三丞, int 世东世丗丐东且丅专) { }

	internal void 与且世丟七业丙丏丄() { }

	internal void 丏且丁丆业丐世不万(float 丆下且丝丝丒专丗不) { }

	private void 丑万丑丟丆专上丕丏(int 丞与专上七丒丝丆上, int 丈与东丆丈丈丁丄丐, int 丛丏丗丗专专下丕丈, int 与丑丁丙丏丁丈一丌, Int32[] 丄下上不七丏七丌丙) { }

	private void 专丗丙不三丆专丐与(float 且丞丅业下下世丛丆, float 且丛下丈丕丐丙丞丆) { }

	private void 丗丛丝丌一业万丌丂(bool 丟丁丈世丒丌上世丄) { }

	private bool 且丅丙丗且丘丂丐业() { }

	internal void 丕丆丂丗业丝丈与下() { }

	internal void 世七且丅丙丄丕丗一() { }

	internal void 丙丏丗万丆万三丘不() { }

	private bool 业丟七丑且东丟专上() { }

	private void 丛丝不丈丄丐丈丐丒(丌丄丑丌丙万丝与丑 丑下丘丂丒丗与丘上) { }

	private void 东丝七且丕丅世丘不() { }

	[IteratorStateMachine(typeof(丌丑丞丄丒三业东东))]
	private IEnumerator 东丞业丄丛丄一丗丁() { }

	internal void 丝丑丂丙丈丗七七不(float 且丛下丈丕丐丙丞丆) { }

	private void 丟七业东世丟丈上丌(bool 丟丆丕上丈丗三丝丁 = false) { }

	private int 丟丙万上丁三丁丂且() { }

}
