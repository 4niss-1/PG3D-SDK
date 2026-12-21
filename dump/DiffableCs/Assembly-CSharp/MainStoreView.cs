//Type is in global namespace

internal sealed class MainStoreView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<下丐东丄丝上丄丅丌, Boolean> <>9__81_0; //Field offset: 0x8
		public static Func<丛丛三上丙东东三与, Boolean> <>9__81_1; //Field offset: 0x10
		public static Func<丛丛三上丙东东三与, Boolean> <>9__81_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丄丌且业且与丞业上(丛丛三上丙东东三与 value) { }

		internal bool 与世万业丈丟三丅万(丛丛三上丙东东三与 x) { }

		internal bool 世丝下下丌丟丑丟与(下丐东丄丝上丄丅丌 sec) { }

	}

	public class MainStoreTypeSettings
	{
		public string type; //Field offset: 0x10
		public List<GameObject> objectsToEnable; //Field offset: 0x18
		public string headerKey; //Field offset: 0x20

		public MainStoreTypeSettings() { }

	}

	[CompilerGenerated]
	private sealed class 一丝丑与丄且世丘不
	{
		public 下丐东丄丝上丄丅丌 sectionToSelect; //Field offset: 0x10
		public MainStoreView <>4__this; //Field offset: 0x18

		public 一丝丑与丄且世丘不() { }

		internal bool 丛丅东丟丙丕丅且丄(丞与丌丁业丞丆丌业 x) { }

		internal void 丟专业业丏不三丙七() { }

	}

	[CompilerGenerated]
	private sealed class 丄不丏与丂丁丞丑丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MainStoreView <>4__this; //Field offset: 0x20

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
		public 丄不丏与丂丁丞丑丝(int <>1__state) { }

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
	private sealed class 丐丝三丂业丞丝丙三
	{
		public 下丐东丄丝上丄丅丌 section; //Field offset: 0x10

		public 丐丝三丂业丞丝丙三() { }

		internal bool 丗丆丛丙万丝丁丂丏(MainStoreSectionView x) { }

	}

	[CompilerGenerated]
	private sealed class 且丌丘上丅下丛上丈
	{
		public string storeType; //Field offset: 0x10

		public 且丌丘上丅下丛上丈() { }

		internal bool 下专不丁专丙世丁业(MainStoreTypeSettings x) { }

	}

	[CompilerGenerated]
	private sealed class 丘一且丑东业丛世丐
	{
		public 下丐东丄丝上丄丅丌 section; //Field offset: 0x10

		public 丘一且丑东业丛世丐() { }

		internal bool 丕丆丁丆丘丆东三丁(MainStoreSectionView x) { }

	}

	[CompilerGenerated]
	private static Action<String> 丕专丘上丝丁一与丏; //Field offset: 0x0
	private const double 丄丏东丁丌丕丈丆丄; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<String> 下七丕业东丁丆丕专; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<丗丕一万三丘丏丄丕> 丛丈业且丕丐丛且与; //Field offset: 0x10
	private static MainStoreView 丏世丑丌且丂业丒世; //Field offset: 0x18
	[CompilerGenerated]
	private static bool <万与专下丞丒丑丌上>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private List<MainStoreTypeSettings> storeTypeSettingsList; //Field offset: 0x50
	[SerializeField]
	private UILabel headerLabel; //Field offset: 0x58
	[SerializeField]
	private BannerWindowWithBack _bannerWindow; //Field offset: 0x60
	[SerializeField]
	private GameObject _holder; //Field offset: 0x68
	[SerializeField]
	private MainStoreSectionTab sectionTab; //Field offset: 0x70
	[SerializeField]
	private MiniPoolMonoBehaviour sectionViewPool; //Field offset: 0x78
	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x80
	[SerializeField]
	private ScrollViewHelper srollViewHelper; //Field offset: 0x88
	[SerializeField]
	private Transform selectSectionPoint; //Field offset: 0x90
	[SerializeField]
	private float scrollDelta; //Field offset: 0x98
	[SerializeField]
	private float tutorialDelta; //Field offset: 0x9C
	[SerializeField]
	private MiniPoolGroup storePromotionPoolGroup; //Field offset: 0xA0
	[SerializeField]
	private MiniPoolGroup storePromotionInfoPoolGroup; //Field offset: 0xA8
	[SerializeField]
	private Transform promotionInfoUIHolder; //Field offset: 0xB0
	[SerializeField]
	private StorePromotionInfoUIAbstract currentPromotionInfoUI; //Field offset: 0xB8
	[SerializeField]
	private List<UIRect> holderPanels; //Field offset: 0xC0
	[SerializeField]
	private PanelAnchor panelAnchor; //Field offset: 0xC8
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0xD0
	[SerializeField]
	private UIWidget lauputWidget; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> showToNonPaingUsers; //Field offset: 0xE0
	[SerializeField]
	private GuiApplyersGroup guiApplyersGroup; //Field offset: 0xE8
	[SerializeField]
	private float messageTime; //Field offset: 0xF0
	[SerializeField]
	private GameObject purchaseConfirmationHolder; //Field offset: 0xF8
	[SerializeField]
	private LoadingAnimation loadingAnimation; //Field offset: 0x100
	[SerializeField]
	private BankBannersHolder bannersHolder; //Field offset: 0x108
	[SerializeField]
	private GameObject loginMessageHolder; //Field offset: 0x110
	[SerializeField]
	private UILabel loginMessageLabel; //Field offset: 0x118
	[SerializeField]
	private UILabel messageLable; //Field offset: 0x120
	[SerializeField]
	private ItemListFromInventoryUI currencyUI; //Field offset: 0x128
	[SerializeField]
	private TemplateEventInfoHolder templateEventInfoHolder; //Field offset: 0x130
	[CompilerGenerated]
	private string <丏业下万专丑丌东下>k__BackingField; //Field offset: 0x138
	private readonly Dictionary<String, 下丐东丄丝上丄丅丌> 与丘世下丒与丏不与; //Field offset: 0x140
	private List<丞与丌丁业丞丆丌业> 丐丒业丟三且丌丒丟; //Field offset: 0x148
	private readonly Dictionary<String, MainStoreSectionView> 丄万不丅丐丈专下丌; //Field offset: 0x150
	private MainStoreSectionView 专丙丑丛世丈丕丌七; //Field offset: 0x158
	private Dictionary<String, String> 不丐丞与丘丏丙丘三; //Field offset: 0x160
	private readonly List<下丐东丄丝上丄丅丌> 万丅三丁万东丒与一; //Field offset: 0x168
	private bool 七专丂丕世丑丈丟不; //Field offset: 0x170
	private bool 丟丗丒丏七不与丘东; //Field offset: 0x171
	private Coroutine 丁丕丏丞丘专丌一丒; //Field offset: 0x178
	private bool 世丂七丄丂丕下三丞; //Field offset: 0x180
	private bool 丛丝丘上丘东丁专丏; //Field offset: 0x181
	private float 三一且丈丌专丆且丐; //Field offset: 0x184
	[SerializeField]
	private UIScrollBar scrollBar; //Field offset: 0x188
	private string 一业专上丆三七三一; //Field offset: 0x190
	private Color 丂一丕丑万丁东丟东; //Field offset: 0x198
	private bool 丘丘丈丁下万下丅不; //Field offset: 0x1A8
	private bool 丁丈丞东丈丌与丈不; //Field offset: 0x1A9
	private bool 丕世丁不东一世丈业; //Field offset: 0x1AA
	[SerializeField]
	private PreviewOfferPackController _previewOfferPackController; //Field offset: 0x1B0
	private 丗丕一万三丘丏丄丕 业上三丘丐一不丘丏; //Field offset: 0x1B8
	[SerializeField]
	internal float TMP_ScrollToRightDelta; //Field offset: 0x1C0
	private string 上一丘丂一丙丄与世; //Field offset: 0x1C8

	internal static event Action<String> 下七丕业东丁丆丕专
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<String> 丕专丘上丝丁一与丏
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal static event Action<丗丕一万三丘丏丄丕> 丛丈业且丕丐丛且与
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal float 丁万丕丂万下丌丁丞
	{
		internal get { } //Length: 9
	}

	internal static bool 丁丏七世丑丝一丕七
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 60
	}

	internal string 丆丘丂丙且上东丂世
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal static MainStoreView 下专专丆丞下东丂万
	{
		internal get { } //Length: 55
	}

	internal StorePromotionInfoUIAbstract 丏下丌丕丙一七丐不
	{
		internal get { } //Length: 8
	}

	private Dictionary<String, String> 丑丟丏万丒丙丘一丂
	{
		private get { } //Length: 909
	}

	internal MainStoreSectionView 丒丛万世丂专丐丐丒
	{
		internal get { } //Length: 8
	}

	internal GameObject 东丆丆上一且与下一
	{
		internal get { } //Length: 5
	}

	public MainStoreView() { }

	private void OnEnable() { }

	public void ShowMessage(string 与丏丂万一丌不万丂) { }

	public void U_GoToTicketsBank() { }

	private void Update() { }

	[CompilerGenerated]
	internal static void 一三丁丛一不上丞七(Action<String> 丒丂丐丘丂三丅丐丕) { }

	private void 丁不丐丁世丝丛上七() { }

	private void 丁东丄丁上与万丂丗() { }

	private void 丂一丞丛且丄三丂丛(string 丟一丙万一丌世不丈) { }

	private void 七丄丈丆上丏丕三上(string 一一丄丟丐丅丝万不) { }

	private void 七且下一丞丆丝下丆(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 七丘世业专丑丁丈东(string 丒丂丐丘丂三丅丐丕) { }

	private void 丅丆万丐世丈万七丝(下丐东丄丝上丄丅丌 丆专丝丒丞丙丄下丌) { }

	internal GameObject 丅与丞丐丌与不世下() { }

	internal MainStoreSectionView 丆不下七世三世丞三() { }

	private void 丆丏丗丈三专丂上三() { }

	private void 丈与丁丏丒东三丐不(StorePromotionInfoUIAbstract 丛丈下三丝丘丂丆丑) { }

	private void 丈丘丏七丙丆下丕与() { }

	private bool 丈东七丐丙丆丒丆下() { }

	internal void 三下丗且丛东丐丒业() { }

	internal StorePromotionInfoUIAbstract 三丌不丄上丕且丙丁() { }

	private void 三丘上丟三下丛丈丐(丗丕一万三丘丏丄丕 丘丅丏丗业丄丏一丟) { }

	internal void 上一丅丐丂且丛丑丑() { }

	private void 上丅丘一业丑且与丑(string 且三与不万专丛一下) { }

	private void 上丆不丌业业丑与丒() { }

	private void 上丘世丙丈丁丝下丕(丗丕一万三丘丏丄丕 丐不丝东丟七且不业) { }

	internal void 上业丌丑丁丅丟不丐(BannerWindowType 丝丏丒丗丅丏三丟专, 丒且丅丗与东丏且丁 丁业丛丙丕丁专丄万 = null) { }

	[CompilerGenerated]
	internal static void 下丒丅东七且丒丐三(Action<丗丕一万三丘丏丄丕> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 下业东下丟丟上不丗(Action<String> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丌一世丂丛丒东与丒(Action<丗丕一万三丘丏丄丕> 丒丂丐丘丂三丅丐丕) { }

	internal void 丌一丘丙丌七丂丒丒(bool 丁丟下上一丕丕丅业) { }

	private void 丌上丑世丐丐世专七() { }

	internal void 丌不丁丏丂丟不丌下() { }

	internal void 丌专丞丐丛与与一上(string 万业丁且业丄三上丒, bool 与丟不丅丟丕丈与专) { }

	internal void 丌专丞丐丛与与一上(下丐东丄丝上丄丅丌 丆专丝丒丞丙丄下丌, bool 与丟不丅丟丕丈与专, bool 丗丑丕业不丂丑丐丂 = false) { }

	private void 不丌丅不丟丅丄丕下(bool 丟丁丈世丒丌上世丄) { }

	[CompilerGenerated]
	internal static void 不业三丐丙一丏三万(Action<String> 丒丂丐丘丂三丅丐丕) { }

	private void 不东丁三丒丄东一不(下丐东丄丝上丄丅丌 丆专丝丒丞丙丄下丌) { }

	internal void 不丞上不丏业丐丒丞(丗丕一万三丘丏丄丕 丘丅丏丗业丄丏一丟) { }

	internal void 与丒三一专丈上丒丄() { }

	internal void 与东世三与丞丒三东() { }

	[CompilerGenerated]
	internal static bool 丏丂丐世且东上丅丈() { }

	internal float 丏世丐丂与一专业七() { }

	private void 丏丝丞丛丐上丌丕丒(丗丕一万三丘丏丄丕 丘丅丏丗业丄丏一丟) { }

	internal void 丐丅丈下丙与不丘丟(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丐三丆丅上世丆丑丛(bool 丅丙七丂七丂丟丅专) { }

	private void 专七丏丝丆丟丕且专(下丐东丄丝上丄丅丌 丆专丝丒丞丙丄下丌, 丕上丂丑丗丈且丝丘 业丌丝丈丛业与丒业) { }

	internal static MainStoreView 专丅丈丅丗七一丕丛() { }

	private void 丗丆丗丘丄丌丙业丞(下丐东丄丝上丄丅丌 丆专丝丒丞丙丄下丌) { }

	private void 丗丑丁丁丒丙七丈丅() { }

	private Dictionary<String, String> 丗丘丂专丅专丛丐丅() { }

	[IteratorStateMachine(typeof(丄不丏与丂丁丞丑丝))]
	private IEnumerator 丗丞丅上丘与丐万不() { }

	[CompilerGenerated]
	private void 且不丅丙丌一丟丈世() { }

	[CompilerGenerated]
	internal string 世专丘丗且与丂丝专() { }

	internal void 丘丅业丅不丑丟丗丟(丕丐七丘丈丆丅丌丒 丕丞丒丆东丑丗丞不) { }

	private void 丘丆丞东丛不丙丁且(丒且丅丗与东丏且丁 东丟上与上丝丛丒丟) { }

	[CompilerGenerated]
	internal static void 丘业丒专万丛丟丆丒(Action<String> 丒丂丐丘丂三丅丐丕) { }

	private void 丙丈与丅丙业丅下丅(下丐东丄丝上丄丅丌 丆专丝丒丞丙丄下丌) { }

	private void 丙不七一丐且业丟与(double 丕丈丆丝世世三丁丅, 下丐东丄丝上丄丅丌 一丏丐丒丈东专丞世 = null) { }

	internal void 东下七丑不一七一丞() { }

	private void 东且丞七上丕丅丝丏() { }

	private void 丝丌东世专丙丛万不(丗丕一万三丘丏丄丕 丘丅丏丗业丄丏一丟) { }

	private void 丝世专丘丑下一丂丞(string 一一丄丟丐丅丝万不) { }

	private void 丟下与丞丟丙丏丙丞(bool 丅丙七丂七丂丟丅专 = false) { }

	[CompilerGenerated]
	private static void 丟丒专丕丗丂丗且丌(bool 丒丂丐丘丂三丅丐丕) { }

}
