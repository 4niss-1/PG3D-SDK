//Type is in global namespace

public class DuelUIController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 三丅上丏七一丌丂丁 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DuelUIController <>4__this; //Field offset: 0x20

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
		public 三丅上丏七一丌丂丁(int <>1__state) { }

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

	private struct 且丝丞业丄丞上丕东
	{
		internal float 丟丈七丆业丕丑丘丛; //Field offset: 0x0
		internal string 丄七丏丝万万丈三且; //Field offset: 0x8
		internal int 丗三丁丛丐丛丒丛万; //Field offset: 0x10

		internal 且丝丞业丄丞上丕东(float 丟丈七丆业丕丑丘丛, string 丄七丏丝万万丈三且, int 丗三丁丛丐丛丒丛万) { }

	}

	public GameObject waitForOpponent; //Field offset: 0x20
	public GameObject versusInterface; //Field offset: 0x28
	public GameObject endInterface; //Field offset: 0x30
	public GameObject changeArea; //Field offset: 0x38
	public GameObject rewardPanel; //Field offset: 0x40
	public GameObject betPanel; //Field offset: 0x48
	public GameObject betContainer; //Field offset: 0x50
	public GameObject betPrizeContainer; //Field offset: 0x58
	public GameObject betNoPrizeContainer; //Field offset: 0x60
	public GameObject emojiPanel; //Field offset: 0x68
	public GameObject btnAddFriendChek; //Field offset: 0x70
	public ButtonHandler btnMakeBet; //Field offset: 0x78
	public ButtonHandler btnAcceptBet; //Field offset: 0x80
	public ButtonHandler backBtnInBet; //Field offset: 0x88
	public ButtonHandler btnAddFriend; //Field offset: 0x90
	public ButtonHandler btnStickers; //Field offset: 0x98
	public ButtonHandler btnChooseBet; //Field offset: 0xA0
	public CrateInfoButton btnShowBetInfo; //Field offset: 0xA8
	public UIGrid betGrid; //Field offset: 0xB0
	public GameObject opponentLeftLabel; //Field offset: 0xB8
	public LikeButtonHandler myLikeButton; //Field offset: 0xC0
	public LikeButtonHandler enemyLikeButton; //Field offset: 0xC8
	public UILabel myWinLabel; //Field offset: 0xD0
	public UILabel myLooseLabel; //Field offset: 0xD8
	public UILabel myDHLabel; //Field offset: 0xE0
	public UILabel enemyWinLabel; //Field offset: 0xE8
	public UILabel enemyLooseLabel; //Field offset: 0xF0
	public UILabel enemyDHLabel; //Field offset: 0xF8
	public UILabel expReward; //Field offset: 0x100
	public UILabel coinReward; //Field offset: 0x108
	public UILabel gemsReward; //Field offset: 0x110
	public UILabel myPoints; //Field offset: 0x118
	public UILabel myKills; //Field offset: 0x120
	public UILabel enemyPoints; //Field offset: 0x128
	public UILabel enemyKills; //Field offset: 0x130
	public UILabel versusTimer; //Field offset: 0x138
	public UILabel versusTimerInBet; //Field offset: 0x140
	public UILabel winnerPrize; //Field offset: 0x148
	public UILabel winnerChest; //Field offset: 0x150
	public UILabel opponentBetLabel; //Field offset: 0x158
	public ButtonHandler nextButton; //Field offset: 0x160
	public ButtonHandler nextEnemyButton; //Field offset: 0x168
	public ButtonHandler revengeButton; //Field offset: 0x170
	public ButtonHandler competitionButton; //Field offset: 0x178
	public GameObject endBackButton; //Field offset: 0x180
	public UIScrollView betScrollView; //Field offset: 0x188
	public CaseAnimationWrapper caseAnimationWrapper; //Field offset: 0x190
	[HideInInspector]
	public bool showCharacters; //Field offset: 0x198
	public GameObject revengePanel; //Field offset: 0x1A0
	public UILabel revengeLabel; //Field offset: 0x1A8
	public string revengeButtonSpriteBlink; //Field offset: 0x1B0
	public DuelBetItem[] betItems; //Field offset: 0x1B8
	public GameObject versionConflictLabel; //Field offset: 0x1C0
	public GameObject defaultBetLabels; //Field offset: 0x1C8
	private string 丗丑丞丐丝丐一下丅; //Field offset: 0x1D0
	private UIButton 与一下丄丄丆丞丕万; //Field offset: 0x1D8
	private bool 丆丕专丂丑丅丑上丁; //Field offset: 0x1E0
	private bool 丁业丙万专丘与丘丆; //Field offset: 0x1E1
	private float 万不丙下丑丗一七七; //Field offset: 0x1E4
	private bool 丄丅三丁丈丟丞丙且; //Field offset: 0x1E8
	private bool 上七三七七丑下一三; //Field offset: 0x1E9
	public UILabel[] searchForOpponentLabels; //Field offset: 0x1F0
	public string competitionSearchOpponentsKey; //Field offset: 0x1F8
	private GameEventExtendedEventInfoView 专东上一丌专丟万丏; //Field offset: 0x200
	private GameEventRewardView 万丝且不丒世丏专不; //Field offset: 0x208
	private bool 丞七丏东下上三丗与; //Field offset: 0x210
	private string 七业专上且丆丏丆丂; //Field offset: 0x218
	private List<且丝丞业丄丞上丕东> 丐丘丏上丂丐丐丗丁; //Field offset: 0x220
	public bool makeBetScrollResetOnEnable; //Field offset: 0x228
	public bool resetScrollNow; //Field offset: 0x229
	private Color 丁丅丑业下上世且七; //Field offset: 0x22C

	internal DuelController 一丛丄丂丟丙丟东丟
	{
		 get { } //Length: 79
	}

	private GameEventExtendedEventInfoView 丏丏且三七专丗七丈
	{
		 get { } //Length: 375
	}

	private GameEventRewardView 丙七丆丙专东业七丞
	{
		 get { } //Length: 497
	}

	public DuelUIController() { }

	private void Awake() { }

	private void FixedUpdate() { }

	private void OnDestroy() { }

	public void ShowStartInterface() { }

	private void Update() { }

	internal void 一不丁丟一丒七业丂() { }

	private void 一世丁丆丆丘万丂丙() { }

	internal void 一丝丁丗丝东与丂万(bool 世三万丒丑丝与丟上, int 丟万丑丁丛上丈世东, int 丙世丁丘丌丑丒丈丁, int 下丆丅万丐丐上上专, bool 丅丙上不且丝丁东丂, bool 丆丌万丁丝丟丟丛上) { }

	internal void 丂一丄业丂万与且丏() { }

	private GameEventExtendedEventInfoView 丄专万与世丙丏三丆() { }

	private void 丄专上丛下丄且丕丌(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	internal DuelController 丄专丏万丕不七一丟() { }

	internal void 丄世丛与下专上万丗(object 丕丟业丆与下东丞与) { }

	private void 丅且丑业东一丝三上() { }

	private void 丅丘万专丗丈丟万丟() { }

	private GameEventRewardView 丆三丘丙丕不世七丒() { }

	private void 万丏丘七丕丝一丐世() { }

	private void 万丟丐七丛丒七不七() { }

	internal void 丈丒七世且丙丑丙世(int 丆专三丆世一丑丏丝, bool 不丗七丅世丌上丐丙, bool 丟专丛丙与丏丄万丛) { }

	private void 三丞丏丅丒七万世丌(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 上丆专丅丁且不丘一(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丌丏丑上丘丅丈丛东(丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁) { }

	internal void 不丂专丐上丘丏丛丐(string 丛丘东丘丑丏丝丆丛) { }

	private void 不丄丂丂丌丆丛业丅() { }

	internal void 与丅丗丆丐丆丟一丕() { }

	[IteratorStateMachine(typeof(三丅上丏七一丌丂丁))]
	private IEnumerator 丐丁上丑丅丆丅丅丘() { }

	internal void 丐丟丄丟丄丘丟万丗(bool 不丗丁丏下丂业东丙, bool 丄丝世丈丈上世世万) { }

	internal void 丑与下不世专专一专(bool 丄丝世丈丈上世世万 = false) { }

	private void 丑专万丘丈丁丞七丒() { }

	internal void 丒世万丒丈丞东且丁(bool 丂丗业上丐下丝世丁, bool 丌丑丂七丅丘世七万) { }

	private void 专丘丏丌丁丝下上丄(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丗丕丏丂丐丕丄丙上() { }

	private void 且东下丄万丘丗与万() { }

	private void 丘丈不丂三下一丂业() { }

	internal void 丘三下丏专丈丏万丘(bool 业专丅专丂丙丘丁丐, int 丆专三丆世一丑丏丝) { }

	private void 丘丙丟丅三丄且与丆(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 东丄丂三丁丕丏三七(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丝丒专世万世三东世() { }

	private void 丞丟三与丞与丗丙丘(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

}
