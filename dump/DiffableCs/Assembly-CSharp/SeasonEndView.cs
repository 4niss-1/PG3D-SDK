//Type is in global namespace

public class SeasonEndView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<FrameResizer> <>9__73_0; //Field offset: 0x8
		public static Action<FrameResizer> <>9__74_0; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, SkinItem>, SkinItem> <>9__81_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal SkinItem 丅丈丌一丗丅东上丑(KeyValuePair<String, SkinItem> kvp) { }

		internal void 世上世丅下丏不丙丘(FrameResizer x) { }

		internal void 丞丏丐丗丕三丆丞业(FrameResizer x) { }

	}

	private enum 丈丈丑丒丟七下世业 : int
	{
		None = 0,
		ShowLeague = 1,
		Close = 2,
	}

	[CompilerGenerated]
	private sealed class 三丈丄丞专丌上三专
	{
		public Action endAction; //Field offset: 0x10

		public 三丈丄丞专丌上三专() { }

		internal void 丂丒一丘丏不三丌与() { }

	}

	[CompilerGenerated]
	private sealed class 不丝丂三丝丝丌丗七
	{
		public RatingLeague league; //Field offset: 0x10

		public 不丝丂三丝丝丌丗七() { }

		internal bool 丂业丞丞不丐下丗下(KeyValuePair<String, SkinItem> kvp) { }

	}

	internal enum 丑东丕专丆丘丏丘不 : int
	{
		None = 0,
		SeasonEnd = 1,
		LeagueChange = 2,
	}

	[CompilerGenerated]
	private sealed class 丕东丙丗丅丛一丗业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Transform _parent; //Field offset: 0x20
		public Action backAction; //Field offset: 0x28
		public TournamentReward reward; //Field offset: 0x30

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
		public 丕东丙丗丅丛一丗业(int <>1__state) { }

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

	private static SeasonEndView 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	private const string 下丂丒丄世丂七丆东; //Field offset: 0x0
	private static Transform 上丈丛丕丙三丆下丙; //Field offset: 0x8
	internal static bool 丟丞且丆丐丕丝丄丄; //Field offset: 0x10
	internal static bool 万与下东丟丁与世丟; //Field offset: 0x11
	[CompilerGenerated]
	private static int <丆且丞丁丄丂下丏且>k__BackingField; //Field offset: 0x14
	private static Coroutine 丌三三丆丝丛世业丝; //Field offset: 0x18
	private Action 东丏业丑下不丈丌七; //Field offset: 0x20
	private Nullable<Boolean> 丄上万丏丁丏丅万丏; //Field offset: 0x28
	public 丑东丕专丆丘丏丘不 ViewState; //Field offset: 0x2C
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
	private 丈丈丑丒丟七下世业 业下丛不丌世不丌世; //Field offset: 0x120
	private TournamentReward 丄业丅世丈三丕丌世; //Field offset: 0x128
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x130
	private int 世不丒丟丛专专下丒; //Field offset: 0x138
	private int 丌丑丛上丕专丅丏上; //Field offset: 0x13C
	[SerializeField]
	private Camera cupsCamera; //Field offset: 0x140
	[SerializeField]
	private GameObject tapToContinueLableObject; //Field offset: 0x148

	public AudioClip[] 七业丒丈丑丟丐丝丑
	{
		 get { } //Length: 8
	}

	public Transform 万丞丂丕丟丂七且丌
	{
		 get { } //Length: 8
	}

	public UIBasicSprite[] 下丈七专丈且世丅业
	{
		 get { } //Length: 374
	}

	public static SeasonEndView 下专专丆丞下东丂万
	{
		 get { } //Length: 54
	}

	public AudioClip 下丟丁丅丒七与丒丄
	{
		 get { } //Length: 8
	}

	public AudioClip 丌丆丄丕丒七丒丘专
	{
		 get { } //Length: 8
	}

	internal static int 丌万丞丐丈丑丌专且
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 59
	}

	public Transform 丙丌丆业丗丟丅丌丆
	{
		 get { } //Length: 8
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

	public void HandleContinueClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 一丛丅丁丛一丈不东(OfferItem 不丌丝东业丐不丞丅) { }

	[CompilerGenerated]
	internal static int 丂万专不与丕丙丞丅() { }

	private void 七万丝丏业丈不三一() { }

	private void 丄丄丛丅丛丘丅丝业() { }

	private void 丅丁东丁专上丈东丄(ShieldView 丛丁且丁丂不丛丌丁, int 上丅丅丈三丅东且丟, GameObject[] 丁丗丏丂丘万万丑丝) { }

	private void 丅丂丕丛丐世三下且() { }

	private void 万丝丛丂下丑丂丗丌() { }

	private void 下丕丏万丙丙上下丞() { }

	private void 丌七丅丒丂万丝与丑() { }

	private string 不丁丈丕丌丒不专不(RatingLeague 业丒上丟丕丄丄一丂) { }

	private void 丑下丅丁丕下万上丟(TournamentReward 专丌丐丝丂七与万丂) { }

	private string 丒丏丝丘丌丙丆丗万(RatingLeague 业丒上丟丕丄丄一丂) { }

	private string 专丅丘丟丗丄丛一丞() { }

	private void 专丞丂丟专丗丘丂丅(TournamentReward 不丌丝东业丐不丞丅) { }

	private string 世丑一丛丌丏丑丁丒(RatingLeague 业丒上丟丕丄丄一丂) { }

	private void 丘丄丒丐丄不七且业() { }

	[CompilerGenerated]
	private static void 丘丕丅下丙万不丁丘(int 丒丂丐丘丂三丅丐丕) { }

	internal static void 丛丄丏不丘丘业丛丁(Transform 下丗且丏丞丕世丝丌, Action 丗丄丟丟丒丄丏丙三, TournamentReward 不丌丝东业丐不丞丅) { }

	private void 丛不丑丗丆丞与下三(Action 丈丈丌丐三上且不下) { }

	private List<Texture> 丝丑丂世丛下丟丛不(RatingLeague 业丒上丟丕丄丄一丂, List<String> 丄东丏三一一丝丂丞) { }

	private void 丝丝东丄丙不丄丟东() { }

	private void 丞七丟丕丙丆不专丝(TournamentReward 不丌丝东业丐不丞丅) { }

	[IteratorStateMachine(typeof(丕东丙丗丅丛一丗业))]
	private static IEnumerator 丞不且丗三七丕与世(Transform 下丗且丏丞丕世丝丌, Action 丗丄丟丟丒丄丏丙三, TournamentReward 不丌丝东业丐不丞丅) { }

}
