namespace PGCompany.TrophyRoad;

internal sealed class TrophyRoadWindow : PGBehaviour
{
	[CompilerGenerated]
	private static Action 丛下丛三丄世丄世丆; //Field offset: 0x0
	private const string 三丑丌丆丟丄丕万丘; //Field offset: 0x0
	private const string 丗丟丐三丗丟丕东与; //Field offset: 0x0
	[CompilerGenerated]
	private Action 东下七丑不一七一丞; //Field offset: 0x50
	[SerializeField]
	private EndlessScrollDynamic _roadScroll; //Field offset: 0x58
	[SerializeField]
	private UIPanel _scrollPanel; //Field offset: 0x60
	[SerializeField]
	private TrophyRoadCell _cellExample; //Field offset: 0x68
	[SerializeField]
	private GameObject _endTimerContainer; //Field offset: 0x70
	[SerializeField]
	private TimerUI _endTimer; //Field offset: 0x78
	[SerializeField]
	private GameObject _updateDataContainer; //Field offset: 0x80
	[SerializeField]
	private GameObject _leftRewardsButton; //Field offset: 0x88
	[SerializeField]
	private GameObject _rightRewardsButton; //Field offset: 0x90
	[SerializeField]
	private BankBannersHolder _bannersHolder; //Field offset: 0x98
	[SerializeField]
	private GameObject _commonHolder; //Field offset: 0xA0
	[SerializeField]
	private UIButton _backButton; //Field offset: 0xA8
	[SerializeField]
	private GameObject _lockAnimationContainer; //Field offset: 0xB0
	private Dictionary<Int32, 丘丆丆七业丂上丟万> 丄丕丘与丟丄丄丕七; //Field offset: 0xB8
	private int 丟丂丟上三丁丁丅不; //Field offset: 0xC0
	private List<TrophyRoadCell> 丗上与三丏不下丒丒; //Field offset: 0xC8
	private TrophyRoadEndedSeasonWindow 上万东东与与丝丗丆; //Field offset: 0xD0
	private bool 丁丐世且丑专丈丒丙; //Field offset: 0xD8
	[SerializeField]
	private float _delayTickAnimation; //Field offset: 0xDC
	private Coroutine 丝一丙三丏丕丌专丏; //Field offset: 0xE0
	private Coroutine 丟丐丘丘不丕七且且; //Field offset: 0xE8
	private Coroutine 一丅与丘丒上丑丄万; //Field offset: 0xF0
	[SerializeField]
	private bool _isMoveScrollOffsetComplete; //Field offset: 0xF8

	internal static event Action 丛下丛三丄世丄世丆
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	internal event Action 东下七丑不一七一丞
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal int 丅东丁丅丒丁上丐且
	{
		internal get { } //Length: 178
		internal set { } //Length: 206
	}

	internal int 丛丙丆下丛三七丏万
	{
		internal get { } //Length: 178
		internal set { } //Length: 206
	}

	public TrophyRoadWindow() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GoReward() { }

	public void U_GoToBank() { }

	public void U_Hide() { }

	public void U_SkipAnimation() { }

	internal int 一丝丝丑丅不丁不丝() { }

	[CompilerGenerated]
	internal void 七丕下丂世丈专世丛(Action 丒丂丐丘丂三丅丐丕) { }

	private void 七世世七丄丕丒不丟() { }

	private void 七丛上三丙丂专上不(int 丈丐丑丌丕丒丏丂与) { }

	private void 丄丁一丒一丅业丝丒() { }

	[CompilerGenerated]
	internal void 丄下丈七丌丑丟业且(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丅丏不丁上东丝丏丛() { }

	private void 万七上且丞丐三丐丑(int 丈丐丑丌丕丒丏丂与) { }

	private void 三一丕丗世不万丞与() { }

	private void 三丐丛且一丆世专丙() { }

	private void 三业丛丅丝丕丐丄三() { }

	[CompilerGenerated]
	internal static void 下丏丘丆东丌丑世且(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 下丘丕万丕丒丁丏三(Action 下七丕业东丁丆丕专 = null) { }

	[CompilerGenerated]
	internal static void 下丛丕丙丁业万丙丄(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丌丈丟下丅丐专丆丏(int 丄三东丂丘丅丅丄一) { }

	private void 不上丅丆丘丒丑世丅() { }

	private void 不世业丐丙一丆七丞() { }

	private int 不业丘丆丞专丏专丙(int 丄三东丂丘丅丅丄一) { }

	private void 不丞丞丏丞三与丌丆(业丗不且丐丛丁丛万 不丌丝东业丐不丞丅) { }

	private void 与丅丟丒世东万专丘(EndlessScrollCellDynamic 世上丑丅丛七丏七丂) { }

	private void 与丅丟丒世东万专丘(int 且丝丐丁丈丟一丅丒, bool 业丆丗丈丈不一丝丏 = false) { }

	private void 与万与与不不丄三丕() { }

	private void 丏一丄丆丕且丛一丈(int 丈丐丑丌丕丒丏丂与) { }

	private void 丏下丝丑且下不丈丅(int 丈丐丑丌丕丒丏丂与) { }

	private void 丏丕丒丞丅三丕丑专() { }

	private void 丐与丅丅丗万丅丝与() { }

	internal void 丑不七业丁丁丟丒丈(int 丒丂丐丘丂三丅丐丕) { }

	internal int 丗丑不下下丙丄且不() { }

	private void 丕世丌专与丈丌业专() { }

	private void 世不丄丆丈丙万丟丕() { }

	private void 丙丒丏一丅三丅业丝(int 丈丐丑丌丕丒丏丂与) { }

	private void 丙世三且丌丁丕丑下(int 丒与丐丛不丝丁丘世, int 丐上三七丌七丒且丙) { }

	internal void 业上丞丂丙丝不三丞(七丗丛丁丗与三不万 丂丐与丑下丒丁世丆) { }

	private void 业与丙万丝上东世丌() { }

	private 丘丆丆七业丂上丟万 业丐丘丞万丒丗万下(int 丄三东丂丘丅丅丄一) { }

	private void 业专下丆世丌七丙丆() { }

	internal void 丛丙世丐丗下丘丞不(int 丒丂丐丘丂三丅丐丕) { }

	private void 丝下丑一丁世一丆丟(string 丘万丗丙丆丟丒丂万) { }

	private bool 丟丏三丑丒世丈三丕(int 丈丅三丘上且丒世丏) { }

}
