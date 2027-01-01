//Type is in global namespace

internal sealed class TemplateEventPassShowcaseView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<TemplateEventPremiumOfferView> <>9__57_0; //Field offset: 0x8
		public static Converter<UIScrollView, GameObject> <>9__63_0; //Field offset: 0x10
		public static Predicate<丅万丟丂丆丙且一丂> <>9__82_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丌丁东丗世丘七与世(TemplateEventPremiumOfferView offer) { }

		internal bool 丕且业丞丂丛丈三丛(丅万丟丂丆丙且一丂 item) { }

		internal GameObject 丙丟丕且丆丄下东丕(UIScrollView scroll) { }

	}

	[CompilerGenerated]
	private sealed class 万世丐丄与三丁丒丝
	{
		public string instantly; //Field offset: 0x10
		public string purchased; //Field offset: 0x18

		public 万世丐丄与三丁丒丝() { }

		internal void 三丐下且上丕三丙丄(UILabel label) { }

		internal void 丑丆一丝丂丁七丂业(UILabel label) { }

	}

	[CompilerGenerated]
	private sealed class 丙东丒丆与丙世丞专
	{
		public 丅丌与丙丏一丞丙专 promotion; //Field offset: 0x10

		public 丙东丒丆与丙世丞专() { }

		internal bool 丌上丂丏世三丘下且(丌世丌七专丕三丞世 offer) { }

	}

	private const string 丆东丙丗且丗万丈一; //Field offset: 0x0
	private const string 且丟专世丕上丘万丈; //Field offset: 0x0
	private const string 世东业丑丏下丆上与; //Field offset: 0x0
	private const string 东丒丐丟丕丄丈丅丕; //Field offset: 0x0
	private const string 丟丛丛业丆七丗丒丞; //Field offset: 0x0
	private const string 丒丛上下业一丟丞不; //Field offset: 0x0
	[SerializeField]
	private TemplateEventPassRewardCardView cardPrefab; //Field offset: 0x50
	[SerializeField]
	private Transform infoTarget; //Field offset: 0x58
	[Header("Ribbon")]
	[SerializeField]
	private UIScrollView ribbonScroll; //Field offset: 0x60
	[SerializeField]
	private UIGrid ribbonGrid; //Field offset: 0x68
	[SerializeField]
	private GameObject arrowPrev; //Field offset: 0x70
	[SerializeField]
	private GameObject arrowNext; //Field offset: 0x78
	[SerializeField]
	private UIGrid dotsGrid; //Field offset: 0x80
	[SerializeField]
	private UISprite dotTemplate; //Field offset: 0x88
	[SerializeField]
	private string dotActiveSprite; //Field offset: 0x90
	[SerializeField]
	private string dotInactiveSprite; //Field offset: 0x98
	[SerializeField]
	private Color dotInactiveColor; //Field offset: 0xA0
	[SerializeField]
	private UIWidget ribbonDragArea; //Field offset: 0xB0
	[SerializeField]
	private float ribbonScreenMargin; //Field offset: 0xB8
	[SerializeField]
	private float ribbonArrowOffset; //Field offset: 0xBC
	[Header("Tiers")]
	[SerializeField]
	private List<Transform> tierColumnAnchors; //Field offset: 0xC0
	[SerializeField]
	private List<TemplateEventPremiumOfferView> tierViews; //Field offset: 0xC8
	[SerializeField]
	private List<GameObject> tierPurchasedMarks; //Field offset: 0xD0
	[SerializeField]
	private List<UILabel> tierPurchasedLabels; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> tierBuyButtons; //Field offset: 0xE0
	[SerializeField]
	private List<GameObject> tierDiscountBadges; //Field offset: 0xE8
	[SerializeField]
	private GameObject advancedBonusPlate; //Field offset: 0xF0
	[SerializeField]
	private UILabel advancedBonusLabel; //Field offset: 0xF8
	[SerializeField]
	private GameObject description; //Field offset: 0x100
	[Header("Split")]
	[SerializeField]
	private List<GameObject> splitTierBlocks; //Field offset: 0x108
	[SerializeField]
	private List<GameObject> splitHiddenObjects; //Field offset: 0x110
	[SerializeField]
	private List<UIGrid> splitTierGrids; //Field offset: 0x118
	[SerializeField]
	private List<UILabel> instantlyLabels; //Field offset: 0x120
	[SerializeField]
	private UILabel plusBasicLabel; //Field offset: 0x128
	[SerializeField]
	private List<UIScrollView> splitTierScrolls; //Field offset: 0x130
	[SerializeField]
	private List<UIScrollBar> splitTierScrollBars; //Field offset: 0x138
	private readonly List<TemplateEventPassRewardCardView> 与东丅与七万丞业丅; //Field offset: 0x140
	private readonly List<List<TemplateEventPassRewardCardView>> 丅丐丐丕丄丝与丞世; //Field offset: 0x148
	private readonly List<UISprite> 下丄丁上专丌丙丑丒; //Field offset: 0x150
	private readonly Dictionary<GameObject, Vector3> 东且丁丕丛万丗丁与; //Field offset: 0x158
	private 专世世丛丁丘丞丂丐 下且丒丈丕丑丆丝万; //Field offset: 0x160
	private 丂不丏一七丐丝与丝 三与万万专一东丛不; //Field offset: 0x168
	private List<丌世丌七专丕三丞世> 丅一东与万且丁丑丆; //Field offset: 0x170
	private GameObject 丁不一丄丘三丂世业; //Field offset: 0x178
	private UILabel 下业东业丝丑专一丄; //Field offset: 0x180
	private float 且丁丁下丑下丛上丅; //Field offset: 0x188
	private int 丗一丙丂丄丛业一丞; //Field offset: 0x18C
	private int 丞丐上丅丈丘丄丅丆; //Field offset: 0x190
	private Nullable<float> 丑丙业丞丙丄丏丂丞; //Field offset: 0x194
	private int 一丄丗七万七丘丂丅; //Field offset: 0x19C

	internal int 丟下东三丗丈业丄上
	{
		 get { } //Length: 7
	}

	public TemplateEventPassShowcaseView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPurchaseResponseTimeout() { }

	public void U_RibbonNext() { }

	public void U_RibbonPrev() { }

	private List<ValueTuple<丅万丟丂丆丙且一丂, bool>> 一丕丟丘丈上丑丝且() { }

	private static string 一丝专丂丅丙丏丐丌(Transform 丐业业丝丈不丛丘丏, Transform 世丐不世不东万丘丈) { }

	private bool 丁丙丄丕一丐丒丌丌(丅丌与丙丏一丞丙专 丄上一万三与三世七) { }

	private void 丂一世丛三与三丗世() { }

	private void 丂丟上丁丂东丛丘世(int 专东丘丙丂东一丄丘) { }

	private static T 七丐丟丂不下丁丕丅(List<T> 上丘不丟丞且丁七丙, int 专东丘丙丂东一丄丘) { }

	private void 七且丘下业东丁丟丒(int 丛丟丞业东业丅东丕) { }

	internal void 丄丅丑丒丝世下丏丌() { }

	private void 丅世东丄丆丁专丕丆(UIPanel 七三丐不丕丙丏丆丆, UIPanel 丙业丑七东下丑丈丄) { }

	internal void 丅丞与业世七丂万丂(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, 丂不丏一七丐丝与丝 丒丗丏丂丌丌丘丟丌, List<丌世丌七专丕三丞世> 丕专世下专丅丐丈且) { }

	private static void 丆上与丆丗与丝丈丗(List<GameObject> 上丘不丟丞且丁七丙, TemplateEventPremiumOfferView 丂丙丞丙丟上七丒丄, string 丟丞万且万丁丏不不) { }

	private void 丆业业丒业万七上与(TemplateEventPassRewardCardView 上丂丐丅下丏且丁丈) { }

	private void 万丈丞七丌专丈丌上() { }

	private static bool 万丕业七丒丂丝丏丄(Transform 业丌丁丝丐丂与与三, Transform 三丐丈一专上丐丆专, out float 丄丘一丄丗丑且三丄) { }

	private void 上丌丁丌丈丆不丏丙(丅丌与丙丏一丞丙专 丄上一万三与三世七) { }

	private void 上丗丁专与丑丐七丑() { }

	private static bool 丌七世丏且万丌丐丂(UILabel 东丄丗丕丆丅丟丌丑, Transform 三丐丈一专上丐丆专, out float 丄丘一丄丗丑且三丄, out float 丈丁不七下丛丅一一) { }

	private static void 与丂不丅丛丗丑丁下(UIPanel 七三丐不丕丙丏丆丆, UIPanel 丙业丑七东下丑丈丄) { }

	internal void 与丕下丅下丏专且丄(int 丙东丞东丂丟丑丟丙) { }

	internal int 与丞上专七专丏三丕() { }

	internal void 丏丌丂丟万不丁上丞() { }

	private void 丑七丐且丄丘下丏不(丅丌与丙丏一丞丙专 丄上一万三与三世七) { }

	private void 丑丅丄丛且丌且不丄() { }

	internal void 丑世下丁丙万丏七丙(List<TemplateEventPremiumOfferView> 万一丛丄丟下丐世丏) { }

	private int 专丈丛丟丁三丕丙丝(List<TemplateEventPassRewardCardView> 丌丐丁丏丛世且丑与, UIGrid 丈丁丄丞下丌专丁且, List<丅万丟丂丆丙且一丂> 下丘世丝丝丄且丁丁) { }

	private void 丗丗丅丄丒丛丝丛丞(int 丒丐丑万丝丗七丕丑) { }

	private static void 且丏丘丕丆丕一丟丗(GameObject 丐丒丗丈七业丑丄世, float 丈丘专丁丒万丄丒丝) { }

	private void 丕与丞下丐丗丅丝丝(string 专世丁不丞丘丈丄丑) { }

	private void 丕丝丕下丙丆且丁丐(int 一一业上业丗丗世丟) { }

	private void 世丆专丑下且专丁丝(bool 不丙上丝上丏业丏丟) { }

	private void 世万一丌丘丒丏丕丙(List<丅万丟丂丆丙且一丂> 丏丑丗且三与丝上不, GameObject 一丐丆丞下丆七与丏, UILabel 东丄丗丕丆丅丟丌丑, bool 七不丏丛世丛丒丆丄) { }

	private void 世丙不丞上丝丄丙与() { }

	private string 世丛且丐丟丙丟专丝() { }

	[CompilerGenerated]
	private bool 丘丒万丟下丟丞万下(与一丟丈丒丏丛丕丐 丝丐丞七丏上丈万三) { }

	private void 丘丗丑丆下与上丘丘() { }

	private void 丘丛世丗丒业丌丕丘() { }

	private GameObject 丙丌丁丐世丘上业丐() { }

	private static void 业丕万上世丂丂丐丁(UIScrollView 下丒上丐且丄丂丝丘, UIScrollBar 丄丟丆且丟丅不业一, float 丈丁不七下丛丅一一, float 丄丘一丄丗丑且三丄) { }

	private void 业东丟世丄丝丐丝丁(丅上丙丂世丌丈丝七 丕丂丌上丕不专丆丐) { }

	private void 东不丑一一业丑丞三(List<TemplateEventPremiumOfferView> 万一丛丄丟下丐世丏) { }

	private static void 丞与三三丘丌丈丒一(UIPanel 七三丐不丕丙丏丆丆) { }

	private static void 丟丘丂一丛丛东万专(List<GameObject> 上丟丝丐世世丘丛且, int 三世且上世丌丂丏万) { }

}
