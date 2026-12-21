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
		public static Func<ShardCounter, Boolean> <>9__175_0; //Field offset: 0x28
		public static Func<DetailsCounter, Boolean> <>9__175_1; //Field offset: 0x30
		public static Func<ItemCounter, Boolean> <>9__175_2; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal TournamentReward 丁且丈不丁丞丅一一(TournamentController x) { }

		internal void 丂且东业丗丁丁丐丁(ShardCounter x) { }

		internal void 丅与专丛丟丆丏丏业(ItemCounter x) { }

		internal bool 三丕丙丂丗丄且一丝(ShardCounter counter) { }

		internal bool 下丄丕世丝且丕丂丈(ItemCounter go) { }

		internal bool 丘丗丑七丌专一丙丏(DetailsCounter counter) { }

		internal void 丟且丛专丌不丞丌上(DetailsCounter x) { }

	}

	[CompilerGenerated]
	private sealed class 丕丙丆丙三丁上丛万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Animator anim; //Field offset: 0x20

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
		public 丕丙丆丙三丁上丛万(int <>1__state) { }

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

	private const string 丌丑且丄丑丛且七丌; //Field offset: 0x0
	private const string 丁不丌丏丆丝丐丘丕; //Field offset: 0x0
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
	private UIBasicSprite 下丕丒上丛丛丂丟丟; //Field offset: 0x108
	private UILabel[] 丑丗世万丕上专丐丛; //Field offset: 0x110
	private bool 丑丌三东万丁丛七丞; //Field offset: 0x118
	private bool 七东丑丒与丆丑丛丐; //Field offset: 0x119
	private bool 丒丏一世丐丂丙丝丟; //Field offset: 0x11A
	private bool 丑丏丗丆与丞三丐丁; //Field offset: 0x11B
	private bool 丑丌下丟下专丟丏丛; //Field offset: 0x11C
	private bool 万丂丝丅下世丗一与; //Field offset: 0x11D
	private bool 丈丂丛丅上丂七丗丙; //Field offset: 0x11E
	private bool 三且丏丙丆丙与丘与; //Field offset: 0x11F
	private bool 业不丆丙丌丗丛七万; //Field offset: 0x120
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
	private Dictionary<Int32, ShardCounter> 丈专万丗丙万丞世专; //Field offset: 0x180
	[Header("универсальный счетчик для деталей")]
	[SerializeField]
	private DetailsCounter _templateEventDetailsReward; //Field offset: 0x188
	private Dictionary<Int32, DetailsCounter> 东丈丞丆业丏丛丐丑; //Field offset: 0x190
	[Header("универсальный счетчик для предметов")]
	[SerializeField]
	private ItemCounter _itemCounterExample; //Field offset: 0x198
	[CanBeNull]
	private Dictionary<Int32, ItemCounter> 丈丄上上丆丈且丁丟; //Field offset: 0x1A0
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
	private bool 丗丞丞东专丛下万且; //Field offset: 0x288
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

	private static CultureInfo 丂丗丙丐三丟丂丑与
	{
		private get { } //Length: 64
	}

	public GameObject 七万且世上丛下丝且
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丄丏万七上业丂一丈
	{
		 get { } //Length: 119
	}

	public GameObject 丅七丄丅丗丒丞七丞
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丅丆且丑丁业且上丅
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丅丗丂一丈业丐下丒
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丅丞七丈下丞下丁丌
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丆丗丑丞丞与丂丈丗
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 万不上丒且丆七丛不
	{
		 get { } //Length: 5
	}

	public Transform 万丞丂丕丟丂七且丌
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丈丛业一业与丅丘三
	{
		 get { } //Length: 8
	}

	public GameObject 丈丝丛业丁丁一上东
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 三业丞丏丒丈丑一与
	{
		 get { } //Length: 8
	}

	public Transform 上业丏专丞丅丙丑丞
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 下丐一东丂丄下丕丙
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 下丕丛丙不丛丘丟不
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丏七与七丗丛七丒世
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丏丆与世专三丈丗丁
	{
		 get { } //Length: 8
	}

	public Transform 专丄与业下三丝三丑
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丗七丌丝丄丘丒上丘
	{
		 get { } //Length: 8
	}

	public GameObject 且下丗丄三一丛不下
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丕下丛丙丂三丏丁丐
	{
		 get { } //Length: 8
	}

	public UIBasicSprite[] 丕东丗丌丟不丑世丛
	{
		 get { } //Length: 394
	}

	public UIBasicSprite 世丑且丑上丄三丁丕
	{
		 get { } //Length: 119
	}

	public UIBasicSprite 丘上丗丈丒三丌丈且
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丘丘七丟与丟丆丕上
	{
		 get { } //Length: 119
	}

	public UIBasicSprite 丛不丗不丆三不三丄
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 东丅丘专丛丅丆三丌
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 东丌丛丛七三丅下丕
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丝丅三下上丛丛丄东
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丝三丂丗丄丘丆一丞
	{
		 get { } //Length: 8
	}

	public RewardWindowView() { }

	public bool AnyRewardIsActive() { }

	public void DisableRewardAnimations() { }

	public void DisableRewards() { }

	public void DisableTrophies() { }

	public bool EnableRewardAnimationForType(丅丂专上不专丑专不 丟丆丆丐丝丙万丑且) { }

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

	public GameObject GetRewardFrameForType(丅丂专上不专丑专不 丟丆丆丐丝丙万丑且) { }

	public bool IsCounting() { }

	public void ResetFlags() { }

	public void Resize() { }

	public void RunCounting() { }

	public void SetRewardSpriteColor(UIBasicSprite 丕丞丁东丝丂丌下丆, Color 丌丆丗丙专丄东与丕) { }

	public void ShowTrophiesForItems(List<Texture> 世丟丞丝三丝丗丁丆) { }

	public void StopCounting() { }

	internal void 一丄万业丅不丑七东(int 丟丂丁丌下一东不丒, bool 丕一业丐丝三不丟丗, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐, bool 丞丅三丁丘且一丝不) { }

	private static CultureInfo 一上丆丄七业万一七() { }

	internal void 丁丑丈与不丄与丏丑(int 下东丈且一丞业且下, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐, bool 丞丅三丁丘且一丝不) { }

	internal void 七丂丆七丛世丐丈三(int 世丟下丝万丆丂且与) { }

	private bool 丆丐丈丝丟七万不丝(List<七丗丛丁丗与三不万> 丂丐与丑下丒丁世丆, int 丑丞不丒丙丌丘上与) { }

	internal void 万丆丈一丙七丙一丝(int 丂上丙丏丞不丙世丑) { }

	internal void 丈专东三丕丕丂丅丏(int 丟一不丅丟且丁下一, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐, bool 丞丅三丁丘且一丝不) { }

	internal void 三丘丒丗丞七丕丙丑(int 上东丘七且下丆丈不, int 丒丄丈丘丞且丝专专, int 丞丅丂丘丞业丑丕丅, int 不丁丛万不不丙丛丞, int 丗丞丛下下丞不丁丁, bool 三丄且上丏丏丛丏丒, int 七七丝丐丂一丏丝丆, int 丕专丞不专且不世丌, int 丟一不丅丟且丁下一, int 丐丘丐丑丗且业三万, OfferItem 丂丛且丒且丈上不东, OfferItem 丛丂下丒丞丅专丙丌, 东不丂丙上一丑丐丂 丝上丝一丌上世丕万, int 丂丅丙丛丕丞下丘下, 丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万, int 丙丌且三丈丙丘丗上, List<七丗丛丁丗与三不万> 丟三不丑丟丛丁上丗, int 万万丘世丛不万业业, int 万且丑三世丗丆东专, int 丙丄不业丂丄丞下丝, 丌丏专丕与专不丙东 万丞丏丁丕丏不且上, int 丑世丒丘万丌丗下七, int 丛丐下上丛丄丕丕万, Dictionary<Int32, Int32> 下丆万下丑丅三丟一, Dictionary<Int32, Int32> 丁丙丑三与丏七丕丘) { }

	internal void 上丏一丑丌万丈东丏(bool 丝丅丂丟与且丆丗丐, int 丟丁丆丗丆丂丆与丐, float 上万业丂上世三丆万) { }

	internal void 丌且专丁下丅下专七(int 专三与一丘丏且丘万, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐, bool 丞丅三丁丘且一丝不) { }

	internal void 与七万与丁上丅丐丈(List<七丗丛丁丗与三不万> 丂丐与丑下丒丁世丆) { }

	internal void 与不丑丝丝丒丐丗丝(东不丂丙上一丑丐丂 丂丛且丒且丈上不东, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐, bool 丞丅三丁丘且一丝不) { }

	internal void 丏丕且丕业与业三不(Dictionary<Int32, Int32> 丂丅丞一与丆丏丏七, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐 = null, bool 丞丅三丁丘且一丝不 = false) { }

	internal void 丐丆上丏下丘专丘丗(int 世丟下丝万丆丂且与) { }

	internal void 丑丈丏丞丗丝世万三(OfferItem 丂丛且丒且丈上不东) { }

	internal void 丑丕一世丑丌丂丒丁(int 丆丞世丛上东与东丅, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐, bool 丞丅三丁丘且一丝不) { }

	internal void 专丁丄万丝丝丅丏丑(int 世丟下丝万丆丂且与) { }

	internal void 专东三业业丆一东丞(OfferItem 专丂万专专丛与七丙, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐, bool 丞丅三丁丘且一丝不) { }

	[IteratorStateMachine(typeof(丕丙丆丙三丁上丛万))]
	private IEnumerator 丗丅丁下不下丐一丐(Animator 丆丂专丈丂丗丗丘丂) { }

	internal void 且一业丒丞丐丝丕专(int 不不丘业七不东上专, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐, bool 丞丅三丁丘且一丝不) { }

	internal void 且丁丝丛下万与丆丂(int 丄丘业上丒丒丞一丂, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐, bool 丞丅三丁丘且一丝不) { }

	internal void 丕上丆不丅且万丙丘(Dictionary<Int32, Int32> 丂丅丞一与丆丏丏七) { }

	internal void 世一丒丆丒丕丕丈丒(List<七丗丛丁丗与三不万> 世丟丞丝三丝丗丁丆, RewardWindowController 丌丗丅丁与不丟丆丒) { }

	internal void 世丛上万专三专丑丄(int 丅丌下丄七上下世业, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐, bool 丞丅三丁丘且一丝不) { }

	internal void 世丝与丛下丟东丂丟(int 丕专丞不专且不世丌, 丞七丘上丐丏东丘丁 七丕丙丗丏专丕丕丐, bool 丞丅三丁丘且一丝不) { }

	internal void 丛丏七丛与世丑丑丛(int 丄丘业上丒丒丞一丂) { }

	internal void 东不下丙丞丛上丈丟(int 丂丅丙丛丕丞下丘下) { }

	private bool 东业丅丕丄与丗世且(int 丑丞不丒丙丌丘上与) { }

	internal void 丝丑丄丌丁下丘丁丝(int 世丟下丝万丆丂且与) { }

	internal void 丝丑丟世万丗丅与丄(int 世丟下丝万丆丂且与) { }

	internal void 丝丕丏下丕与丛七丟() { }

	internal void 丞东世专丞东丂丕丕() { }

}
