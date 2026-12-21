//Type is in global namespace

public class AlmanachMainUI : BannerWindow, 一丙丘七东丂世专丒
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<AlmanachWeaponSet> <>9__70_0; //Field offset: 0x8
		public static Comparison<且丈丆丕丒丒且丁与> <>9__74_0; //Field offset: 0x10
		public static Func<且丈丆丕丒丒且丁与, CategoryNames> <>9__74_1; //Field offset: 0x18
		public static Func<且丈丆丕丒丒且丁与, Int32> <>9__74_2; //Field offset: 0x20
		public static Predicate<且丈丆丕丒丒且丁与> <>9__74_3; //Field offset: 0x28
		public static Comparison<且丈丆丕丒丒且丁与> <>9__74_4; //Field offset: 0x30
		public static Action<Boolean> <>9__106_0; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal int 丂一丙丝丟丑不丘丏(且丈丆丕丒丒且丁与 x) { }

		internal void 丅丐丆丁世丟丛上丄(bool e) { }

		internal bool 丅专丏丒世七丑丏丟(AlmanachWeaponSet set) { }

		internal bool 万一三丘与丒丗丞丅(且丈丆丕丒丒且丁与 x) { }

		internal int 丌与丛三丘丌一丒丂(且丈丆丕丒丒且丁与 x, 且丈丆丕丒丒且丁与 y) { }

		internal CategoryNames 丏一丒东丅丒三丕业(且丈丆丕丒丒且丁与 x) { }

		internal int 业丒丙丏三丄丞丕专(且丈丆丕丒丒且丁与 x, 且丈丆丕丒丒且丁与 y) { }

	}

	internal class WeaponSetsScrollSettings
	{
		public 东丐丐世丅上丐丒丌 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14
		public int hightFixer; //Field offset: 0x18

		public WeaponSetsScrollSettings() { }

	}

	internal class WeaponsScrollSettings
	{
		public 东丐丐世丅上丐丒丌 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14

		public WeaponsScrollSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丂丞丛上丆丅万丑东
	{
		public int weaponId; //Field offset: 0x10

		public 丂丞丛上丆丅万丑东() { }

		internal bool 不不且丟丞丘丞世世(且丈丆丕丒丒且丁与 x) { }

	}

	internal enum 丄专丁东七不丆三与 : int
	{
		None = 0,
		Number = 1,
		Category = 2,
		Purchased = 3,
	}

	[CompilerGenerated]
	private sealed class 丈丕丟丞不业丐丌三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 丈丕丟丞不业丐丌三(int <>1__state) { }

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
	private sealed class 不丅丞一丌丌专丝东
	{
		public string id; //Field offset: 0x10

		public 不丅丞一丌丌专丝东() { }

		internal bool 丂丞丏三丐丆一丈世(EndlessScrollCell x) { }

	}

	internal enum 丙丅丆丄丙丛丌东丕 : int
	{
		None = 0,
		Weapons = 1,
		WeaponSets = 2,
	}

	[CompilerGenerated]
	private sealed class 丛专丕七丄丝不一丘
	{
		public string id; //Field offset: 0x10

		public 丛专丕七丄丝不一丘() { }

		internal bool 丛丟一三丑万世丛东(EndlessScrollCellDynamic x) { }

	}

	public static AlmanachMainUI instance; //Field offset: 0x0
	internal static int 丑丆丞丗丕丛丈专丛; //Field offset: 0x8
	internal static bool 上丙丟丏万丂丟下丅; //Field offset: 0xC
	[CompilerGenerated]
	private static Action<丙丅丆丄丙丛丌东丕, 丄专丁东七不丆三与> 与丛七丝不东丟丑万; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 丒世丌丑丏丅丛丂不; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<且丈丆丕丒丒且丁与> 丛专丌不丕丟专丁丗; //Field offset: 0x20
	private static bool 万丟丈丗上三丕与丌; //Field offset: 0x28
	private static bool 下丅丐三丒丏世丒业; //Field offset: 0x29
	[SerializeField]
	private UIButton arButton; //Field offset: 0x1A0
	[SerializeField]
	private List<WeaponsScrollSettings> weaponsScrollSettings; //Field offset: 0x1A8
	[SerializeField]
	private List<WeaponSetsScrollSettings> weaponSetsScrollSettings; //Field offset: 0x1B0
	private 丙丅丆丄丙丛丌东丕 业七万丗丕世丆丕东; //Field offset: 0x1B8
	private 丄专丁东七不丆三与 世专丛丒丕一与丆专; //Field offset: 0x1BC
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
	private 且丈丆丕丒丒且丁与 丒丆丘丘万万丕丂专; //Field offset: 0x248
	private List<且丈丆丕丒丒且丁与> 万三三丙不与不七七; //Field offset: 0x250
	private Color 丂一丕丑万丁东丟东; //Field offset: 0x258
	private bool 丘丘丈丁下万下丅不; //Field offset: 0x268
	private Coroutine 一且丁丞丑丝丟丛丟; //Field offset: 0x270
	private IDisposable 下丝丏上丛丄丟万丈; //Field offset: 0x278
	[SerializeField]
	public List<UIRect> weaponRectsToUpdate; //Field offset: 0x280
	[SerializeField]
	public List<UIRect> weaponSetRectsToUpdate; //Field offset: 0x288
	private WeaponsScrollSettings 丈万业专丞丁专七下; //Field offset: 0x290
	private WeaponsScrollSettings 丌丑上一丑万丆丂丗; //Field offset: 0x298
	private WeaponSetsScrollSettings 丕上不世丆丝下丝丅; //Field offset: 0x2A0
	private WeaponSetsScrollSettings 丕丗与业丆丁丒上东; //Field offset: 0x2A8
	private IDisposable 丝丒专丅丟丄业丙丄; //Field offset: 0x2B0

	internal static event Action<丙丅丆丄丙丛丌东丕, 丄专丁东七不丆三与> 与丛七丝不东丟丑万
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 丒世丌丑丏丅丛丂不
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<且丈丆丕丒丒且丁与> 丛专丌不丕丟专丁丗
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal 且丈丆丕丒丒且丁与 丐丑丗下丌业专丑丂
	{
		internal get { } //Length: 8
	}

	internal static bool 丐丞丌丁丛丞丕东丙
	{
		internal get { } //Length: 206
	}

	private List<且丈丆丕丒丒且丁与> 丞丙丁丌丕一七丙丂
	{
		private get { } //Length: 8
	}

	private static AlmanachMainUI() { }

	public AlmanachMainUI() { }

	public void AlmanachCategorySelected(丙丅丆丄丙丛丌东丕 丌丌下一丒不丒丌业, 丄专丁东七不丆三与 丁丅七三一丆与丒一) { }

	public void ARButtonPressed() { }

	protected virtual void Awake() { }

	public override float GetDelayTurnOff() { }

	public AlmanachEndlessScrollCell GetWeaponCell(string 丅丐丝与一丌丛丑丒) { }

	public AlmanachWeaponSetCell GetWeaponSetCell(string 丅丐丝与一丌丛丑丒) { }

	public WeaponSetsScrollSettings GetWeaponSetsUISettings() { }

	public WeaponsScrollSettings GetWeaponsUISettings() { }

	public virtual void Hide() { }

	public void HideAlmanachHelpUI() { }

	public override bool IsEnabledLobbyCamera() { }

	public override bool IsVisibleLobbyMenu() { }

	public bool NeedUpdateWeaponRects() { }

	public bool NeedUpdateWeaponSetsRects() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void Refresh() { }

	public virtual void Show() { }

	public void ShowAlmanach(丙丅丆丄丙丛丌东丕 丝丏丛七丟丙丑丌丒, 丄专丁东七不丆三与 世丛丂不丕丄丘与丁, int 丅丅丈东三丈且东世, bool 丟上丝丑丙业丝丆丛 = true) { }

	public void ShowAlmanachHelpUI() { }

	public void ToEnd() { }

	public void ToNextReward() { }

	public void ToStart() { }

	public override void TurnOff() { }

	public override void TurnOn() { }

	public void U_Back() { }

	private void Update() { }

	public void UpdateCollectWeaponsStepUI() { }

	public void UpdateView() { }

	public void UpdateWeaponRects() { }

	public void UpdateWeaponSetRects() { }

	[IteratorStateMachine(typeof(丈丕丟丞不业丐丌三))]
	internal static IEnumerator 丂业丗丘东万下三丈() { }

	private void 七丏丗丅丙丅丏丟丆() { }

	[CompilerGenerated]
	internal static void 丄三丞丏专丝丆上世(Action<丙丅丆丄丙丛丌东丕, 丄专丁东七不丆三与> 丒丂丐丘丂三丅丐丕) { }

	internal void 丅丏丌丛丐三丗业东(bool 丒丂丐丘丂三丅丐丕) { }

	private List<且丈丆丕丒丒且丁与> 丅丑丕万一业丗丂世() { }

	private void 丅业丌一丙丂丘且丁() { }

	private void 丅丝业三丆丙业与丐() { }

	private void 万丅丑丆丄丗丈上一() { }

	private void 丈丛丑丏业万下一且(int 丘丌专丙丄下丆丟丅, bool 丟上丝丑丙业丝丆丛 = true) { }

	private bool 三三丘丘丝丛丑丏丘() { }

	private void 三下丗且丛东丐丒业() { }

	private void 三丏世东丝世丏丅丄(int 丟与万万一且丆丒丒) { }

	internal void 三丕不丘丒丘丞世万(且丈丆丕丒丒且丁与 东丁丌丗丙丕三一上) { }

	[CompilerGenerated]
	internal static void 丌七与丆丕上业丝丌(Action<且丈丆丕丒丒且丁与> 丒丂丐丘丂三丅丐丕) { }

	internal 且丈丆丕丒丒且丁与 丌上与丐七东丞与世() { }

	internal static bool 不丐丕丑丗丆丛丈丙() { }

	private void 与丟丁丏丅丝丟不上(丄专丁东七不丆三与 世丛丂不丕丄丘与丁, int 丆丕丞且丝上丏三不, bool 丟上丝丑丙业丝丆丛 = true) { }

	[CompilerGenerated]
	internal static void 丐丝三丞上丂七丅三(Action<且丈丆丕丒丒且丁与> 丒丂丐丘丂三丅丐丕) { }

	private void 丑丈丞且东丅丞三丘() { }

	private void 丒三丛三上丕与万不() { }

	private void 专丐世且丞丄丈丝丂(WeaponsScrollSettings 三东丄三一且丈专丄) { }

	private void 丗丄丄下一丕丁丈一(int 丟与万万一且丆丒丒) { }

	private void 丗与丈世丝与七丝丗() { }

	private List<且丈丆丕丒丒且丁与> 丕丈上丈丝上丑专上(丄专丁东七不丆三与 世丛丂不丕丄丘与丁) { }

	private void 丕三丗业丆业丆丄丄(EndlessScrollCellDynamic 世上丑丅丛七丏七丂) { }

	[CompilerGenerated]
	internal static void 世丂丂不丅一专东丟(Action<丙丅丆丄丙丛丌东丕, 丄专丁东七不丆三与> 丒丂丐丘丂三丅丐丕) { }

	private void 业丂七丑世世东东世() { }

	internal static void 业且丟万丝丕丒丂丘(bool 丂丟丞丑与丁丘丟一) { }

	private void 丛东一丄丛丘三丈丈() { }

	[CompilerGenerated]
	internal static void 东丑丟丒东下下丌丑(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丝丆万下丛专丘丒且() { }

	[CompilerGenerated]
	internal static void 丞下世丒与丅丁丛专(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丟丌丌丏丘丁丑三丄(WeaponSetsScrollSettings 三东丄三一且丈专丄) { }

	private void 丟且丛丏丆丗丅丒丛(EndlessScrollCell 世上丑丅丛七丏七丂) { }

}
