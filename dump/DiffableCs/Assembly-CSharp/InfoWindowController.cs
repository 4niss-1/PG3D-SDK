//Type is in global namespace

[DisallowMultipleComponent]
internal sealed class InfoWindowController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<专丂丕丘丄东丏丘一, Boolean> <>9__129_0; //Field offset: 0x8
		public static Func<Boolean> <>9__131_0; //Field offset: 0x10
		public static Func<专丂丕丘丄东丏丘一, Boolean> <>9__160_0; //Field offset: 0x18
		public static Func<专丂丕丘丄东丏丘一, Boolean> <>9__161_0; //Field offset: 0x20
		public static Func<专丂丕丘丄东丏丘一, Boolean> <>9__165_0; //Field offset: 0x28
		public static Func<专丂丕丘丄东丏丘一, Boolean> <>9__166_0; //Field offset: 0x30
		public static Func<专丂丕丘丄东丏丘一, Boolean> <>9__167_0; //Field offset: 0x38
		public static Func<专丂丕丘丄东丏丘一, Boolean> <>9__168_0; //Field offset: 0x40
		public static Func<专丂丕丘丄东丏丘一, Boolean> <>9__186_0; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal bool 丂下丕丐丗丁丘不且(专丂丕丘丄东丏丘一 x) { }

		internal bool 七专七丛丁世一丑东(专丂丕丘丄东丏丘一 x) { }

		internal bool 七专丗丘东丒丞上丒() { }

		internal bool 三丆丆丆一丏下世万(专丂丕丘丄东丏丘一 x) { }

		internal bool 三丗上且万丁丒丐丏(专丂丕丘丄东丏丘一 x) { }

		internal bool 下丟下丄丟丁丄丗丐(专丂丕丘丄东丏丘一 x) { }

		internal bool 专丅丒上一丛与丐一(专丂丕丘丄东丏丘一 x) { }

		internal bool 且丟丅业丅下业三丞(专丂丕丘丄东丏丘一 x) { }

		internal bool 丞丁与丛七丗丌东丒(专丂丕丘丄东丏丘一 i) { }

	}

	[CompilerGenerated]
	private sealed class 一丞专丏丑与专丑一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 专丂丕丘丄东丏丘一 tw; //Field offset: 0x20
		public InfoWindowController <>4__this; //Field offset: 0x28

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
		public 一丞专丏丑与专丑一(int <>1__state) { }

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

	private sealed class 丁丁丛上丅专专丏七 : 专丂丕丘丄东丏丘一
	{
		public string 丝丝专丟丂业丏丛世; //Field offset: 0x20
		public string 三专丒丟不丟丗丟丌; //Field offset: 0x28

		public 丁丁丛上丅专专丏七(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 丂丅丞三三专与下丏 : 专丂丕丘丄东丏丘一
	{
		private ClanWarV2TaskAchieveBox 与业世一丛东丅丝丝; //Field offset: 0x20
		public 不专三下与丟专丗丌 丐万专三丂专丆业与; //Field offset: 0x28

		public 丂丅丞三三专与下丏(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 丂丛业丒万丏丒丒万 : 专丂丕丘丄东丏丘一
	{
		public string 丆丂七万丝上万一七; //Field offset: 0x20
		public string 丟下七丁七万丅专丞; //Field offset: 0x28
		public string 三专丒丟不丟丗丟丌; //Field offset: 0x30
		public Texture 上丁丑丙丁丒万丗丗; //Field offset: 0x38

		public 丂丛业丒万丏丒丒万(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

		private void 丑丕丑且丘丞丑丘丞(Texture 三不世丛丟丄丘专丙) { }

	}

	private enum 七丙丛一丏七丙业丕 : int
	{
		None = 0,
		infoBox = 1,
		processDataBox = 2,
		blockClick = 3,
		DialogBox = 4,
		QuestMessage = 5,
		RestoreInventory = 6,
		DeveloperConsoleMini = 7,
		AchievementMessage = 8,
		BattleInvite = 9,
		SquadInvite = 10,
		BasicBox = 11,
		VipBox = 12,
		ClanSiegeInvite = 13,
		OfferwallReward = 14,
		Text = 15,
		IconText = 16,
		ChallengeProgressBox = 17,
		ChallengeDoneBox = 18,
		TimerWindow = 19,
		ServerMessage = 20,
		ClanWarInvite = 21,
		ClanWarTaskDone = 22,
		ClanWarStartEnd = 23,
		ClanWarRaidStart = 24,
		ClanWarTest = 25,
		FreePlayTaskProgress = 26,
		PixelPassTask = 27,
		ClanWarV2Task = 28,
	}

	private sealed class 七业一专三丘不与丐 : 专丂丕丘丄东丏丘一
	{
		public string 丈丒丟丁丐丁丝丝东; //Field offset: 0x20
		public string 三专丒丟不丟丗丟丌; //Field offset: 0x28

		public 七业一专三丘不与丐(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 丅丅一丑不上七与丕 : 专丂丕丘丄东丏丘一
	{
		private ClanWarStartEndAchieveBox 与业世一丛东丅丝丝; //Field offset: 0x20
		public bool 与丈丘丛三七七丑上; //Field offset: 0x28

		public 丅丅一丑不上七与丕(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 丅丗丗丑丑不丅丐业 : 专丂丕丘丄东丏丘一
	{
		public Texture 丏与与上丞丟丈丏丘; //Field offset: 0x20
		public bool 与万丑丞丛丆不丞丟; //Field offset: 0x28
		public string 丆丂七万丝上万一七; //Field offset: 0x30
		public string 三专丒丟不丟丗丟丌; //Field offset: 0x38

		public 丅丗丗丑丑不丅丐业(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

		[CompilerGenerated]
		private void 丗东丂丗一三丑与丗(UILabel 专一丅东丏东丅丘与) { }

	}

	private sealed class 万东丑上丟下丂丏上 : 专丂丕丘丄东丏丘一
	{
		private readonly string 下丈丈与专丏丄丆下; //Field offset: 0x20
		private readonly string 丈下世与丞丆丛丐丈; //Field offset: 0x28

		public 万东丑上丟下丂丏上(AchieveBox 丞丄丝世丞业万丂不, string 丆专丕东与丑东且丕, string 丈下世与丞丆丛丐丈) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 三丂专丙丞丕世丕丅 : 专丂丕丘丄东丏丘一
	{
		private PixelPassTaskAchieveBox 与业世一丛东丅丝丝; //Field offset: 0x20
		public 丘丒三丁丑丞丗丁丂 丐万专三丂专丆业与; //Field offset: 0x28

		public 三丂专丙丞丕世丕丅(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 上万丕业世丏万一不 : 专丂丕丘丄东丏丘一
	{
		private readonly string 下丈丈与专丏丄丆下; //Field offset: 0x20

		public 上万丕业世丏万一不(AchieveBox 丞丄丝世丞业万丂不, string 丆专丕东与丑东且丕) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	[CompilerGenerated]
	private sealed class 上下下丈丛世丏七丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InfoWindowController <>4__this; //Field offset: 0x20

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
		public 上下下丈丛世丏七丗(int <>1__state) { }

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

	private sealed class 上不下丏丙丕丁丆丐 : 专丂丕丘丄东丏丘一
	{

		public 上不下丏丙丕丁丆丐(AchieveBox 丞丄丝世丞业万丂不) { }

	}

	[CompilerGenerated]
	private sealed class 下丕上七丘东丞丄丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InfoWindowController <>4__this; //Field offset: 0x20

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
		public 下丕上七丘东丞丄丂(int <>1__state) { }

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
	private sealed class 与不不丕丒专丗丅世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InfoWindowController <>4__this; //Field offset: 0x20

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
		public 与不不丕丒专丗丅世(int <>1__state) { }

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

	private sealed class 丐丟丏丞丗万丒丙丌 : 专丂丕丘丄东丏丘一
	{
		private int 与丏丑专丑东一一丑; //Field offset: 0x20
		private string 七与丄丁上丄丏丘丁; //Field offset: 0x28
		private int 且丗丗专不七七东丈; //Field offset: 0x30
		private int 与专丗丁丝丄丞丌七; //Field offset: 0x34
		private bool 且与世丟丏且丂一丗; //Field offset: 0x38

		public 丐丟丏丞丗万丒丙丌(AchieveBox 丞丄丝世丞业万丂不, 万丏不世丌三三丐且 东世丂丗丄丏丁不丝, bool 且与世丟丏且丂一丗) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 丑丌丆丅专丟东上丞 : 专丂丕丘丄东丏丘一
	{
		private readonly string 下丈丈与专丏丄丆下; //Field offset: 0x20
		private readonly string 丞丌丟丈东丒丌丂丂; //Field offset: 0x28

		public 丑丌丆丅专丟东上丞(AchieveBox 丞丄丝世丞业万丂不, string 丆专丕东与丑东且丕, string 丈下世与丞丆丛丐丈) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 丑丞与丌万丁三丅丂 : 专丂丕丘丄东丏丘一
	{
		private readonly string 下丈丈与专丏丄丆下; //Field offset: 0x20

		public 丑丞与丌万丁三丅丂(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private abstract class 专丂丕丘丄东丏丘一
	{
		[CompilerGenerated]
		private bool <丟丘丏一下专东上丏>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private AchieveBox <丕丆专专丐不万丏丙>k__BackingField; //Field offset: 0x18

		public bool 不丈下丕丑一丛丈与
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public AchieveBox 专丗丅丏且丘丈丞丛
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public 专丂丕丘丄东丏丘一(AchieveBox 丞丄丝世丞业万丂不) { }

		[CompilerGenerated]
		protected void 丄丒丕下上丛丝丅不(AchieveBox 丒丂丐丘丂三丅丐丕) { }

		public override void 不丟丒与三丁七万世() { }

		[CompilerGenerated]
		public void 丗丕丗与万一上丒丈(bool 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		public bool 丙东世丌丒丝与万万() { }

		[CompilerGenerated]
		public AchieveBox 丞丕上丌丄丗丙专下() { }

	}

	private sealed class 专不专且且丅丛世世 : 专丂丕丘丄东丏丘一
	{
		private readonly string 下丈丈与专丏丄丆下; //Field offset: 0x20
		private readonly int 丐七一丙与丞不丙且; //Field offset: 0x28
		private readonly string 丐专丝丈丆与世丂丘; //Field offset: 0x30

		public 专不专且且丅丛世世(AchieveBox 丞丄丝世丞业万丂不, string 丆专丕东与丑东且丕, string 丙丁丅丅丁不丆三丌, int 丁丐丐丏东一丑且七) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 且丂丐上不丑丟丑下 : 专丂丕丘丄东丏丘一
	{
		private ChallengeProgressAchieveBox 与业世一丛东丅丝丝; //Field offset: 0x20
		public int 丝丝下丁丂七不且专; //Field offset: 0x28
		public string 三专丒丟不丟丗丟丌; //Field offset: 0x30
		public int 丅丒丘丁丁三业丟万; //Field offset: 0x38

		public 且丂丐上不丑丟丑下(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	[CompilerGenerated]
	private sealed class 丕丂丑丂不丛丒丐丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float secs; //Field offset: 0x20
		public 专丂丕丘丄东丏丘一 tw; //Field offset: 0x28
		public InfoWindowController <>4__this; //Field offset: 0x30
		private bool <waitForSecondsAfterBannerHide>5__2; //Field offset: 0x38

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
		public 丕丂丑丂不丛丒丐丕(int <>1__state) { }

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

	private sealed class 丕下丘丙丈丘丙且三 : 专丂丕丘丄东丏丘一
	{
		public string 丆丂七万丝上万一七; //Field offset: 0x20
		public string 丟下七丁七万丅专丞; //Field offset: 0x28
		public string 三专丒丟不丟丗丟丌; //Field offset: 0x30
		public Texture 上丁丑丙丁丒万丗丗; //Field offset: 0x38

		public 丕下丘丙丈丘丙且三(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

		private void 丑丕丑且丘丞丑丘丞(Texture 三不世丛丟丄丘专丙) { }

	}

	private sealed class 丕与与丟丑七丂与丕 : 专丂丕丘丄东丏丘一
	{
		private ChallengeDoneAchieveBox 与业世一丛东丅丝丝; //Field offset: 0x20
		public string 三专丒丟不丟丗丟丌; //Field offset: 0x28
		public Texture 世丕丁七丞丑丗丐丒; //Field offset: 0x30

		public 丕与与丟丑七丂与丕(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 世东丈业丅丞丙三一 : 专丂丕丘丄东丏丘一
	{
		private readonly 七丗丛丁丗与三不万 下下丟万丁与丟丛丟; //Field offset: 0x20

		internal 世东丈业丅丞丙三一(AchieveBox 丞丄丝世丞业万丂不, 七丗丛丁丗与三不万 不丌丝东业丐不丞丅) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 丛业丁丕丁丛丂业丏 : 专丂丕丘丄东丏丘一
	{
		private readonly string 下丈丈与专丏丄丆下; //Field offset: 0x20

		public 丛业丁丕丁丛丂业丏(AchieveBox 丞丄丝世丞业万丂不, string 丆专丕东与丑东且丕) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 东东万丗丟丐丝世丗 : 专丂丕丘丄东丏丘一
	{
		public string 三专丒丟不丟丗丟丌; //Field offset: 0x20

		public 东东万丗丟丐丝世丗(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private sealed class 丝丌丏上丘丏上丐丆 : 专丂丕丘丄东丏丘一
	{
		private ClanWarTaskDoneAchieveBox 与业世一丛东丅丝丝; //Field offset: 0x20
		public string 三专丒丟不丟丗丟丌; //Field offset: 0x28
		public string 下丐丙丒丂丑丄丟丗; //Field offset: 0x30
		public bool 丑丅不上丛丛丛七丆; //Field offset: 0x38

		public 丝丌丏上丘丏上丐丆(AchieveBox 丞丄丝世丞业万丂不) { }

		public virtual void 不丟丒与三丁七万世() { }

	}

	private static InfoWindowController 丏世丑丌且丂业丒世; //Field offset: 0x0
	private static readonly Queue<专丂丕丘丄东丏丘一> 丑丄丄丏丌下丏丑七; //Field offset: 0x8
	public Camera camera; //Field offset: 0x20
	[SerializeField]
	private List<GameObject> _listReviewWindows; //Field offset: 0x28
	private WaitForSeconds 七万下丁丛不丙丐下; //Field offset: 0x30
	private Coroutine 丛丅丗世丄丑丛一丞; //Field offset: 0x38
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x40
	public GameObject autoTestProcessingPanel; //Field offset: 0x48
	public GameObject autoTestProcessingPanelStopTest; //Field offset: 0x50
	public ErrorMessage autoTestErrorMessage; //Field offset: 0x58
	public ErrorMessage autoTestErrorMessageGameplay; //Field offset: 0x60
	public UILabel autoTestTimeLabel; //Field offset: 0x68
	public UILabel autoTestLapsLabel; //Field offset: 0x70
	public GameObject autoTestLapsHolder; //Field offset: 0x78
	[SerializeField]
	private UITexture restoreWindowTexture; //Field offset: 0x80
	[Header("Battery View")]
	[SerializeField]
	private GameObject _batteryNotification; //Field offset: 0x88
	[SerializeField]
	private TextGroup _batteryNotificationTextGroup; //Field offset: 0x90
	[Header("Battle Invite Box")]
	[SerializeField]
	private AchieveBox _battleInviteBox; //Field offset: 0x98
	[Header("Clan Siege Invite Box")]
	[SerializeField]
	private AchieveBox _clanSiegeInviteBox; //Field offset: 0xA0
	[SerializeField]
	private ConnectToClanSiegeButton _clanSiegeMessagePanel; //Field offset: 0xA8
	[Header("Clan War Invite Box")]
	[SerializeField]
	private AchieveBox _clanWarInviteBox; //Field offset: 0xB0
	[SerializeField]
	private ConnectToClanWarButton _clanWarMessagePanel; //Field offset: 0xB8
	[Header("Clan War Test Invite Box")]
	[SerializeField]
	private AchieveBox _clanWarTestInviteBox; //Field offset: 0xC0
	[SerializeField]
	private ConnectToClanWarTestButton _clanWarTestMessagePanel; //Field offset: 0xC8
	[Header("Clan War Activities")]
	[SerializeField]
	private ClanWarTaskDoneAchieveBox _clanWarTaskBox; //Field offset: 0xD0
	[SerializeField]
	private ClanWarStartEndAchieveBox _clanWarStartEndBox; //Field offset: 0xD8
	[SerializeField]
	private ClanWarRaidStartAchieveBox _clanWarRaidStartBox; //Field offset: 0xE0
	[SerializeField]
	[Space(10)]
	private UILabel _friendNickname; //Field offset: 0xE8
	private float 丑丌万上丘丕丌七丞; //Field offset: 0xF0
	private float 业一业七丅丞且丁专; //Field offset: 0xF4
	[SerializeField]
	private GameObject _softDisconnectObject; //Field offset: 0xF8
	[Header("no connection")]
	[SerializeField]
	private GameObject _noInternetConnection; //Field offset: 0x100
	[SerializeField]
	private GameObject _noInternetConnectionTouchBlocker; //Field offset: 0x108
	[Header("no store login")]
	[SerializeField]
	private GameObject _noStoreLogin; //Field offset: 0x110
	[SerializeField]
	private GameObject _noStoreLoginTouchBlocker; //Field offset: 0x118
	[Header("Offerwall Reward")]
	[SerializeField]
	private AchieveBox _offerwallRewardBox; //Field offset: 0x120
	[SerializeField]
	private UIBasicSprite _offerwallRewardIcon; //Field offset: 0x128
	[SerializeField]
	private TextGroup _offerwallReward; //Field offset: 0x130
	[SerializeField]
	private GameObject _offerwallRewardParent; //Field offset: 0x138
	[Header("Squad Invite Box")]
	[SerializeField]
	private AchieveBox _squadInviteBox; //Field offset: 0x140
	[SerializeField]
	private ConnectToSquadButton _squadMessagePanel; //Field offset: 0x148
	private 七丙丛一丏七丙业丕 下七丂丛丐丂丐丂丄; //Field offset: 0x150
	private Action 且丏东与丛丒丁丂万; //Field offset: 0x158
	[Header("achievement box")]
	public AchieveBox achievementBox; //Field offset: 0x160
	public UILabel[] achievementOrLikeHeader; //Field offset: 0x168
	public UISprite achievementSpriteIcon; //Field offset: 0x170
	public UILabel achievementText; //Field offset: 0x178
	public UITexture achievementTextureBg; //Field offset: 0x180
	public UIWidget background; //Field offset: 0x188
	[Header("basic Box")]
	public AchieveBox basicBox; //Field offset: 0x190
	public UISprite basicSpriteIcon; //Field offset: 0x198
	public TextGroup basicTextFoolterSmall; //Field offset: 0x1A0
	public TextGroup basicTextHeaderSmall; //Field offset: 0x1A8
	public TextGroup basicTextLarge; //Field offset: 0x1B0
	public UIBasicSprite basicTextureIcon; //Field offset: 0x1B8
	public AchieveBox ChallengeAlternativeDoneBox; //Field offset: 0x1C0
	public AchieveBox ChallengeAlternativeProgressBox; //Field offset: 0x1C8
	[Header("Challenge Done")]
	public AchieveBox ChallengeDoneBox; //Field offset: 0x1D0
	[Header("Challenge Progress")]
	public AchieveBox ChallengeProgressBox; //Field offset: 0x1D8
	private GameObject 且专丞不丂丛专丂丟; //Field offset: 0x1E0
	private Action 丏丐丅世七丆丝丌丆; //Field offset: 0x1E8
	[Header("Dialog box Warning")]
	public UIWidget dialogBoxContainer; //Field offset: 0x1F0
	private Action 东七万丂丌业丘丗世; //Field offset: 0x1F8
	public UILabel dialogBoxText; //Field offset: 0x200
	[Header("ExchangeWindow")]
	public ExchangeWindow ExchangeWindow; //Field offset: 0x208
	[Header("Icon Text Box")]
	public AchieveBox iconTextBox; //Field offset: 0x210
	public UILabel iconTextLabel; //Field offset: 0x218
	public UISprite iconTextSprite; //Field offset: 0x220
	[Header("Info box")]
	public UIWidget infoBoxContainer; //Field offset: 0x228
	public UILabel infoBoxLabel; //Field offset: 0x230
	public Camera infoWindowCamera; //Field offset: 0x238
	[Header(null)]
	public Transform InfoWindowsRoot; //Field offset: 0x240
	public UISprite likeSpriteIcon; //Field offset: 0x248
	[Header("Processing data box")]
	public UIWidget processindDataBoxContainer; //Field offset: 0x250
	public UILabel processingDataBoxLabel; //Field offset: 0x258
	[Header("quest box")]
	public AchieveBox questBox; //Field offset: 0x260
	public AudioClip questCompleteSound; //Field offset: 0x268
	public UILabel questText; //Field offset: 0x270
	[Header("Restore Window")]
	public GameObject restoreWindowPanel; //Field offset: 0x278
	[Header("Text Box")]
	public AchieveBox textBox; //Field offset: 0x280
	public UILabel textLabel; //Field offset: 0x288
	[Space(10)]
	public TimerBox TimerBox; //Field offset: 0x290
	[Header("Server Message Box")]
	public ServerMessageBox ServerMessage; //Field offset: 0x298
	[Header("VIP Clickable box")]
	public AchieveBox vipBox; //Field offset: 0x2A0
	public UISprite vipSpriteIcon; //Field offset: 0x2A8
	public TextGroup vipTextFoolterSmall; //Field offset: 0x2B0
	public TextGroup vipTextHeaderSmall; //Field offset: 0x2B8
	public TextGroup vipTextLarge; //Field offset: 0x2C0
	public UIBasicSprite vipTextureIcon; //Field offset: 0x2C8
	public Transform itemViewerPlacePoint; //Field offset: 0x2D0
	[Header("Competition Connect")]
	public CompetitionConnectWindow competitionConnectWindow; //Field offset: 0x2D8
	[Header("Pixel Pass Task")]
	public AchieveBox PixelPassTaskAchieveBox; //Field offset: 0x2E0
	[Header("Clan War V2 Task")]
	public AchieveBox ClanWarV2TaskAchieveBox; //Field offset: 0x2E8
	[Header("Free play task")]
	[SerializeField]
	private FreePlayTaskProgressView freePlayTaskProgressNotification; //Field offset: 0x2F0
	[SerializeField]
	private AchieveBox freePlayTaskProgressNotificationAchieveBox; //Field offset: 0x2F8
	private ReportPlayerController 不丟专丐且丕丅丌丆; //Field offset: 0x300
	private ReportHintPanel 丑业三丒丅丗下业世; //Field offset: 0x308
	internal bool 三丅丁业不丙且丙丂; //Field offset: 0x310

	internal static bool 丁丏七世丑丝一丕七
	{
		internal get { } //Length: 440
	}

	internal ReportPlayerController 七七丒上丆丄与丟丙
	{
		internal get { } //Length: 216
	}

	internal static InfoWindowController 下专专丆丞下东丂万
	{
		internal get { } //Length: 701
	}

	internal bool 丑丙丙丑东下丗三丝
	{
		internal get { } //Length: 108
	}

	internal static bool 丘七与业丙业丏且丈
	{
		internal get { } //Length: 440
	}

	internal ReportHintPanel 丞丏丁丁业丙东丆下
	{
		internal get { } //Length: 216
	}

	private static InfoWindowController() { }

	public InfoWindowController() { }

	private void Awake() { }

	private void HideInfoAndProcessingBox() { }

	public void HideServerMessageBox() { }

	public void HideTimerBox() { }

	public void OnClickCancelDialog() { }

	public void OnClickExitButton() { }

	public void OnClickOkDialog() { }

	public void OnClickOkDialogRestorePanel() { }

	public void OnClickVipBox() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public void ShowAutoTestErrorMessage(string 丂业丁丄丁丛上丅丈) { }

	public void ShowAutoTestErrorMessageGameplay(string 丂业丁丄丁丛上丅丈) { }

	private void Start() { }

	public void StopTestingArsenal() { }

	[IteratorStateMachine(typeof(与不不丕丒专丗丅世))]
	private IEnumerator 一一丒丙丁丕丒丙丄() { }

	internal static void 一下丝丒万丌世世丕(万丏不世丌三三丐且 三丁一丟一上丘一专) { }

	internal static void 丁下东丅丁丆三丞丈(string 丁业丞万丌丄丘丕上, string 丕丛丅丅丄丄丞东丁, Texture 丘万三业丅丌三丕丛, string 业丐下丆丁万下业七) { }

	internal void 丂丂丑丂下万丒世丘() { }

	internal static void 丂丑不丝且东丝世与(bool 世丝丅丏与丏丈世三 = true, float 上东丛丗丄丅与丈丏 = 1) { }

	internal static void 丂丒丁丐三丏丈丆丅() { }

	[IteratorStateMachine(typeof(一丞专丏丑与专丑一))]
	private IEnumerator 七丆且一丕丑世丏一(专丂丕丘丄东丏丘一 专上丂丒一丟丑丕不) { }

	internal static void 七丝丞业丕丅丁丐与(string 丈丗丑丘丆丙七与万, Texture 三不世丛丟丄丘专丙 = null) { }

	private void 丄丄三不七与丘专世(string 丁业丞万丌丄丘丕上, Action 丟丝不丏世东万东三, Action 一丝三丞丅丞丛丏丁) { }

	[IteratorStateMachine(typeof(上下下丈丛世丏七丗))]
	private IEnumerator 丄三不不东七丕七丒() { }

	internal static void 丅丂与丁上丛丒丟丗(string 丈丗丑丘丆丙七与万, int 丂丄丌与万丛丁下丈, int 七七丄丘丛丁丒东上) { }

	private void 丅世丅七丂下丅不丐(bool 丙丆万一丁且丕丆丌) { }

	internal static void 丆不丅丟丑丘七丘丐(string 丁业丞万丌丄丘丕上, string 世七丈下丗丄丂丗丄) { }

	internal static void 丆与丘专与丞丄丄与(string 丈丗丑丘丆丙七与万, string 丅丐丝与一丌丛丑丒, bool 世丈丙丕一丙丙丁不) { }

	private void 丆丝七丏业丝丄万丈() { }

	internal void 万丁丄世且丅丅丑业() { }

	internal static void 丈万业丅一专丞丅丏(不专三下与丟专丗丌 丗三丞丑丐业与丄丐) { }

	internal static void 丈丞丆东七东丁丘丒(string 丁业丞万丌丄丘丕上) { }

	private void 三丘丂东丒丙下三丛() { }

	internal static void 上丁与与丙业丛丕世(string 丗专业丈丝上七丅丆, string 丁业丞万丌丄丘丕上) { }

	internal static void 下丄七丐丘丅丝与丂(string 丁业丞万丌丄丘丕上, Texture 丌丞丕丛丛且世丆万, string 业丐下丆丁万下业七, bool 与且丘丝丁丘专且一) { }

	private void 下丛丁东丕万丑丛丞() { }

	internal static void 丌丐丈七东下丂丂下(丘丒三丁丑丞丗丁丂 丗三丞丑丐业与丄丐) { }

	internal bool 不下与丆丐丁上丏丝() { }

	private void 不丕七丐丟一专丄丞() { }

	private void 与世丐丕世三丟丕专() { }

	[IteratorStateMachine(typeof(丕丂丑丂不丛丒丐丕))]
	private IEnumerator 与东丕丄专下丆丗三(专丂丕丘丄东丏丘一 专上丂丒一丟丑丕不, float 且丝丕丙丏七丞丕丏) { }

	internal static bool 丏丂丐世且东上丅丈() { }

	internal static void 丏三丕丗万不三丟丅(string 丈丗丑丘丆丙七与万, float 丄且丙丐上丞丅且丅, string 丂丗丏丟丈丟丏东丑) { }

	internal static void 丏三丕丗万不三丟丅(string 丈丗丑丘丆丙七与万, float 丄且丙丐上丞丅且丅) { }

	internal static void 丐七专上东且丟七丁(string 丈丗丑丘丆丙七与万) { }

	internal static void 丐丄丆上丘丕且丐业(七丗丛丁丗与三不万 不丌丝东业丐不丞丅) { }

	[IteratorStateMachine(typeof(下丕上七丘东丞丄丂))]
	private IEnumerator 丐丒丅万不丝丄丏丒() { }

	internal void 丐丟东丒丟丗丒下一(string 丆专丕东与丑东且丕, string 丈下世与丞丆丛丐丈) { }

	internal static void 丑七丗不世丄丗丆丞() { }

	internal static void 丑三丕下三东三丈丟(bool 万专丕丝丙三业丝丁) { }

	private void 丑与丞丗七与丕业丆() { }

	private void 丒丆丈不不不丑业不() { }

	internal ReportHintPanel 丒丗不与丂丈丙丄丟() { }

	internal static void 丒丗丘丁七丙丈丙不(bool 世丝丅丏与丏丈世三 = true, float 上东丛丗丄丅与丈丏 = 1) { }

	internal void 丒丘万丟三丞丙丞丆(string 丆专丕东与丑东且丕, string 丙丁丅丅丁不丆三丌, int 丁丐丐丏东一丑且七) { }

	internal void 丒丙丄丘丟丏丏上万() { }

	private void 丒丙丝上世丟丙丏丑(七丙丛一丏七丙业丕 丅丕下与专丅丝与一) { }

	internal static void 丒丝丁且世丕上与专() { }

	internal static void 丒丝丁且世丕上与专(float 丄且丙丐上丞丅且丅) { }

	internal static InfoWindowController 专丅丈丅丗七一丕丛() { }

	internal static void 专丆丞丙万专丐丟丟(string 丁业丞万丌丄丘丕上, Action 一一丝丛不丗丂丆丟, Action 丅丏不丙上三万丛丆 = null) { }

	internal ReportPlayerController 丗丄丑丌丟丁丑丗丗() { }

	internal static void 丗且与丏丏世万一丆(bool 丒且且丄丏丝丄丑丕, bool 丝下一丛上丙世不万) { }

	private void 丗丘三丁丏丕丗丘下() { }

	internal static void 且万下丟丝丗上丌不(string 丁业丞万丌丄丘丕上, string 丕丛丅丅丄丄丞东丁, Texture 丘万三业丅丌三丕丛, string 业丐下丆丁万下业七) { }

	internal static bool 且世万丈上丒一不万() { }

	internal static void 丕万世专丅丙不丞且(string 丈丗丑丘丆丙七与万, int 丂丄丌与万丛丁下丈, int 七七丄丘丛丁丒东上) { }

	internal static void 丕丒丏丅丗丌丟业万(Action 丐东丟丟丐东丟不丐) { }

	internal static void 丕丞丕丏东三一丙丂() { }

	internal static void 丕丞丟丙丌丄东东丁(string 丈丗丑丘丆丙七与万) { }

	private void 世丅丄业世丌东丐且() { }

	internal static void 丘下东专丗丅万丄世(万丏不世丌三三丐且 三丁一丟一上丘一专) { }

	internal static void 丘且下丛丛丟丛不与() { }

	private void 丙七丅与七丂丗丂丈(string 丁业丞万丌丄丘丕上) { }

	internal void 丙丄丕丞不丄丝丒业(string 丆专丕东与丑东且丕) { }

	internal void 丙丈丂与上丗世丑丅(bool 丈万丛丅丆东万不丘) { }

	private void 丙丈三丄世丄丌丒万() { }

	internal static void 业丌丐丛上丟七丁丐(丗丁丏丆不丌丅一专 丟丆丆丐丝丙万丑且) { }

	private void 业与丙万丝上东世丌() { }

	internal static void 丛丗一丞七与三丄下(string 丁业丞万丌丄丘丕上) { }

	internal void 东丄丂丄丞丕不丙且(bool 丙丆万一丁且丕丆丌) { }

	private void 东丟东三丈丝丟三世() { }

	internal void 丝上三丌丁上丒一丅(string 丆专丕东与丑东且丕) { }

	internal void 丝世丄丙丁丌丟东丈(bool 丝丅丂丟与且丆丗丐, decimal 专丞上丗丘万世世东) { }

	internal static void 丞下丐丒丂丒丄丗上() { }

	private static void 丞丌与下丑丟业丟一(string 丈丗丑丘丆丙七与万, float 丄且丙丐上丞丅且丅, bool 一丆丅业丅下丕万丂, string 丂丗丏丟丈丟丏东丑 = null) { }

	internal void 丞丗丞丟不丂丙丁丂(string 丆专丕东与丑东且丕, string 丈下世与丞丆丛丐丈) { }

	internal static void 丟丈万丑丛万专丞丗() { }

	internal void 丟丒不丌丄丝万世七(Action 丐东丟丟丐东丟不丐) { }

}
