namespace Boosters;

internal sealed class BoostersPanel : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<三三与丂七丐丝丞丟, int> <>9__19_0; //Field offset: 0x8
		public static Func<int, string> <>9__27_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int 丏丟丐丗丅丕世丝丌(三三与丂七丐丝丞丟 x) { }

		internal string 丘丑万丘一丘万丏七(int seconds) { }

	}

	[SerializeField]
	private UILabel _activateLabel; //Field offset: 0x50
	[CompilerGenerated]
	private Action<int> 丟丄丌与丒丛专丐丞; //Field offset: 0x58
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
	private List<BoosterCell> 丙丕东丏世不不丙业; //Field offset: 0x90
	private List<GameModeCell> 丒丅丂丘丙七丛专丑; //Field offset: 0x98
	private BoosterCell 丆七丌丂丞且丂丄丕; //Field offset: 0xA0
	private Func<int, string> 丗与丙下丗丂丗丟一; //Field offset: 0xA8
	private List<三三与丂七丐丝丞丟> 丙丑丒丝上上三三专; //Field offset: 0xB0

	internal event Action<int> 丟丄丌与丒丛专丐丞
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public BoostersPanel() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_ActivateBooster() { }

	internal void 七丁且不丕七丁上丟(List<三丌业丏专七丘三丕> 丝丌丞丌业丘东世丂) { }

	[CompilerGenerated]
	internal void 七丞三下七专丒丝业(Action<int> 丁丗世下七丒丑丏丒) { }

	private void 丅丞与业世七丂万丂() { }

	internal void 丅丞与业世七丂万丂(List<三三与丂七丐丝丞丟> 丗丄与丛丙丏丂不丆) { }

	private void 下丅七丙丛丐专下丄() { }

	private void 丐三丆丏且丒下东丆(BoosterCell 业世一上丝丘丝丄与) { }

	private void 丗三上上丗丄丛丈丞(List<三丌业丏专七丘三丕> 丗丄与丛丙丏丂不丆) { }

	private void 丗三上上丗丄丛丈丞(List<三三与丂七丐丝丞丟> 丗丄与丛丙丏丂不丆) { }

	[CompilerGenerated]
	internal void 丞丞与丞七业丕丘丘(Action<int> 丁丗世下七丒丑丏丒) { }

}
