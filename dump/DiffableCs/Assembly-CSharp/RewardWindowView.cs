//Type is in global namespace

public class RewardWindowView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<DetailsCounter> <>9__164_0; //Field offset: 0x8
		public static Action<ShardCounter> <>9__164_1; //Field offset: 0x10
		public static Action<ItemCounter> <>9__164_2; //Field offset: 0x18
		public static Func<TournamentController, TournamentReward> <>9__172_0; //Field offset: 0x20
		public static Func<ShardCounter, bool> <>9__175_0; //Field offset: 0x28
		public static Func<DetailsCounter, bool> <>9__175_1; //Field offset: 0x30
		public static Func<ItemCounter, bool> <>9__175_2; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal bool 丂丈且丛丛世专不与(ShardCounter counter) { }

		internal bool 丂丒丕不不丙丞与上(ItemCounter go) { }

		internal void 丐与丆下业万与丂丟(ShardCounter x) { }

		internal void 丗不上丏专万丒丕丂(DetailsCounter x) { }

		internal void 丝下丑丒七丗三丏与(ItemCounter x) { }

		internal bool 丞丙丛丂丁丞丘丑丟(DetailsCounter counter) { }

		internal TournamentReward 丟丛不丛丁不丄丞丝(TournamentController x) { }

	}

	[CompilerGenerated]
	private sealed class 丆丘且丝丌一万万丆 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Animator anim; //Field offset: 0x20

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
		public 丆丘且丝丌一万万丆(int <>1__state) { }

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

	private const string 东丌丛丞丁丛且丒丅; //Field offset: 0x0
	private const string 丏丏不三丂丏东丛下; //Field offset: 0x0
	[SerializeField]
	private UIBasicSprite battlePassReward; //Field offset: 0x20
	[SerializeField]
	private UIBasicSprite pixelPassCurrencyReward; //Field offset: 0x28
	[SerializeField]
	private UIBasicSprite pixelPassExpReward; //Field offset: 0x30
	[SerializeField]
	private UIBasicSprite detailsReward; //Field offset: 0x38
	[SerializeField]
	private UIBasicSprite detailsGear; //Field offset: 0x40
	[SerializeField]
	private UIBasicSprite moduleChestReward; //Field offset: 0x48
	public CountingLabel clanMedalsCounter; //Field offset: 0x50
	public CountingLabel bpCurrencyCounter; //Field offset: 0x58
	public CountingLabel pixelPassCurrencyCounter; //Field offset: 0x60
	public CountingLabel pixelPassExpCounter; //Field offset: 0x68
	public CountingLabel detailsCounter; //Field offset: 0x70
	public CountingLabel moduleChestCounter; //Field offset: 0x78
	[SerializeField]
	private UIBasicSprite clanReward; //Field offset: 0x80
	[Header("Объекты с анимацией цифр награды")]
	public CountingLabel coinsCounter; //Field offset: 0x88
	public CountingLabel gemsByGemsHarvesterCounter; //Field offset: 0x90
	[SerializeField]
	private UIBasicSprite coinsReward; //Field offset: 0x98
	[SerializeField]
	private UIBasicSprite gemsReward; //Field offset: 0xA0
	[SerializeField]
	private UIBasicSprite itemReward; //Field offset: 0xA8
	[SerializeField]
	private UIBasicSprite adventCalendarCurrencyReward; //Field offset: 0xB0
	[SerializeField]
	private UIBasicSprite winterEvent2023LeaderboardPointsReward; //Field offset: 0xB8
	[SerializeField]
	private UIBasicSprite springEvent2023PartOneLeaderboardPointsReward; //Field offset: 0xC0
	[SerializeField]
	private UIBasicSprite springEvent2023PartTwoLeaderboardPointsReward; //Field offset: 0xC8
	[SerializeField]
	private UIBasicSprite springEvent2023PartTwoCurrencyReward; //Field offset: 0xD0
	[SerializeField]
	private UIBasicSprite gemsByGemsHarvesterReward; //Field offset: 0xD8
	[SerializeField]
	private UIBasicSprite balanceBrawlLeaderboardPointReward; //Field offset: 0xE0
	[SerializeField]
	private GameObject objectEventChestSpinReward; //Field offset: 0xE8
	[SerializeField]
	private UIBasicSprite spriteEventChestSpinReward; //Field offset: 0xF0
	[SerializeField]
	private PiggyProgressView _piggyProgressView; //Field offset: 0xF8
	[SerializeField]
	private Texture armRaceModePointsIcon; //Field offset: 0x100
	private UIBasicSprite 丂与丐丐丏丁丌丂七; //Field offset: 0x108
	private UILabel[] 不丛丈专丘丝下丁丏; //Field offset: 0x110
	private bool 东丟三丈丗一丐丒丄; //Field offset: 0x118
	private bool 世业东丌丁且丕丆上; //Field offset: 0x119
	private bool 且丏与丆三丅丘东七; //Field offset: 0x11A
	private bool 与东丞丄丄丕下三丆; //Field offset: 0x11B
	private bool 丁专丞丛丙丞丗东丂; //Field offset: 0x11C
	private bool 丙丙不下丁业七丙丈; //Field offset: 0x11D
	private bool 丕丒丗万万丁丙丒丘; //Field offset: 0x11E
	private bool 丁七丝丏丟丝不丂一; //Field offset: 0x11F
	private bool 专专东一丑丁七丟丒; //Field offset: 0x120
	public float countingDuration; //Field offset: 0x124
	[SerializeField]
	private UIBasicSprite eventReward; //Field offset: 0x128
	public CountingLabel expCounter; //Field offset: 0x130
	public CountingLabel eventCounter; //Field offset: 0x138
	[SerializeField]
	private UIBasicSprite expReward; //Field offset: 0x140
	public FrameResizer frameReward; //Field offset: 0x148
	[SerializeField]
	private GameObject goToClans; //Field offset: 0x150
	[SerializeField]
	private UIBasicSprite trophyReward; //Field offset: 0x158
	[SerializeField]
	private GameObject goToClansToOpenChests; //Field offset: 0x160
	[SerializeField]
	private GameObject goToModulesChests; //Field offset: 0x168
	[Header("Звук для наград с анимациями")]
	public AudioClip labelSound; //Field offset: 0x170
	[Header("универсальный счетчик для осколков")]
	[SerializeField]
	private ShardCounter _templateEventItemReward; //Field offset: 0x178
	private Dictionary<int, ShardCounter> 上丏七丈丙一上丏与; //Field offset: 0x180
	[Header("универсальный счетчик для деталей")]
	[SerializeField]
	private DetailsCounter _templateEventDetailsReward; //Field offset: 0x188
	private Dictionary<int, DetailsCounter> 七丁丅东且丝丐丆丈; //Field offset: 0x190
	[Header("универсальный счетчик для предметов")]
	[SerializeField]
	private ItemCounter _itemCounterExample; //Field offset: 0x198
	[CanBeNull]
	private Dictionary<int, ItemCounter> 丈丌丅三丗丐一丗丐; //Field offset: 0x1A0
	[Header("Лейблы к наградам")]
	[SerializeField]
	private UILabel[] rewardBattleaPassCurrencyLabel; //Field offset: 0x1A8
	[SerializeField]
	private UILabel[] rewardPixelPassCurrencyLabel; //Field offset: 0x1B0
	[SerializeField]
	private UILabel[] rewardPixelPassExpLabel; //Field offset: 0x1B8
	[SerializeField]
	private UILabel[] itemRewardLabel; //Field offset: 0x1C0
	[SerializeField]
	private UILabel[] rewardGemsLabel; //Field offset: 0x1C8
	[SerializeField]
	private UILabel[] rewardClanCurrencyLabel; //Field offset: 0x1D0
	[SerializeField]
	private UILabel[] rewardWinterEvent2023LeaderboardPointsLabel; //Field offset: 0x1D8
	[SerializeField]
	private UILabel[] rewardSpringEvent2023PartOneLeaderboardPointsLabel; //Field offset: 0x1E0
	[SerializeField]
	private UILabel[] rewardSpringEvent2023PartTwoLeaderboardPointsLabel; //Field offset: 0x1E8
	[SerializeField]
	private UILabel[] rewardSpringEvent2023PartTwoRewardCurrencyLabel; //Field offset: 0x1F0
	[SerializeField]
	private UILabel[] gemsByGemsHarvesterRewardLabel; //Field offset: 0x1F8
	[SerializeField]
	private UILabel[] balanceBrawlLeaderboardPointsLabel; //Field offset: 0x200
	[SerializeField]
	private UILabel bonusForVideoLabel; //Field offset: 0x208
	[SerializeField]
	private UILabel[] rewardCoinsLabel; //Field offset: 0x210
	[SerializeField]
	private UILabel[] rewardEventCurrencyLabel; //Field offset: 0x218
	[SerializeField]
	private UILabel[] rewardExperienceLabel; //Field offset: 0x220
	[SerializeField]
	private UILabel[] rewardTrophiesLabel; //Field offset: 0x228
	[SerializeField]
	private UILabel[] rewardSniperEventCurrencyLabel; //Field offset: 0x230
	[SerializeField]
	private UILabel[] rewardTrophyLabel; //Field offset: 0x238
	[SerializeField]
	private UIBasicSprite sniperEventReward; //Field offset: 0x240
	[SerializeField]
	private UIBasicSprite spriteGoToClansToOpenChests; //Field offset: 0x248
	[SerializeField]
	private Transform targetCoins; //Field offset: 0x250
	[SerializeField]
	private Transform targetExp; //Field offset: 0x258
	[SerializeField]
	private GameObject trophyRoadBar; //Field offset: 0x260
	[SerializeField]
	private UIBasicSprite trophyRoadBarFill; //Field offset: 0x268
	[SerializeField]
	private UILabel trophyRoadBarLabel; //Field offset: 0x270
	[SerializeField]
	private Transform targetTrophyRoad; //Field offset: 0x278
	[SerializeField]
	private UIBasicSprite[] trophyItems; //Field offset: 0x280
	private bool 丛丆丛世专丘丗上丄; //Field offset: 0x288
	[Header("Объекты наград с анимациями")]
	public GameObject x2Daily; //Field offset: 0x290
	public GameObject x2Advert; //Field offset: 0x298
	public GameObject x2Siege; //Field offset: 0x2A0
	public GameObject x2Vip; //Field offset: 0x2A8
	public GameObject xMapEvent; //Field offset: 0x2B0
	[SerializeField]
	private GameObject X2Squads; //Field offset: 0x2B8
	public GameObject Vip20; //Field offset: 0x2C0
	[FormerlySerializedAs("ExpBuff")]
	public GameObject Booster; //Field offset: 0x2C8
	public GameObject GemsHarvester; //Field offset: 0x2D0

	public UIBasicSprite 一丈丏丂丆丁丘不丕
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 一丑丝丂一不世三丘
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 一丕丙专万丁世一与
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丂丑上丙丝丙丆丝丏
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丂东丘与下不丘丈丟
	{
		 get { } //Length: 5
	}

	public UIBasicSprite[] 七丕丕万世七丕丒丑
	{
		 get { } //Length: 394
	}

	public UIBasicSprite 丄业丕业丏三丟丛与
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丅一丂丙上一丗丐上
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丆一丟丞丅丄丗丒万
	{
		 get { } //Length: 119
	}

	public UIBasicSprite 丆下丒东丁上丕与上
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丆丌丘业丆丁丒与丝
	{
		 get { } //Length: 8
	}

	public GameObject 万东丙且丒万上东专
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 三三丝丂丏世丙丂丙
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 三下不三丗丂下专丂
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 上丐三与下丕丛丈丘
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 下三上丛丄与万丛七
	{
		 get { } //Length: 119
	}

	public UIBasicSprite 不丕丈且丗与三万丅
	{
		 get { } //Length: 5
	}

	public GameObject 丏丘丄丁丑丕三丛上
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丐三丕丙丕丑一丑且
	{
		 get { } //Length: 8
	}

	private static CultureInfo 丐丕丕万丑万丝丝一
	{
		 get { } //Length: 64
	}

	public Transform 专专丕丆与丕丝丁丑
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 专丕丑丁不丁丐专与
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丗丗丕上丞丆与东东
	{
		 get { } //Length: 119
	}

	public UIBasicSprite 世丒与丟丐丁万七丈
	{
		 get { } //Length: 5
	}

	public Transform 丙丕丕丌不万上与万
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丛丈丙丞七丟丏且且
	{
		 get { } //Length: 8
	}

	public Transform 丛丐不不丒下丆三一
	{
		 get { } //Length: 8
	}

	public GameObject 丝丂丘丟东一丑丟业
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丝业丝万丟万东世丛
	{
		 get { } //Length: 8
	}

	public GameObject 丟丂丅丐丘丅丌业下
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丟业丈丗丙七丑一丙
	{
		 get { } //Length: 8
	}

	public RewardWindowView() { }

	public bool AnyRewardIsActive() { }

	public void DisableRewardAnimations() { }

	public void DisableRewards() { }

	public void DisableTrophies() { }

	public bool EnableRewardAnimationForType(上丑一世丏丒世丐丁 丝下专丂下与丛东丏) { }

	public UIBasicSprite get_BalanceBrawlLeaderboardPointsReward() { }

	public UIBasicSprite get_BattlePassReward() { }

	public UIBasicSprite get_ClanReward() { }

	public UIBasicSprite get_CoinsReward() { }

	public UIBasicSprite get_DetailsGear() { }

	public UIBasicSprite get_DetailsReward() { }

	public GameObject get_EventChestReward() { }

	public UIBasicSprite get_EventReward() { }

	public UIBasicSprite get_ExpReward() { }

	public UIBasicSprite get_GemsByGemsHarvesterReward() { }

	public UIBasicSprite get_GemsReward() { }

	public GameObject get_GoToArmoryToModuleChests() { }

	public GameObject get_GoToClans() { }

	public GameObject get_GoToClansToOpenChests() { }

	public UIBasicSprite get_ItemReward() { }

	public UIBasicSprite get_ModuleChestReward() { }

	public UIBasicSprite get_PixelPassCurrencyReward() { }

	public UIBasicSprite get_PixelPassExpReward() { }

	public UIBasicSprite get_SniperEventReward() { }

	public UIBasicSprite get_SpringEvent2023PartOneLeaderboardPointsReward() { }

	public UIBasicSprite get_SpringEvent2023PartTwoCurrencyReward() { }

	public UIBasicSprite get_SpringEvent2023PartTwoLeaderboardPointsReward() { }

	public UIBasicSprite get_SpriteEventChestReward() { }

	public UIBasicSprite get_SpriteGoToClansToOpenChests() { }

	public Transform get_TargetCoins() { }

	public Transform get_TargetExp() { }

	public Transform get_TargetTrophyRoad() { }

	public UIBasicSprite[] get_TrophyItems() { }

	public UIBasicSprite get_TrophyReward() { }

	public UIBasicSprite get_WinterEvent2023LeaderboardPointsReward() { }

	public GameObject GetRewardFrameForType(上丑一世丏丒世丐丁 丝下专丂下与丛东丏) { }

	public bool IsCounting() { }

	public void ResetFlags() { }

	public void Resize() { }

	public void RunCounting() { }

	public void SetRewardSpriteColor(UIBasicSprite 丅且丘业且下上丘与, Color 一丁专丄丑专丄七丐) { }

	public void ShowTrophiesForItems(List<Texture> 丗丄与丛丙丏丂不丆) { }

	public void StopCounting() { }

	internal void 丁且万丈东一丟丈丈(List<丅万丟丂丆丙且一丂> 且丙上七世丐万且丂) { }

	internal void 丂业万且专丄且世与(OfferItem 丝丞丟丟丞世与丏丂, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下, bool 丒丘丘专丑丌丐丐丅) { }

	internal void 七万丒一丑丅丌丙三(int 专丝丗丞丁东丄万丄, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下, bool 丒丘丘专丑丌丐丐丅) { }

	internal void 七丟三且丝下与且丞(int 丘丙丝与专丆东丞丘) { }

	internal void 丄丄万世且丅七丆丕(int 世丕且丂东丅一丄丁, bool 业丗不丛丕万丘丞丈, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下, bool 丒丘丘专丑丌丐丐丅) { }

	internal void 丄丕丂不丟东业丒丘(int 丘丙丝与专丆东丞丘) { }

	internal void 万丏业万上一下丒丟(int 丕丙丙与丝丂东三丙, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下, bool 丒丘丘专丑丌丐丐丅) { }

	internal void 丈丈丑上东丟业丁一(int 不万不丕丕与七丈万) { }

	internal void 丈专丛不丏丝世上丅(OfferItem 丂一丈七丈丂且丂丑) { }

	internal void 三丒丛丆丞三丁丌一() { }

	[IteratorStateMachine(typeof(丆丘且丝丌一万万丆))]
	private IEnumerator 下下东丙世丆上丏丘(Animator 东与丁丈上下丑丄不) { }

	internal void 下且丞丈且与丞丐业(Dictionary<int, int> 下丘世丝丝丄且丁丁) { }

	internal void 下丕东丞丁丒丘上万(int 丘丙丝与专丆东丞丘) { }

	internal void 不七丙一上丘丕且一(Dictionary<int, int> 下丘世丝丝丄且丁丁, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下 = null, bool 丒丘丘专丑丌丐丐丅 = false) { }

	private bool 丐专三丌丝丟丂丐业(List<丅万丟丂丆丙且一丂> 且丙上七世丐万且丂, int 业与与丟丁专丆万丗) { }

	internal void 丐丞丅业丒丄丌三上(int 丘丙丝与专丆东丞丘) { }

	internal void 丑丗丒七丅七上三丌(int 丏丈丟丘七丈丅丄业, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下, bool 丒丘丘专丑丌丐丐丅) { }

	internal void 丒丂七东万丘丏丘下(int 丏丕丂且世丑丐丒业, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下, bool 丒丘丘专丑丌丐丐丅) { }

	internal void 丒丅丈丆不上与丆丅(int 丆七丒丛丕丞丞丈丄, int 丘东东丝业且丁专丈, int 下丟丈万三万丐丅丞, int 下下万上不丆丟丞丗, int 丄专丝丑七丂丒丈丂, bool 丏万丒丌丈丁业且上, int 东三下丌丗上丄丁三, int 丏丕丂且世丑丐丒业, int 丌世丈丕丐丏丌丘不, int 东且下丆丞丄不下丙, OfferItem 丂一丈七丈丂且丂丑, OfferItem 七丐丄一丐丐万丆丌, 丈丙丌丟七丌丒丅丘 且专三丈业下丅丕丅, int 不万不丕丕与七丈万, 丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁, int 丝丅与三下丁丂七专, List<丅万丟丂丆丙且一丂> 丞东丈丙丌丈丄丙专, int 丆三丐下丗丐丈且万, int 业丘一东上丗上业丂, int 丙丐丄东丆业丒丒丅, 丅丂丑丏丆与不丁东 丈丙丗丈且丂丌丌丆, int 丅专丝丅丕丙不且东, int 丂丞丈丞上丗不东丟, Dictionary<int, int> 丂丈丏专万万丄东业, Dictionary<int, int> 世丗与不丝丅丗丅丂) { }

	internal void 专丕业业东丕丝下与(int 丄上丂丄不东丒一丄, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下, bool 丒丘丘专丑丌丐丐丅) { }

	internal void 且不丐与丟丅丝业丌(int 丕丞与与丑丄七下世) { }

	private bool 丕丈丐丗世丁世与丕(int 业与与丟丁专丆万丗) { }

	internal void 丕丞丒丑三下丄东丗(bool 不丑丘丒丘丈丗丗丐, int 丝业丙丁丗丄丕丄丏, float 上丗丏丂一专丆东丙) { }

	internal void 世东上丛业丟丆一且(int 丘丙丝与专丆东丞丘) { }

	internal void 丙丂业丈丙丏世丕丞(int 丏丛下一下丑且七丗, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下, bool 丒丘丘专丑丌丐丐丅) { }

	internal void 业丒下丝不丌上一业(int 丕丙丙与丝丂东三丙) { }

	internal void 业东丒一丐丌丕万丆(int 丌世丈丕丐丏丌丘不, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下, bool 丒丘丘专丑丌丐丐丅) { }

	internal void 丛一万丌丟丝丄丂丗(丈丙丌丟七丌丒丅丘 丂一丈七丈丂且丂丑, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下, bool 丒丘丘专丑丌丐丐丅) { }

	internal void 东丞丏不世不丘丂下(List<丅万丟丂丆丙且一丂> 丗丄与丛丙丏丂不丆, RewardWindowController 丁丑上上丙丟一一丐) { }

	internal void 丝三下上丗丙丙丘丁(int 丑丌丛万丏丈不丞三, 丝东东七丆七丞丗下 丝三丁丌丝三丅世下, bool 丒丘丘专丑丌丐丐丅) { }

	private static CultureInfo 丟上丏丘丆丂三丘万() { }

	internal void 丟专丗三丁上专丌丑() { }

}
