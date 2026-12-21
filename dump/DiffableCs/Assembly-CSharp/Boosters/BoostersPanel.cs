namespace Boosters;

internal sealed class BoostersPanel : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丏丁专且丗丟三丆三, Int32> <>9__19_0; //Field offset: 0x8
		public static Func<Int32, String> <>9__27_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string 不丂丕丐世丆丗专丅(int seconds) { }

		internal int 丏业丆丘上不一丆一(丏丁专且丗丟三丆三 x) { }

	}

	[SerializeField]
	private UILabel _activateLabel; //Field offset: 0x50
	[CompilerGenerated]
	private Action<Int32> 与下丑不丗丝丞丝丝; //Field offset: 0x58
	[SerializeField]
	private BoosterCell _boosterCellPrefab; //Field offset: 0x60
	[SerializeField]
	private GameModeCell _gameModeCellPrefab; //Field offset: 0x68
	[SerializeField]
	private WidgetLayout _boosterWidgetLayout; //Field offset: 0x70
	[SerializeField]
	private WidgetLayout _gameModeWidgetLayout; //Field offset: 0x78
	[SerializeField]
	private GameObject _enableServerTimeContainer; //Field offset: 0x80
	[SerializeField]
	private GameObject _disableServerTimeContainer; //Field offset: 0x88
	private List<BoosterCell> 不丗丐丌世东丘丛丁; //Field offset: 0x90
	private List<GameModeCell> 丁世丒丒丗丄丙且三; //Field offset: 0x98
	private BoosterCell 七七丛丄丞丘丘上世; //Field offset: 0xA0
	private Func<Int32, String> 专丌万业丂丂丐专丕; //Field offset: 0xA8
	private List<丏丁专且丗丟三丆三> 丒丐七下丑丁丕丘丅; //Field offset: 0xB0

	internal event Action<Int32> 与下丑不丗丝丞丝丝
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public BoostersPanel() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_ActivateBooster() { }

	[CompilerGenerated]
	internal void 丅丘丒丟丂丅丄丘三(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	private void 与丟七丝上丅下丄与() { }

	internal void 且下一丙丝上上丞业(List<丅丐不丈丐下丒丝丈> 丐丒三不一丅丗丈业) { }

	private void 丕一丁一三七丟丐东(List<丅丐不丈丐下丒丝丈> 世丟丞丝三丝丗丁丆) { }

	private void 丕一丁一三七丟丐东(List<丏丁专且丗丟三丆三> 世丟丞丝三丝丗丁丆) { }

	private void 丘丅业丅不丑丟丗丟() { }

	internal void 丘丅业丅不丑丟丗丟(List<丏丁专且丗丟三丆三> 世丟丞丝三丝丗丁丆) { }

	private void 业丌丐丗不丟东丌丙(BoosterCell 业丁丈东业丐丏与东) { }

	[CompilerGenerated]
	internal void 东丘专丄一专丐与专(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

}
