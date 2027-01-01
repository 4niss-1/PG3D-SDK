namespace PGCompany.LeaderboardNewYear2023;

public class LeaderboardView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丂世丝下七世丆丐丝, bool> <>9__49_0; //Field offset: 0x8
		public static Func<PlayerCellView, bool> <>9__57_0; //Field offset: 0x10
		public static Func<丂世丝下七世丆丐丝, bool> <>9__57_1; //Field offset: 0x18
		public static Func<丂世丝下七世丆丐丝, string> <>9__57_2; //Field offset: 0x20
		public static Action <>9__82_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool 七世丕与业七丅丝丟(丂世丝下七世丆丐丝 x) { }

		internal bool 丄万不丞丂丛丒丗与(PlayerCellView cell) { }

		internal void 不丝三丝丏专下丁丟() { }

		internal bool 且丞专且丑丟丙专七(丂世丝下七世丆丐丝 player) { }

		internal string 丙丒丏业丅东下丁与(丂世丝下七世丆丐丝 player) { }

	}

	[CompilerGenerated]
	private sealed class 业东专一丘不丘丞不 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LeaderboardView <>4__this; //Field offset: 0x20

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
		public 业东专一丘不丘丞不(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丛丙不丂丘且下丏三
	{
		public bool hasRewards; //Field offset: 0x10
		public List<丅万丟丂丆丙且一丂> rewards; //Field offset: 0x18
		public Nullable<int> seasonNumber; //Field offset: 0x20

		public 丛丙不丂丘且下丏三() { }

		internal void 不丐业丝且下上万丅() { }

	}

	[CompilerGenerated]
	private static int <丕丈上丄丕丂丛丞丒>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private UIScrollView _uiScrollView; //Field offset: 0x20
	[SerializeField]
	private ScrollViewHelper _scrollViewHelper; //Field offset: 0x28
	[SerializeField]
	private PlayerCellView _floatingTopPlayerCell; //Field offset: 0x30
	[SerializeField]
	private PlayerCellView _floatingBottomPlayerCell; //Field offset: 0x38
	[SerializeField]
	private PlayerCellView _notInTopPlayerCell; //Field offset: 0x40
	[SerializeField]
	private RewardCellView _participationRewardCell; //Field offset: 0x48
	[SerializeField]
	private PlayerCellView _playerCellInScrollPrefab; //Field offset: 0x50
	[SerializeField]
	private RewardCellView _rewardCellInScrollPrefab; //Field offset: 0x58
	[SerializeField]
	private WidgetLayout _scrollWidgetLayout; //Field offset: 0x60
	[SerializeField]
	private bool _alignScrollToTop; //Field offset: 0x68
	[SerializeField]
	private int _scrollShrinkWithoutParticipationReward; //Field offset: 0x6C
	[Header("Когда нет данных о лидерборде")]
	[SerializeField]
	private GameObject _pendingLeaderboard; //Field offset: 0x70
	[SerializeField]
	private GameObject _playOneMatchMessage; //Field offset: 0x78
	[SerializeField]
	private GameObject _dafault_state; //Field offset: 0x80
	[SerializeField]
	private AbstractLeaderboardEndView _leaderboardEndView; //Field offset: 0x88
	[SerializeField]
	private GameObject _whenLeaderboardEnded; //Field offset: 0x90
	[SerializeField]
	private GameObject _waitingResultsOverlay; //Field offset: 0x98
	[SerializeField]
	private GameObject _eventEndedOverlay; //Field offset: 0xA0
	[SerializeField]
	private GameObject _playOneMatchInSeasonOverlay; //Field offset: 0xA8
	[SerializeField]
	private GameObject _collectFirstMatchRewardOverlay; //Field offset: 0xB0
	[CanBeNull]
	[SerializeField]
	private TimerUI _resetTimer; //Field offset: 0xB8
	[CanBeNull]
	[SerializeField]
	private GameObject _hintButtonForTimer; //Field offset: 0xC0
	[CanBeNull]
	[SerializeField]
	private GameObject _tabsWithLeaderboards; //Field offset: 0xC8
	[CanBeNull]
	[Header("Турнир: блок «Мой результат» и закреплённая строка награды тира")]
	[SerializeField]
	private MyResultBlockView _myResultBlock; //Field offset: 0xD0
	[CanBeNull]
	[SerializeField]
	private RewardCellView _pinnedTierRewardCell; //Field offset: 0xD8
	[CanBeNull]
	private MiniPoolMonoBehaviour 丒不丈业丑丟上丌丆; //Field offset: 0xE0
	[CanBeNull]
	private MiniPoolMonoBehaviour 丟丑上丕丄丄且丅丝; //Field offset: 0xE8
	[CanBeNull]
	private LinkedList<MonoBehaviour> 丅丕丏丂丐且丞东且; //Field offset: 0xF0
	[CanBeNull]
	private UIWidget 万万下丞丐丄下七七; //Field offset: 0xF8
	[CanBeNull]
	private 丘下世丕丅世丙丝东 一专丕丌丏丂丒丏丑; //Field offset: 0x100
	[CanBeNull]
	private 丕上专且丒丛世业丙 丗丕丝丝上丕丏丘丐; //Field offset: 0x108
	private Nullable<int> 丞上丘专丅丘丕下不; //Field offset: 0x110
	private Nullable<int> 业丕丝上丐一丗不丝; //Field offset: 0x118
	private Action 业丙东上丁三丏东世; //Field offset: 0x120
	private bool 丐一丅丆丞不丝且与; //Field offset: 0x128

	internal static int 丗丘三下丗丌丗七三
	{
		[CompilerGenerated]
		 get { } //Length: 53
		[CompilerGenerated]
		private set { } //Length: 58
	}

	public LeaderboardView() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_CollectFirstMatchReward() { }

	public void U_ScrollToMyPlayer() { }

	public void U_ScrollToMyRow() { }

	public void U_ScrollToTop() { }

	private void Update() { }

	private void 丁且丑丞丝丐业丆丂() { }

	[CompilerGenerated]
	internal static int 丂世丟下丙丐丈世一() { }

	private void 丄丏一丄上一丗丅专() { }

	private bool 丄丏丅丝丁丝丕三与(丕上专且丒丛世业丙 丕丛丘丟且丗丑东丒) { }

	private void 丄丘丗丏丙丘不世丁() { }

	internal void 丅一丝丟且七丆丞丒(Action 丛丆业丕丐且与丄丒) { }

	private void 丅丈丞业丝丛万上丐(丘下世丕丅世丙丝东 丁丞丌上丛不丏丕不) { }

	internal static bool 丅丞丐丌丕七丘丛丘(Nullable<七丑丛丐丌且丅丛万> 丝下专丂下与丛东丏) { }

	private void 万丘丘丙丐丅丆与万() { }

	[CanBeNull]
	private RewardCellView 丈丄丒丙丘世丆三丅() { }

	private void 丈业丞丙下丌丌丗世(int 丐丒上丂丕七丒世丂) { }

	private bool 三丂丆且丒东业丈丕(丕上专且丒丛世业丙 丕丛丘丟且丗丑东丒) { }

	internal bool 三丌一丝专丒丗七丐() { }

	private void 三不丄万丛丗丕丟丐() { }

	private bool 下丏丂丛丏丏世丂丝(丕上专且丒丛世业丙 丕丛丘丟且丗丑东丒) { }

	private void 丌丗且丆丆业不丁专(丘下世丕丅世丙丝东 丁丞丌上丛不丏丕不) { }

	[CanBeNull]
	private LinkedList<object> 不三丒丕三丗丞世丛(丘下世丕丅世丙丝东 丁丞丌上丛不丏丕不) { }

	[CompilerGenerated]
	private static void 不丑万丂丒丂丗万丐(int 丁丗世下七丒丑丏丒) { }

	private bool 与丑丞丅且丘丕丈丟(丕上专且丒丛世业丙 丕丛丘丟且丗丑东丒) { }

	internal void 与丟上丒丕丝世不丞(丕上专且丒丛世业丙 丕丛丘丟且丗丑东丒, bool 下世万万丞丆丛下丛 = true) { }

	private bool 丏丘丞丄丐世丆丆丒(丕上专且丒丛世业丙 丕丛丘丟且丗丑东丒) { }

	private void 丒上万丌丌七丕丆丅(RewardCellView 七专业三万丁不丂丕, 丑丟万丁丌三且专业 丙万一万丌丈三不业) { }

	private void 丒与丁丛三专丒丝七() { }

	private void 丒丝丕丌专丌丁万与(PlayerCellView 世丘丂且丄丗一七世, bool 不丑丘丒丘丈丗丗丐) { }

	private bool 丗丈与丘丒丏一丂丆(丕上专且丒丛世业丙 丕丛丘丟且丗丑东丒) { }

	private void 丗丟丙七丐丝业一三(业万丅世三且业丈万 专东丘丆东不丞丙东) { }

	[CanBeNull]
	private PlayerCellView 且丌下丁万丙丒丞丄() { }

	internal void 且东丆丘丌与万丛丕(Action 且丐七丂不专一业丑) { }

	private void 且丞东三丐丛丙丅丘(丘下世丕丅世丙丝东 丁丞丌上丛不丏丕不) { }

	[CompilerGenerated]
	private bool 丕丆下丂上丝丌丙与() { }

	private void 丕丝业丘丝丞丛万丑(int 上世丗与丅丄丅丝丕) { }

	private void 世丒且专丛丗东丅丑(丘下世丕丅世丙丝东 丁丞丌上丛不丏丕不) { }

	private void 丙三丄万丘丛丂丅丕(丘下世丕丅世丙丝东 丁丞丌上丛不丏丕不, bool 下世万万丞丆丛下丛) { }

	[CompilerGenerated]
	private void 丙世丐七业丄丆丌丕() { }

	private static bool 业丏丑三三三业丏丞(丘下世丕丅世丙丝东 丁丞丌上丛不丏丕不) { }

	private bool 业丞丑专丈丐三世一(丕上专且丒丛世业丙 丕丛丘丟且丗丑东丒) { }

	private void 丛丑丙与丌一丏丅丘() { }

	private void 东丙丆丆丏丂丝丗丘() { }

	private static void 丞丕丏下丁下与七丌(IEnumerable<MonoBehaviour> 万丝东丒专丅世丏丝, IEnumerable<object> 丟世东丂丑三丕下万) { }

	[IteratorStateMachine(typeof(业东专一丘不丘丞不))]
	private IEnumerator 丟东丅丈丈与东丆丛() { }

}
