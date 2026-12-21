namespace PGCompany.LeaderboardNewYear2023;

public class LeaderboardView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丟丅丒丄丆丟丏丄万, Boolean> <>9__49_0; //Field offset: 0x8
		public static Func<PlayerCellView, Boolean> <>9__57_0; //Field offset: 0x10
		public static Func<丟丅丒丄丆丟丏丄万, Boolean> <>9__57_1; //Field offset: 0x18
		public static Func<丟丅丒丄丆丟丏丄万, String> <>9__57_2; //Field offset: 0x20
		public static Action <>9__82_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool 一丏丌一丝丟下丒丈(丟丅丒丄丆丟丏丄万 player) { }

		internal string 丌丛三七丁上丐丗业(丟丅丒丄丆丟丏丄万 player) { }

		internal void 丏丅丄丅丘七丘丕丑() { }

		internal bool 专丈上丕万上与丝丈(丟丅丒丄丆丟丏丄万 x) { }

		internal bool 丘与业丈且下专业丟(PlayerCellView cell) { }

	}

	[CompilerGenerated]
	private sealed class 丂丁丘一下丙丁丒丗
	{
		public bool hasRewards; //Field offset: 0x10
		public List<七丗丛丁丗与三不万> rewards; //Field offset: 0x18
		public Nullable<Int32> seasonNumber; //Field offset: 0x20

		public 丂丁丘一下丙丁丒丗() { }

		internal void 丆丘世丏不七丁丅丌() { }

	}

	[CompilerGenerated]
	private sealed class 上上下丝世七丘下丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LeaderboardView <>4__this; //Field offset: 0x20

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
		public 上上下丝世七丘下丟(int <>1__state) { }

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
	private static int <东丝丒不且专丂下专>k__BackingField; //Field offset: 0x0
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
	private MiniPoolMonoBehaviour 世丞业丘东与丛丝万; //Field offset: 0xE0
	[CanBeNull]
	private MiniPoolMonoBehaviour 丐专一丁丅丞专且丙; //Field offset: 0xE8
	[CanBeNull]
	private LinkedList<MonoBehaviour> 丅丑三丄东丆业七丛; //Field offset: 0xF0
	[CanBeNull]
	private UIWidget 丞丆丂丆不七世三专; //Field offset: 0xF8
	[CanBeNull]
	private 上东万丞丐丗与丌三 丒丆业丐丂且且丗东; //Field offset: 0x100
	[CanBeNull]
	private 东与不上丑丕专一丛 世丁丟丞业上丂上丄; //Field offset: 0x108
	private Nullable<Int32> 丁丈且丂丁丒丞丐业; //Field offset: 0x110
	private Nullable<Int32> 丁丈万丄一东七三一; //Field offset: 0x118
	private Action 不丞世丁丐丂丄丆丒; //Field offset: 0x120
	private bool 丛且丗三丒与东丗丞; //Field offset: 0x128

	internal static int 专七丂丕丁丌丑丅丄
	{
		[CompilerGenerated]
		internal get { } //Length: 53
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

	internal static bool 丂丒与丐下世丆丆专(Nullable<丄下丛丞丈丄丐丙一> 丟丆丆丐丝丙万丑且) { }

	private void 丂丛丆丞丏丟下丌不() { }

	[CanBeNull]
	private PlayerCellView 丄丌丅丐下丟丕三丙() { }

	private void 丆丕东专七丗一万丘(上东万丞丐丗与丌三 一丑与业丅丒下不丐, bool 万且世丈业丞丅万丗) { }

	[CompilerGenerated]
	private void 丈丈丏东丁不丑丕丝() { }

	private bool 三丕东丛丙专丂业七(东与不上丑丕专一丛 丂丆与丆与丞世丂丌) { }

	private void 上一三丞世一一一丘() { }

	private bool 上丄丞丗下专丘三不(东与不上丑丕专一丛 丂丆与丆与丞世丂丌) { }

	[CompilerGenerated]
	private static void 上丘丞丞万丛丏与与(int 丒丂丐丘丂三丅丐丕) { }

	private void 下丌不三丝丆丅丘东(上东万丞丐丗与丌三 一丑与业丅丒下不丐) { }

	private bool 丌丏且丟丄丏丐丒丄(东与不上丑丕专一丛 丂丆与丆与丞世丂丌) { }

	private void 不业上下上丙且丝丞() { }

	private void 与丘三丞七丟七丅丑() { }

	internal void 与东世三与丞丒三东(东与不上丑丕专一丛 丂丆与丆与丞世丂丌, bool 万且世丈业丞丅万丗 = true) { }

	private void 丏丗与七与丒七丙丛() { }

	[CompilerGenerated]
	internal static int 丐三丒丑七丟业丌丐() { }

	private void 丑业业丛丆世丟丒丈(PlayerCellView 世上丑丅丛七丏七丂, bool 丝丅丂丟与且丆丗丐) { }

	private bool 丒三丁万三丅丟与丝(东与不上丑丕专一丛 丂丆与丆与丞世丂丌) { }

	private void 丒丞业丛丕丗丅下东(int 丐上丞丐丞下丘下三) { }

	private bool 专且业业三丒三东丈(东与不上丑丕专一丛 丂丆与丆与丞世丂丌) { }

	private void 且丐丙三丈三七丅丛(int 丄万丘丁丛与上丑丆) { }

	private void 且丒专丅丌丛丘丛丑(上东万丞丐丗与丌三 一丑与业丅丒下不丐) { }

	[CanBeNull]
	private LinkedList<Object> 丕丁不丑丏东丅丏丗(上东万丞丐丗与丌三 一丑与业丅丒下不丐) { }

	private void 世专丛世丄业丅东上(RewardCellView 三丑专丏丌丝下丟专, 丛丁与丟世丁世丂丕 且丝万世与丈下专丅) { }

	[IteratorStateMachine(typeof(上上下丝世七丘下丟))]
	private IEnumerator 丘丅丕丝七万丏丟丒() { }

	internal void 丘万丁万丏丌丟且且(Action 一丅丐丑丞丘且丁丈) { }

	private bool 丘丏丟丙丅丒丝专丄(东与不上丑丕专一丛 丂丆与丆与丞世丂丌) { }

	private void 丙丘七丗下丂丝东丘() { }

	[CanBeNull]
	private RewardCellView 业丈下丒且丟丌一丕() { }

	internal bool 业丘丒万丛丘上世丂() { }

	private void 丛丂丑丈丕丑丌丗万() { }

	internal void 丛与丏丗业丌且丒丄(Action 业丕丂丄丂丐丄不业) { }

	private void 丛业丛丂丛丆业丌世(上东万丞丐丗与丌三 一丑与业丅丒下不丐) { }

	private void 东下下丆七万丅且丗() { }

	private bool 东丒丂丆业丁丟七且(东与不上丑丕专一丛 丂丆与丆与丞世丂丌) { }

	private static void 丝丂不世丛丐下一丈(IEnumerable<MonoBehaviour> 丙上丈丛专业丆上世, IEnumerable<Object> 丅丞业七且丟且不一) { }

	private static bool 丝丆三丁丞丂丝业丈(上东万丞丐丗与丌三 一丑与业丅丒下不丐) { }

	private void 丝丙丟丝与丈一丏丂(上东万丞丐丗与丌三 一丑与业丅丒下不丐) { }

	[CompilerGenerated]
	private bool 丟七丁丏丈下丏丑丐() { }

	private void 丟万丘东丙丒三丂丘(万丘丐不丐丕一丆丂 丆丐丐且丗丈丐下丑) { }

}
