namespace PGCompany.GameModeHub;

internal sealed class GMHMapSelector : SelectableButtonController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<三丙丐万丁丅且丌丄> <>9__19_4; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丕丒一世丌不不世专(三丙丐万丁丅且丌丄 m) { }

	}

	[CompilerGenerated]
	private sealed class 丈丏丏丐东丝七丄丄
	{
		public 三丙丐万丁丅且丌丄 mapToSelect; //Field offset: 0x10
		public 下丝丙丒丕与丈三丘 mode; //Field offset: 0x18

		public 丈丏丏丐东丝七丄丄() { }

		internal bool 丅丒丆丟丝丗丐丅丈(GMHMapTab x) { }

		internal bool 且丌且丈且丗丒丅东(GMHMapTab x) { }

		internal bool 丛丅东丟丙丕丅且丄(GMHMapTab x) { }

		internal bool 丟专业业丏不三丙七(GMHMapTab x) { }

	}

	[CompilerGenerated]
	private sealed class 丘七丂东下丄下丟丒
	{
		public int mapIndex; //Field offset: 0x10

		public 丘七丂东下丄下丟丒() { }

		internal bool 业丆与下丟东丝丑且(GMHMapTab x) { }

	}

	internal Action 丟丐与丑不丕业一上; //Field offset: 0x68
	internal Action<不世业丑不丂与不丈> 且丝万丐丂丂专丞世; //Field offset: 0x70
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
	private List<GMHMapTab> 三一下丘丙丞丏丒三; //Field offset: 0xC0
	private List<三丙丐万丁丅且丌丄> 七下丌丞丂万丆丆丐; //Field offset: 0xC8
	private 下丝丙丒丕与丈三丘 丒丌丐丞七丛丌丈七; //Field offset: 0xD0
	private IDisposable 不丟上下丄丛丝专丆; //Field offset: 0xD8
	[SerializeField]
	private float offset; //Field offset: 0xE0
	[SerializeField]
	private ScrollHelper scrollHelperIvan; //Field offset: 0xE8
	[SerializeField]
	private Transform rightPoint; //Field offset: 0xF0
	[SerializeField]
	private Transform lefttPoint; //Field offset: 0xF8

	internal 三丙丐万丁丅且丌丄 丐不下与东三世丝且
	{
		internal get { } //Length: 169
	}

	public GMHMapSelector() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void ScrollToSelected(Transform 丟丗丏下丗丘丌下丝) { }

	public void SelectMap(int 丏丟丅丝丙东三不丌) { }

	private void Update() { }

	private void 下东丅丗万万世世丙() { }

	internal void 丌不丁丏丂丟不丌下() { }

	internal void 且丕丐且不三东与丏() { }

	internal void 丕丈丁且三丌专且丗() { }

	internal void 丘丅业丅不丑丟丗丟(下丝丙丒丕与丈三丘 东世丌东丈丟丝万东, 三丙丐万丁丅且丌丄 下与丅下不丝三丘不) { }

	internal 三丙丐万丁丅且丌丄 东丅业丄丟丙丏世丞() { }

	private void 丟下与丞丟丙丏丙丞() { }

}
