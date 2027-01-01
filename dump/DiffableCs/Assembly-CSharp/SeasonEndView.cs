//Type is in global namespace

public class SeasonEndView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<FrameResizer> <>9__73_0; //Field offset: 0x8
		public static Action<FrameResizer> <>9__74_0; //Field offset: 0x10
		public static Func<KeyValuePair<string, SkinItem>, SkinItem> <>9__81_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal SkinItem 万丟丈丟专丌一丐三(KeyValuePair<string, SkinItem> kvp) { }

		internal void 与七丑世丝不丙丂丄(FrameResizer x) { }

		internal void 东丘丝下丟丞丒专一(FrameResizer x) { }

	}

	[CompilerGenerated]
	private sealed class 上上一世丟丅丅世七 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Transform _parent; //Field offset: 0x20
		public Action backAction; //Field offset: 0x28
		public TournamentReward reward; //Field offset: 0x30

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
		public 上上一世丟丅丅世七(int <>1__state) { }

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
	private sealed class 上丛东一丐丄上与不
	{
		public RatingLeague league; //Field offset: 0x10

		public 上丛东一丐丄上与不() { }

		internal bool 丁万丑丈丆丆专丑业(KeyValuePair<string, SkinItem> kvp) { }

	}

	private enum 丒万一丁丒丛东与丏
	{
		None = 0,
		ShowLeague = 1,
		Close = 2,
	}

	public enum 丘三七丒丝丆丌丒世
	{
		None = 0,
		SeasonEnd = 1,
		LeagueChange = 2,
	}

	[CompilerGenerated]
	private sealed class 丘丏万丞丘丌丒丝丛
	{
		public Action endAction; //Field offset: 0x10

		public 丘丏万丞丘丌丒丝丛() { }

		internal void 丕下丁业七丂一丒丄() { }

	}

	private static SeasonEndView 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	private const string 东丗丘丒下下丒丘七; //Field offset: 0x0
	private static Transform 丄丝丑东丞丆丈不丞; //Field offset: 0x8
	internal static bool 丂上世丈下丌下丕丆; //Field offset: 0x10
	internal static bool 丘三下丑丈丌丘丆三; //Field offset: 0x11
	[CompilerGenerated]
	private static int <上丟丝专一东专丘丁>k__BackingField; //Field offset: 0x14
	private static Coroutine 丛一世万丒下丛丐世; //Field offset: 0x18
	private Action 与丝丟丕丗专上丂万; //Field offset: 0x20
	private Nullable<bool> 下丌万专丛专丘丒丟; //Field offset: 0x28
	public 丘三七丒丝丆丌丒世 ViewState; //Field offset: 0x2C
	[Header("Titles")]
	public UILabel[] SeasonTitle; //Field offset: 0x30
	public UILabel[] LeagueTitle; //Field offset: 0x38
	public UILabel[] ResultPlace; //Field offset: 0x40
	public UILabel[] ResultScore; //Field offset: 0x48
	[Header("Subtitles")]
	public UILabel[] SeasonSubtitle; //Field offset: 0x50
	public UILabel[] LeagueSubtitle; //Field offset: 0x58
	public UILabel[] ScoreSubtitle; //Field offset: 0x60
	[Header("Reward panel titles")]
	public UILabel[] RewardTitle; //Field offset: 0x68
	public UILabel[] UnlockedItemsTitle; //Field offset: 0x70
	[Header("New league items")]
	[SerializeField]
	private GameObject[] _trophyItemsObjects; //Field offset: 0x78
	[SerializeField]
	private UIBasicSprite[] _trophyItemsTextures; //Field offset: 0x80
	[SerializeField]
	private UILabel[] _trophyItemsNames; //Field offset: 0x88
	[Header("Sounds")]
	[SerializeField]
	private AudioClip _anyLeagueUpSound; //Field offset: 0x90
	[SerializeField]
	private AudioClip _anyLeagueDownSound; //Field offset: 0x98
	[SerializeField]
	private AudioClip[] _leagueStaySounds; //Field offset: 0xA0
	[Header("Season rewards")]
	[SerializeField]
	internal InventoryItemView[] RewardObjects; //Field offset: 0xA8
	[Header("Shields")]
	[SerializeField]
	private ShieldView _oldShield; //Field offset: 0xB0
	[SerializeField]
	private ShieldView _newShield; //Field offset: 0xB8
	[SerializeField]
	private Transform _shieldsParent; //Field offset: 0xC0
	[SerializeField]
	private GameObject[] _shieldsOne; //Field offset: 0xC8
	[SerializeField]
	private GameObject[] _shieldsTwo; //Field offset: 0xD0
	[Header("Tables")]
	[SerializeField]
	private GameObject rewardObj; //Field offset: 0xD8
	[SerializeField]
	private UITable _rewardsTable; //Field offset: 0xE0
	[SerializeField]
	private UITable _itemsTable; //Field offset: 0xE8
	[Header("Animator")]
	public Animator InterfaceAnimator; //Field offset: 0xF0
	[Header("Targets for flying reward")]
	[SerializeField]
	private Transform targetCoins; //Field offset: 0xF8
	[SerializeField]
	private Transform targetGems; //Field offset: 0x100
	[SerializeField]
	[Space(10)]
	private FrameResizer[] _frameResizers; //Field offset: 0x108
	[SerializeField]
	private UILabel _resetTrophiesLeabel; //Field offset: 0x110
	[Space(10)]
	public ButtonHandler ButtonBackground; //Field offset: 0x118
	private 丒万一丁丒丛东与丏 丈业三丄七丑与丕丐; //Field offset: 0x120
	private TournamentReward 三丈上丌不七丛丐下; //Field offset: 0x128
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x130
	private int 不上世丒丛丂丞业不; //Field offset: 0x138
	private int 不丈下丒上丒且丕丒; //Field offset: 0x13C
	[SerializeField]
	private Camera cupsCamera; //Field offset: 0x140
	[SerializeField]
	private GameObject tapToContinueLableObject; //Field offset: 0x148

	public Transform 丄丆丅丛丆丐不丄上
	{
		 get { } //Length: 8
	}

	public AudioClip 丅三丙与丂丑业丌丁
	{
		 get { } //Length: 8
	}

	internal static int 且丈丈丁丗且丛丆丞
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 59
	}

	public AudioClip 且下丏丕丘丐丕丏业
	{
		 get { } //Length: 8
	}

	public Transform 丙丕丕丌不万上与万
	{
		 get { } //Length: 8
	}

	public AudioClip[] 业丂丅丛丂丛东下丅
	{
		 get { } //Length: 8
	}

	public UIBasicSprite[] 丝不丏丟业丂丆且三
	{
		 get { } //Length: 374
	}

	public static SeasonEndView 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 54
	}

	public SeasonEndView() { }

	private void Awake() { }

	public void Close() { }

	public static SeasonEndView get_Instance() { }

	public AudioClip get_LeagueDownClip() { }

	public AudioClip[] get_LeagueStayClips() { }

	public AudioClip get_LeagueUpClip() { }

	public Transform get_TargetCoins() { }

	public Transform get_TargetGems() { }

	public UIBasicSprite[] get_TrophyItemsTextures() { }

	public void HandleContinueClicked(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 丁一且丌丅丛丏丕丕() { }

	private void 丁丑且丙与丅丑丑东(ShieldView 丞且世三万万丐丐丙, int 丁万东专丆丄丗丐丟, GameObject[] 丘三丁丐丛丒丑丂丗) { }

	private string 七丈丗业下丗丈丕不(RatingLeague 专下东东丌上三上丈) { }

	private void 七丌业东丏不与丈丏() { }

	private void 七且万万万丘丈三丌() { }

	private void 丄丁丁丛与上丏且丅(OfferItem 丂上丟三东七世丕与) { }

	[IteratorStateMachine(typeof(上上一世丟丅丅世七))]
	private static IEnumerator 丅且且丄丂丞与丅世(Transform 丅丙三丕丁三丏下丕, Action 专三东丅世丄丌一且, TournamentReward 丂上丟三东七世丕与) { }

	[CompilerGenerated]
	private static void 万东下万丈七丛七三(int 丁丗世下七丒丑丏丒) { }

	private string 三丛丛上七且丄丞丑() { }

	private void 上丂丌丈丅丟丟丟丒() { }

	private List<Texture> 上万专一万丝三上丘(RatingLeague 专下东东丌上三上丈, List<string> 丅丙与一丂丅三丈七) { }

	[CompilerGenerated]
	internal static int 丌万下丞七下丑丄丞() { }

	private void 丏一丑不丂且丂世丕() { }

	private string 丏专丐与丐丛丄业下(RatingLeague 专下东东丌上三上丈) { }

	private string 丐丙丄东丛丕丄丏丟(RatingLeague 专下东东丌上三上丈) { }

	private void 专丘世丑丝丈丝专一() { }

	internal static void 专东丈且丁一三专东(Transform 丅丙三丕丁三丏下丕, Action 专三东丅世丄丌一且, TournamentReward 丂上丟三东七世丕与) { }

	private void 专丝丆不丂丈丕丛丞(TournamentReward 丂上丟三东七世丕与) { }

	private void 丗与丁与不丂业丄丑() { }

	private void 丕东丑丅一丕一丐与(TournamentReward 不业丁丟丒丏丞丐三) { }

	private void 丘丛不东丒丒丄丞不(Action 丌丄一丞丟七一不丒) { }

	private void 丘东丆与丈丞下丈丏() { }

	private void 丞丑下丄丏丕东丑一(TournamentReward 丂上丟三东七世丕与) { }

}
