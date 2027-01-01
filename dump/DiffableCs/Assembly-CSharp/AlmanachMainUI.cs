//Type is in global namespace

public class AlmanachMainUI : BannerWindow, 丈专丄丘业丈丌世世
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<AlmanachWeaponSet> <>9__70_0; //Field offset: 0x8
		public static Comparison<丛三丌丆业丝上丟丒> <>9__74_0; //Field offset: 0x10
		public static Func<丛三丌丆业丝上丟丒, CategoryNames> <>9__74_1; //Field offset: 0x18
		public static Func<丛三丌丆业丝上丟丒, int> <>9__74_2; //Field offset: 0x20
		public static Predicate<丛三丌丆业丝上丟丒> <>9__74_3; //Field offset: 0x28
		public static Comparison<丛三丌丆业丝上丟丒> <>9__74_4; //Field offset: 0x30
		public static Action<bool> <>9__106_0; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal bool 丅七上东丁一丛七与(AlmanachWeaponSet set) { }

		internal bool 丆专东丁丆丙业与一(丛三丌丆业丝上丟丒 x) { }

		internal int 丌丂万上世丞丂丁丈(丛三丌丆业丝上丟丒 x, 丛三丌丆业丝上丟丒 y) { }

		internal CategoryNames 且与丆丒不丗万丈丒(丛三丌丆业丝上丟丒 x) { }

		internal int 业七七东万且丌专丑(丛三丌丆业丝上丟丒 x, 丛三丌丆业丝上丟丒 y) { }

		internal void 丛万一不专丙丌丘丘(bool e) { }

		internal int 丟丐丞丂与上专丘丅(丛三丌丆业丝上丟丒 x) { }

	}

	public class WeaponSetsScrollSettings
	{
		public 丁下丙下丏丒丏丑丗 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14
		public int hightFixer; //Field offset: 0x18

		public WeaponSetsScrollSettings() { }

	}

	public class WeaponsScrollSettings
	{
		public 丁下丙下丏丒丏丑丗 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14

		public WeaponsScrollSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丁上丅丙丏丟一业丒
	{
		public int weaponId; //Field offset: 0x10

		public 丁上丅丙丏丟一业丒() { }

		internal bool 世丈专业三专丑丁与(丛三丌丆业丝上丟丒 x) { }

	}

	[CompilerGenerated]
	private sealed class 丂丅丟丙丝丅丈与丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 丂丅丟丙丝丅丈与丛(int <>1__state) { }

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
	private sealed class 七世丞万丛丂上三丁
	{
		public string id; //Field offset: 0x10

		public 七世丞万丛丂上三丁() { }

		internal bool 丒七丕东世一丏丝万(EndlessScrollCellDynamic x) { }

	}

	public enum 七丞上丘丛丑东上七
	{
		None = 0,
		Weapons = 1,
		WeaponSets = 2,
	}

	public enum 丆上丞业丟丗丌万丌
	{
		None = 0,
		Number = 1,
		Category = 2,
		Purchased = 3,
	}

	[CompilerGenerated]
	private sealed class 专三丐丗丟丗丄东丟
	{
		public string id; //Field offset: 0x10

		public 专三丐丗丟丗丄东丟() { }

		internal bool 丗丘丕专丌东上丞业(EndlessScrollCell x) { }

	}

	public static AlmanachMainUI instance; //Field offset: 0x0
	internal static int 丑不丕丗上三七丏上; //Field offset: 0x8
	internal static bool 一丗丞东业丘一丏丏; //Field offset: 0xC
	[CompilerGenerated]
	private static Action<七丞上丘丛丑东上七, 丆上丞业丟丗丌万丌> 下不万与丛三东丟三; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 丗七丗万丆丆丆东丟; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<丛三丌丆业丝上丟丒> 东丏丞丞下上世丕且; //Field offset: 0x20
	private static bool 丅丈丝丆丁与七丆丘; //Field offset: 0x28
	private static bool 丅万七东丐万丑丐丞; //Field offset: 0x29
	[SerializeField]
	private UIButton arButton; //Field offset: 0x1A0
	[SerializeField]
	private List<WeaponsScrollSettings> weaponsScrollSettings; //Field offset: 0x1A8
	[SerializeField]
	private List<WeaponSetsScrollSettings> weaponSetsScrollSettings; //Field offset: 0x1B0
	private 七丞上丘丛丑东上七 且丈丞世世且丟丘丏; //Field offset: 0x1B8
	private 丆上丞业丟丗丌万丌 下丒丅丐丙丏万丈丕; //Field offset: 0x1BC
	[SerializeField]
	public GameObject holder; //Field offset: 0x1C0
	[SerializeField]
	private AlmanachCategorySelectorUI almanachCtegorySelectorUI; //Field offset: 0x1C8
	[SerializeField]
	private AlmanachWeaponInfoUI almanachWeaponInfoUI; //Field offset: 0x1D0
	[SerializeField]
	public AlmanachMigrationUI almanachMigrationUI; //Field offset: 0x1D8
	[SerializeField]
	private AlmanachTutorialManager almanachTutorialManager; //Field offset: 0x1E0
	[SerializeField]
	private UIWidget weaponScrollHolder; //Field offset: 0x1E8
	[SerializeField]
	private EndlessScroll weaponScroll; //Field offset: 0x1F0
	[SerializeField]
	private UIWidget weaponSetsScrollHolder; //Field offset: 0x1F8
	[SerializeField]
	private EndlessScrollDynamic weaponSetsScroll; //Field offset: 0x200
	[SerializeField]
	private AlmanachCollectWeaponsStepUI almanachCollectWeaponsStepUI; //Field offset: 0x208
	[SerializeField]
	private GameObject toStartButton; //Field offset: 0x210
	[SerializeField]
	private GameObject toEndButton; //Field offset: 0x218
	[SerializeField]
	private GameObject toNextRewardButton; //Field offset: 0x220
	[SerializeField]
	private OfferItemView nextRewardUI; //Field offset: 0x228
	[SerializeField]
	private GameObject almanachHelpUI; //Field offset: 0x230
	[SerializeField]
	private UILabel collectedWeaponsCount; //Field offset: 0x238
	[SerializeField]
	private UILabel collectedWeaponSetsCount; //Field offset: 0x240
	private 丛三丌丆业丝上丟丒 丛丕三丘丟东专下丝; //Field offset: 0x248
	private List<丛三丌丆业丝上丟丒> 上丆丗且且一丝万丂; //Field offset: 0x250
	private Color 丛丏与丙三上丂丒丈; //Field offset: 0x258
	private bool 且丆丑丕丛丝东丛专; //Field offset: 0x268
	private Coroutine 丕一专丙专丝丗丌一; //Field offset: 0x270
	private IDisposable 东七丕丙丛丑丕七丑; //Field offset: 0x278
	[SerializeField]
	public List<UIRect> weaponRectsToUpdate; //Field offset: 0x280
	[SerializeField]
	public List<UIRect> weaponSetRectsToUpdate; //Field offset: 0x288
	private WeaponsScrollSettings 不业下丄丞丐与业丙; //Field offset: 0x290
	private WeaponsScrollSettings 且业丒丁丏东且丄丝; //Field offset: 0x298
	private WeaponSetsScrollSettings 丅万丟丙万丏丅丕东; //Field offset: 0x2A0
	private WeaponSetsScrollSettings 丈丂丂丑七与世且丐; //Field offset: 0x2A8
	private IDisposable 上与丙七七丈丙丌与; //Field offset: 0x2B0

	internal static event Action<七丞上丘丛丑东上七, 丆上丞业丟丗丌万丌> 下不万与丛三东丟三
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal static event Action 丗七丗万丆丆丆东丟
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	internal static event Action<丛三丌丆业丝上丟丒> 东丏丞丞下上世丕且
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	private List<丛三丌丆业丝上丟丒> 一万万东七丁不丟上
	{
		 get { } //Length: 8
	}

	internal 丛三丌丆业丝上丟丒 下丅丙下丐丒三丘丑
	{
		 get { } //Length: 8
	}

	internal static bool 与丁万丐世丌丏丘丌
	{
		 get { } //Length: 206
	}

	private static AlmanachMainUI() { }

	public AlmanachMainUI() { }

	public void AlmanachCategorySelected(七丞上丘丛丑东上七 万下专三丟丗与丒丗, 丆上丞业丟丗丌万丌 丄丕丅丑丝丕上丒丟) { }

	public void ARButtonPressed() { }

	protected override void Awake() { }

	public float GetDelayTurnOff() { }

	public AlmanachEndlessScrollCell GetWeaponCell(string 不丟丏丑丆丄丝丛丑) { }

	public AlmanachWeaponSetCell GetWeaponSetCell(string 不丟丏丑丆丄丝丛丑) { }

	public WeaponSetsScrollSettings GetWeaponSetsUISettings() { }

	public WeaponsScrollSettings GetWeaponsUISettings() { }

	public override void Hide() { }

	public void HideAlmanachHelpUI() { }

	public bool IsEnabledLobbyCamera() { }

	public bool IsVisibleLobbyMenu() { }

	public bool NeedUpdateWeaponRects() { }

	public bool NeedUpdateWeaponSetsRects() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void Refresh() { }

	public override void Show() { }

	public void ShowAlmanach(七丞上丘丛丑东上七 丅一丂丐丁丂丌丁丈, 丆上丞业丟丗丌万丌 丆丈丑丅七业七丕业, int 丘专丙丟丌下丝丈丂, bool 丁丟丅业丅丕丆丆丟 = true) { }

	public void ShowAlmanachHelpUI() { }

	public void ToEnd() { }

	public void ToNextReward() { }

	public void ToStart() { }

	public void TurnOff() { }

	public void TurnOn() { }

	public void U_Back() { }

	private void Update() { }

	public void UpdateCollectWeaponsStepUI() { }

	public void UpdateView() { }

	public void UpdateWeaponRects() { }

	public void UpdateWeaponSetRects() { }

	private void 一与丙丘东与下丗业(EndlessScrollCellDynamic 世丘丂且丄丗一七世) { }

	internal void 丁丂丟丞丙万七业万(丛三丌丆业丝上丟丒 七与丈丟丐与丁丅丏) { }

	private void 丁丆丙丆丙东丙与丏(int 丒丑丙丒一丁丄世不) { }

	internal static bool 丁上三丑丐丘丁七上() { }

	[CompilerGenerated]
	internal static void 丁专丁丟丄与丐业丌(Action<丛三丌丆业丝上丟丒> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 丂上七丕丒丁丐丛七(Action 丁丗世下七丒丑丏丒) { }

	private void 丄上丟丑丌丑丂丕丄(int 丒丑丙丒一丁丄世不) { }

	private void 丅下丂丗丘丆丌世丅() { }

	private void 丅下丅丆东世丙丄上() { }

	private List<丛三丌丆业丝上丟丒> 丅丝专丌一与与丙丅() { }

	private void 丆万丟世丙世丑丒丗() { }

	[CompilerGenerated]
	internal static void 丆丑业上丒七专丁世(Action<七丞上丘丛丑东上七, 丆上丞业丟丗丌万丌> 丁丗世下七丒丑丏丒) { }

	private void 丆且丒三丁丅丙万丑() { }

	private void 丈丈丄丟丌世丒丅丙() { }

	internal 丛三丌丆业丝上丟丒 丈专丗丞丂业丐七丙() { }

	private void 丈丝丙丆世丝丆丌丞(WeaponSetsScrollSettings 丙丈三丘丄与丙丁东) { }

	private void 丈丟东丏上三且丌三() { }

	private void 三丅七丆三丕丝丁丂(WeaponsScrollSettings 丙丈三丘丄与丙丁东) { }

	[IteratorStateMachine(typeof(丂丅丟丙丝丅丈与丛))]
	internal static IEnumerator 上丐丟不丒丑万丕与() { }

	private void 上丝丂丗上业万丂与(int 丟三丕上业且专丑且, bool 丁丟丅业丅丕丆丆丟 = true) { }

	private void 下丄丟丕丟丗丏丒丁() { }

	private void 丌丁丌丑万且丄丟世(丆上丞业丟丗丌万丌 丆丈丑丅七业七丕业, int 丏丕丒丘且一丈丈下, bool 丁丟丅业丅丕丆丆丟 = true) { }

	private void 丌万丑丑世丛丘丝东() { }

	private void 丌丕一丝东万丄丛丘(EndlessScrollCell 世丘丂且丄丗一七世) { }

	private void 不七丄万丘且东丄上() { }

	internal void 丑丏丅七丅七万丕东(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 业丁丘丙丒丑丌万丂(Action<七丞上丘丛丑东上七, 丆上丞业丟丗丌万丌> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 业丐丐下三丒丙丒丗(Action<丛三丌丆业丝上丟丒> 丁丗世下七丒丑丏丒) { }

	private List<丛三丌丆业丝上丟丒> 业业丝丒丒丕下丗丕(丆上丞业丟丗丌万丌 丆丈丑丅七业七丕业) { }

	[CompilerGenerated]
	internal static void 丛丁丆丄业丆万丕专(Action 丁丗世下七丒丑丏丒) { }

	private void 丛世丁业专专下世丐() { }

	private void 丞世丅丝与万丗且丙() { }

	internal static void 丞东七丏一丐丅万下(bool 丆丆下丙世下且与三) { }

	private bool 丟万且七丆丕丟丐一() { }

}
