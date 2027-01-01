//Type is in global namespace

internal sealed class PixelPassRewardsLineView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EndlessScrollCellDynamic, bool> <>9__34_0; //Field offset: 0x8
		public static Func<丙丏与丌丆丈丑丞专, bool> <>9__36_0; //Field offset: 0x10
		public static Predicate<丅万丟丂丆丙且一丂> <>9__44_0; //Field offset: 0x18
		public static Predicate<丅万丟丂丆丙且一丂> <>9__45_0; //Field offset: 0x20
		public static Func<丅万丟丂丆丙且一丂, bool> <>9__45_1; //Field offset: 0x28
		public static Func<丙丏与丌丆丈丑丞专, bool> <>9__54_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 丆丆丈上且一丗丄丁(丅万丟丂丆丙且一丂 x) { }

		internal bool 丆丞丒丌万三丏丐上(EndlessScrollCellDynamic cell) { }

		internal bool 三丘丗且万丆丗丒业(丙丏与丌丆丈丑丞专 x) { }

		internal bool 丗丌上丅丈下丝丆丙(丅万丟丂丆丙且一丂 x) { }

		internal bool 丙业丒与丅丛丛丛丄(丙丏与丌丆丈丑丞专 x) { }

		internal bool 丛丂丒丟万丅丌世丈(丅万丟丂丆丙且一丂 x) { }

	}

	[CompilerGenerated]
	private sealed class 七七业丄丈三丄丗七
	{
		public int pageIndex; //Field offset: 0x10
		public Predicate<丙丏与丌丆丈丑丞专> <>9__2; //Field offset: 0x18

		public 七七业丄丈三丄丗七() { }

		internal bool 一丐与丞丌丟丞丌丕(东七业丆丞万七丛上 x) { }

		internal bool 万东与丒专业上丝丛(丙丏与丌丆丈丑丞专 y) { }

	}

	[CompilerGenerated]
	private sealed class 三丏丑世丂丅业与专
	{
		public int pageIndex; //Field offset: 0x10
		public Predicate<丙丏与丌丆丈丑丞专> <>9__1; //Field offset: 0x18

		public 三丏丑世丂丅业与专() { }

		internal bool 丄万三丕与与万七业(丙丏与丌丆丈丑丞专 y) { }

		internal bool 不丆丐丆丞丏丈丂三(东七业丆丞万七丛上 x) { }

	}

	[SerializeField]
	private EndlessScrollDynamic _pageScroll; //Field offset: 0x50
	[SerializeField]
	private PixelPassPageDotsList dotsList; //Field offset: 0x58
	[SerializeField]
	internal NewCenterOnChild centerOnPage; //Field offset: 0x60
	[SerializeField]
	private Transform pagesScrollHolder; //Field offset: 0x68
	[SerializeField]
	private GameObject nextPageButton; //Field offset: 0x70
	[SerializeField]
	private GameObject nextPageButtonColor; //Field offset: 0x78
	[SerializeField]
	private GameObject prevPageButton; //Field offset: 0x80
	[SerializeField]
	private GameObject prevPageButtonColor; //Field offset: 0x88
	[SerializeField]
	private PixelPassBuyLevelView buyLevelPanel; //Field offset: 0x90
	[SerializeField]
	private StoreCharacterHelper character; //Field offset: 0x98
	[SerializeField]
	private List<ViewSettings> scaleSettings; //Field offset: 0xA0
	[SerializeField]
	private UIWidget mainViewWidget; //Field offset: 0xA8
	[SerializeField]
	private List<UIRect> widgetsToUpdate; //Field offset: 0xB0
	[SerializeField]
	private List<GameObject> enableIfPremium; //Field offset: 0xB8
	[SerializeField]
	private List<GameObject> enableIfNOtPremium; //Field offset: 0xC0
	[SerializeField]
	private GameObject nextVeryCoolRewardButton; //Field offset: 0xC8
	[SerializeField]
	private InventoryItemView nextVeryCoolRewardIcon; //Field offset: 0xD0
	private List<丅万丟丂丆丙且一丂> 丞丈丕不丂七丙丁业; //Field offset: 0xD8
	private 东丒丗三丒丈下一专 不丁丌丝上与丅世一; //Field offset: 0xE0
	[CompilerGenerated]
	private Action 丞与不与丐丒丟丂丘; //Field offset: 0xE8
	private 丘丌丝下丅丘丌丗丙 丞七不丝万丈丗丕丂; //Field offset: 0xF0
	private int 丗东丙丟丄世丑不丂; //Field offset: 0xF8

	internal event Action 丞与不与丐丒丟丂丘
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal 东丒丗三丒丈下一专 丅专一丌丈东三丁一
	{
		 get { } //Length: 8
	}

	private 丘丌丝下丅丘丌丗丙 万东丈丆专上不不七
	{
		 get { } //Length: 273
	}

	internal int 东一七丒不丕丏丟丝
	{
		 get { } //Length: 7
	}

	public PixelPassRewardsLineView() { }

	private void Awake() { }

	public void OnBack() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GoToNextValuableReward() { }

	public void U_NextPagePressed() { }

	public void U_PrevPagePressed() { }

	private void 一丗丟丕丁丙专丆不() { }

	private void 丅丆丐三丙丒丙万世() { }

	internal void 丅丞与业世七丂万丂(东丒丗三丒丈下一专 丐丁七丒下丅万丐丆, int 专丒丑丕丒丈不丏丑, 丘丈丄丆丛丑世丏丟 丂丌丟丆上七东三丙 = null) { }

	internal void 丆一专丝丒丗丄世一() { }

	private void 万与万丌上专丙且丝(int 丒丐丑万丝丗七丕丑) { }

	private void 万东丒业丛丄上丏丞(万丒丏丅丟丆丌万丘 与东丆丄不七丈丙丝) { }

	private void 三三东七丏万丈七不() { }

	private void 下七丂丏万丐丛与丈(ViewSettings 丙丈三丘丄与丙丁东) { }

	private 丘丌丝下丅丘丌丗丙 丌丟不不丆万丄丑丄() { }

	[CompilerGenerated]
	internal void 不丁丙丕丝丒丝丘丆(Action 丁丗世下七丒丑丏丒) { }

	private void 丏下业丐一上世下丘(EndlessScrollCellDynamic 世丘丂且丄丗一七世) { }

	internal void 且且丏丝丕七七丈丟() { }

	internal void 丕丞丕丌丌丌丝万丝(int 丘丄丏丒丅丞丕丁世) { }

	internal 东丒丗三丒丈下一专 世丕丒丁丁下且丝丁() { }

	internal int 丘丆丁丄世且专丌丑() { }

	internal void 丘丏业东丟七丅七世(东丒丗三丒丈下一专 丐丁七丒下丅万丐丆, int 专丒丑丕丒丈不丏丑 = -1) { }

	private void 丘丞丄业丈丅丝下东() { }

	internal void 业三丟丘丝下上丏丐(东丒丗三丒丈下一专 丐丁七丒下丅万丐丆) { }

	private void 丛丙上丅业世丑与丕() { }

	private void 丝丆丕丟丁万与丄东() { }

	[CompilerGenerated]
	internal void 丝业上丐七丐丘丆丂(Action 丁丗世下七丒丑丏丒) { }

	private static List<丅万丟丂丆丙且一丂> 丟三丗业丑丌东一丕(List<丅万丟丂丆丙且一丂> 世丌丆一丝丂丗上丌) { }

}
