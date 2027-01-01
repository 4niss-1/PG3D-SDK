namespace PGCompany.GameModeHub;

internal sealed class GMHMapSelector : SelectableButtonController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<且丆与七丂丑专丅万> <>9__19_4; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 且丆世丑丞丝丏丁丑(且丆与七丂丑专丅万 m) { }

	}

	[CompilerGenerated]
	private sealed class 丐丁且世与丘世丈丂
	{
		public int mapIndex; //Field offset: 0x10

		public 丐丁且世与丘世丈丂() { }

		internal bool 丟七丘且丌下丘丆下(GMHMapTab x) { }

	}

	[CompilerGenerated]
	private sealed class 丘丕万丟丞丁三丁下
	{
		public 且丆与七丂丑专丅万 mapToSelect; //Field offset: 0x10
		public 丄丟丗上丐丞三丌丄 mode; //Field offset: 0x18

		public 丘丕万丟丞丁三丁下() { }

		internal bool 丅下丁一不世专丞丏(GMHMapTab x) { }

		internal bool 丙丅丌丆世世丘七业(GMHMapTab x) { }

		internal bool 丝丌七万三丛丛丕丆(GMHMapTab x) { }

		internal bool 丝专丞东丛专丘丕七(GMHMapTab x) { }

	}

	internal Action 丏下丝丗东丝与丑丘; //Field offset: 0x68
	internal Action<丑与丁丅丌与丟七丑> 丁丌三业与丗丘丆业; //Field offset: 0x70
	[SerializeField]
	private MiniPoolMonoBehaviour tabsPool; //Field offset: 0x78
	[SerializeField]
	private ScrollViewHelper scrollHelper; //Field offset: 0x80
	[SerializeField]
	private ScrollViewHelper scrollHelper2; //Field offset: 0x88
	[SerializeField]
	private UIWidget container; //Field offset: 0x90
	[SerializeField]
	private GridScrollHelper gridScrollHelper; //Field offset: 0x98
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0xA0
	[SerializeField]
	private GMHModeView selectedModeView; //Field offset: 0xA8
	[SerializeField]
	private int defaultMapViewWidth; //Field offset: 0xB0
	[SerializeField]
	private Transform mapViewsContainer; //Field offset: 0xB8
	private List<GMHMapTab> 丄丐丟且三丂丕丈上; //Field offset: 0xC0
	private List<且丆与七丂丑专丅万> 丘丞丞丐万丒丘丁丝; //Field offset: 0xC8
	private 丄丟丗上丐丞三丌丄 业七与三丗东专丝丂; //Field offset: 0xD0
	private IDisposable 东下丁丞万丁丒七一; //Field offset: 0xD8
	[SerializeField]
	private float offset; //Field offset: 0xE0
	[SerializeField]
	private ScrollHelper scrollHelperIvan; //Field offset: 0xE8
	[SerializeField]
	private Transform rightPoint; //Field offset: 0xF0
	[SerializeField]
	private Transform lefttPoint; //Field offset: 0xF8

	internal 且丆与七丂丑专丅万 丆且丂与丞与丗丛专
	{
		 get { } //Length: 169
	}

	public GMHMapSelector() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void ScrollToSelected(Transform 丈专丂丙丒三丐丒丛) { }

	public void SelectMap(int 三丙丘不丁丑三丞丛) { }

	private void Update() { }

	internal void 七东七下丝丟丅万丂() { }

	internal void 丅丞与业世七丂万丂(丄丟丗上丐丞三丌丄 万上专东丝上下丐丆, 且丆与七丂丑专丅万 丌丐丌丌万一丐丕丌) { }

	internal void 丆业丆丛且丄东丛丑() { }

	internal 且丆与七丂丑专丅万 丗世丞业丌丆下三下() { }

	private void 丘丒下丛丌丂丂丂丘() { }

	internal void 东丏一丟丂丟与丐丂() { }

	private void 丟丛业丟丝七丞丕丞() { }

}
