//Type is in global namespace

internal sealed class TeamDuelController : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	[CompilerGenerated]
	private sealed class 丂丁与丄丆且一专丂 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TeamDuelController <>4__this; //Field offset: 0x30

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
		public 丂丁与丄丆且一专丂(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum 上一丐七与丛丐丑丏
	{
		None = 0,
		Start = 1,
		Playing = 2,
		FinishedRound = 3,
		NewRound = 4,
		Finished = 5,
	}

	[CompilerGenerated]
	private sealed class 业丙丑丏不丘丕万丄 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TeamDuelController <>4__this; //Field offset: 0x20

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
		public 业丙丑丏不丘丕万丄(int <>1__state) { }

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

	internal static TeamDuelController 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	private const int 丘上丑与丗丒万丆丏; //Field offset: 0x0
	private const float 东丆丁丕丙丒丞丑七; //Field offset: 0x0
	private const float 下丈一一且丕丕丆丗; //Field offset: 0x0
	private const float 丐东丂丞丈且丈不东; //Field offset: 0x0
	private const float 丘丄丆丗丟三丏万东; //Field offset: 0x0
	private const int 上丑丂丑万丌丛三丐; //Field offset: 0x0
	private const int 丏专丕且且丄丞丁不; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<int> 一丛丌万丌且丏专丈; //Field offset: 0x8
	public 上一丐七与丛丐丑丏 roomStatus; //Field offset: 0x20
	private float 下丏世丕万丁丗丑不; //Field offset: 0x24
	private bool 丑丒丗丐丟丕丆丌与; //Field offset: 0x28
	private float 三丛三丙丒丟丝业丝; //Field offset: 0x2C
	private float 万丗丑丗三丄丂丗与; //Field offset: 0x30
	private float 丌丈上东丄三东万七; //Field offset: 0x34
	private float 丁丘丄不丑丞丐三万; //Field offset: 0x38
	private PhotonView 丘丐丑丕丈丞丙且丆; //Field offset: 0x40
	[HideInInspector]
	public bool betsEnabled; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> blueTeam; //Field offset: 0x50
	[SerializeField]
	internal List<NetworkStartTable> redTeam; //Field offset: 0x58
	public List<东丌不丁万万万丒七> connectingBlueTeam; //Field offset: 0x60
	public List<东丌不丁万万万丒七> connectingRedTeam; //Field offset: 0x68
	internal List<NetworkStartTable> 丞丐不丏丌丞丕丗一; //Field offset: 0x70
	private List<东丌不丁万万万丒七> 丐丟丟丛丑丂丄丟东; //Field offset: 0x78
	public bool playerStarted; //Field offset: 0x80
	public int myTeamInDuel; //Field offset: 0x84
	private bool 丛丕丅不丈丘丈丝丑; //Field offset: 0x88
	private string 且丆丙业七三丏丛丒; //Field offset: 0x90
	public int roundsPlayed; //Field offset: 0x98
	private int[] 上丙丟丆丐丏丈丑专; //Field offset: 0xA0
	public bool finalRound; //Field offset: 0xA8
	private bool 丈丁丞上专世东丝三; //Field offset: 0xA9
	public bool isGo; //Field offset: 0xAA
	public bool showGoInterface; //Field offset: 0xAB
	public bool goInterfaceShowed; //Field offset: 0xAC
	private bool 专丘丑丞丝丒七丌丛; //Field offset: 0xAD
	private float 丑丘业丄丛上丘三丑; //Field offset: 0xB0
	public bool myPlayerDead; //Field offset: 0xB4
	public bool roundEndFade; //Field offset: 0xB5
	private float 不三丄丒丂丂丝上丒; //Field offset: 0xB8
	private bool 丕丁万丄丁丑丙丄丛; //Field offset: 0xBC
	public bool spectatorModeStarted; //Field offset: 0xBD

	internal static event Action<int> 一丛丌万丌且丏专丈
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	private static int 丁丑丝世丟丑三东且
	{
		 get { } //Length: 102
	}

	public TeamDuelUI 丂丁三世丏与东专丑
	{
		 get { } //Length: 151
	}

	public bool 丆上不万七万丟丑三
	{
		 get { } //Length: 393
		 set { } //Length: 369
	}

	public bool 万三不丁丆丘丆丑专
	{
		 get { } //Length: 64
	}

	public bool 与万且丏丗丄丝丏丛
	{
		 get { } //Length: 26
	}

	public int 丑丑丆丂世丞业与丄
	{
		 get { } //Length: 229
	}

	public 上一丐七与丛丐丑丏 丙丑丗丝丁与专世丆
	{
		 get { } //Length: 260
		 set { } //Length: 365
	}

	public float 丝丄丑东专丆丂上丄
	{
		 get { } //Length: 6
	}

	public int 丝世丑丁丑世丟下丐
	{
		 get { } //Length: 229
	}

	public bool 丟一万三东丑丆丄丏
	{
		 get { } //Length: 67
	}

	public TeamDuelController() { }

	private void Awake() { }

	public int get_blueTeamWins() { }

	public bool get_calculateRatingOnNullPlayer() { }

	public bool get_canPause() { }

	public TeamDuelUI get_duelUI() { }

	public bool get_isMaster() { }

	public int get_redTeamWins() { }

	public 上一丐七与丛丐丑丏 get_roomStatusGlobal() { }

	public bool get_spawnSide() { }

	public float get_timeLeft() { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public bool OnMyPlayerKilled() { }

	private void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public void set_roomStatusGlobal(上一丐七与丛丐丑丏 丁丗世下七丒丑丏丒) { }

	public void set_spawnSide(bool 丁丗世下七丒丑丏丒) { }

	private void Update() { }

	internal void 一业丆丛丅下七一丏(int 下丂三丄上丏丙丅东, int 丟丘丟不丈东上丑丕, int 不丏一业不且世丁丙) { }

	internal void 丁丈东丂丛丟丅丂上(float 下丈一一且丕丕丆丗) { }

	internal void 丂一丘丐丈丏丘上七(float 下丈一一且丕丕丆丗) { }

	private void 丄且世业丏丁东丗丟() { }

	private int 丄丟丁丐丝专万丗七() { }

	private void 丅丒丐丈丈丌丆丙丗() { }

	internal void 丆丁丞丁丘且业丑与() { }

	internal void 丆丄丐丙下丌丂丗丙() { }

	internal void 丆丈丒不且与与万上() { }

	[IteratorStateMachine(typeof(业丙丑丏不丘丕万丄))]
	private IEnumerator 丈且丝丂丛下丝丗丟() { }

	internal void 不丆一七不专丅丛丂() { }

	[IteratorStateMachine(typeof(丂丁与丄丆且一专丂))]
	internal IEnumerable 不丆一七不专丅丛丂(float 东丄三丑丁丁丌丏丙) { }

	internal void 丏丁丑丛不丑丝丂丞(UISprite[] 丆世丌一丁丐丏七丏) { }

	private void 丏丂丁丙丘丐丅一丁(上一丐七与丛丐丑丏 世丅专业丈丒丛丂业) { }

	[CompilerGenerated]
	internal static void 丐丙丄丌丐东丁世业(Action<int> 丁丗世下七丒丑丏丒) { }

	private void 丑丘丂丑丗丐与丗丛(bool 业专丅专丂丙丘丁丐) { }

	internal void 丑丝丆丐不丗丞且与(float 丘下下丙丗丏世不丛) { }

	private void 专丐丛丐丐丝丟丌丑() { }

	private void 专丘丅上七丕丏丟丐() { }

	private void 且丕丐专世丗业丌丑(bool 丆丆丕丄七东丁丐丞 = false) { }

	private int 丕丄丙七上丄七丏丈() { }

	private void 丕丞丌丞丒丌丟丅下(float 且三丘下世业专丞丕, float 下丈一一且丕丕丆丗) { }

	private static int 世三七丂丕丁上上丏() { }

	[CompilerGenerated]
	internal static void 世丌专丗不丞丒七丛(Action<int> 丁丗世下七丒丑丏丒) { }

	private void 世丒东万丄不万丅丐() { }

	internal void 世丕丘丐下丅丟丗丏() { }

	private bool 丘一万丂丂与且专丕() { }

	internal void 丙下一世丌丒三一丏() { }

	private void 丙不世丂丆东丁丐且(int 且丌下一业丐三一丝, int 丞丟丟丟丞丅一下丟, int 不七不世世丝丂且丕, int 丂丄丛丏丕且丞丁丝, int[] 上丒且一丑专万业七) { }

	private void 丙东丈丅与丐上丅丌() { }

	private void 业丙丟丕与丝丙丄丆() { }

	private bool 丛丞丒丒丕且且丟丆() { }

	internal void 丟且丅不丁丌七丛丗() { }

}
