//Type is in global namespace

internal sealed class ClanWarV2TaskListView : SelectableButtonController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<不专三下与丟专丗丌, Boolean> <>9__43_0; //Field offset: 0x8
		public static Func<不专三下与丟专丗丌, Boolean> <>9__43_1; //Field offset: 0x10
		public static Func<不专三下与丟专丗丌, Boolean> <>9__43_2; //Field offset: 0x18
		public static Func<不专三下与丟专丗丌, Boolean> <>9__43_3; //Field offset: 0x20
		public static Func<不专三下与丟专丗丌, Boolean> <>9__48_0; //Field offset: 0x28
		public static Func<ClanWarV2TaskView, Boolean> <>9__50_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 丐世丕丗丐丒丅东丕(不专三下与丟专丗丌 x) { }

		internal bool 专丌世丛万丅万业丗(ClanWarV2TaskView x) { }

		internal bool 丕业丞丄丝且丅一丙(不专三下与丟专丗丌 x) { }

		internal bool 丙丙丗丙专丁丂丆丂(不专三下与丟专丗丌 x) { }

		internal bool 业与丅丝一丄业丛丙(不专三下与丟专丗丌 x) { }

		internal bool 业专东不世丘上丘且(不专三下与丟专丗丌 x) { }

	}

	[CompilerGenerated]
	private sealed class 一万丅丙丞三一丐丄
	{
		public SelectableButton button; //Field offset: 0x10

		public 一万丅丙丞三一丐丄() { }

		internal bool 丑丛七世上丟专三丁(ClanWarV2TaskView x) { }

	}

	[CompilerGenerated]
	private sealed class 丂丟丙丈丝丞丅世上
	{
		public 不专三下与丟专丗丌 taskToSelect; //Field offset: 0x10

		public 丂丟丙丈丝丞丅世上() { }

		internal bool 丌丙丕万世下业丝业(ClanWarV2TaskView x) { }

	}

	[CompilerGenerated]
	private sealed class 丘东上丄丘丄丆丞丐
	{
		public int selectedTaskIndex; //Field offset: 0x10

		public 丘东上丄丘丄丆丞丐() { }

		internal bool 七不丝丒与世丆丘丘(不专三下与丟专丗丌 x) { }

	}

	[CompilerGenerated]
	private static Action<ClanWarV2TaskView> 三丗丝丈丌丄东专东; //Field offset: 0x0
	internal static bool 丗丟丕丒万丞丈丞一; //Field offset: 0x8
	[SerializeField]
	private MiniPoolMonoBehaviour personalTaskPool; //Field offset: 0x68
	[SerializeField]
	private MiniPoolMonoBehaviour clanTaskPool; //Field offset: 0x70
	[SerializeField]
	private ScrollViewHelper scrollHelper; //Field offset: 0x78
	[SerializeField]
	private UIWidget divider; //Field offset: 0x80
	[SerializeField]
	private UISprite newHexBar; //Field offset: 0x88
	[SerializeField]
	private UILabel newHexBarLabel; //Field offset: 0x90
	[SerializeField]
	private TimerUI updateTasksTimer; //Field offset: 0x98
	[SerializeField]
	private GameObject collectRewardAnima; //Field offset: 0xA0
	[SerializeField]
	private SimpleTweenePlayer collectRewardAnimaValor; //Field offset: 0xA8
	[SerializeField]
	private SimpleTweenePlayer collectRewardAnimaSilver; //Field offset: 0xB0
	[SerializeField]
	private GameObject buttonsHolder; //Field offset: 0xB8
	[SerializeField]
	private UIToggle randomMapToggle; //Field offset: 0xC0
	[SerializeField]
	private GameObject checkBoxGO; //Field offset: 0xC8
	[SerializeField]
	private GameObject buttonSolo; //Field offset: 0xD0
	[SerializeField]
	private GameObject buttonSquad; //Field offset: 0xD8
	[SerializeField]
	private GameObject noTasksHolder; //Field offset: 0xE0
	[SerializeField]
	private TimerUI noTasksTimer; //Field offset: 0xE8
	[SerializeField]
	private GameObject squadOnlyHolder; //Field offset: 0xF0
	[SerializeField]
	private GameObject battleOnlyHolder; //Field offset: 0xF8
	[SerializeField]
	private GameObject noServerTimeHolder; //Field offset: 0x100
	[SerializeField]
	private RewardParticlesSource particlesSource; //Field offset: 0x108
	[SerializeField]
	private RewardParticlesReceiver particlesReceiver; //Field offset: 0x110
	[SerializeField]
	private Settings particlesSettings; //Field offset: 0x118
	private List<ClanWarV2TaskView> 丆丌上丕世丝丄专一; //Field offset: 0x120
	private List<ClanWarV2TaskView> 三丄专三与丒丌丆上; //Field offset: 0x128
	private List<ClanWarV2TaskView> 丌不七丁丈丄丞且丝; //Field offset: 0x130
	private int 丁上丈世丄与丈丟万; //Field offset: 0x138

	internal static event Action<ClanWarV2TaskView> 三丗丝丈丌丄东专东
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	private ClanWarV2TaskView 业世丙业丁丆丏三丙
	{
		private get { } //Length: 296
	}

	private static ClanWarV2TaskListView() { }

	public ClanWarV2TaskListView() { }

	public void BackFromGameModeHub() { }

	public void BackFromSquad() { }

	public void GoToSquad() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual bool SelectButton(SelectableButton 丝丌丙与一三专丄丕) { }

	public void U_Solo() { }

	public void U_Squad() { }

	private void 丂丙丏一丟东丆三上() { }

	private ClanWarV2TaskView 丅世丕且丄丞业丞下() { }

	private void 丆丙丄丄下一丙丆丕(ClanWarV2TaskView 丈丂丞三且丑一丑丌 = null) { }

	internal void 丆丙丄丄下一丙丆丕(不专三下与丟专丗丌 三丆丅丆三丈下丘丙) { }

	private void 万丈丘丛丕丞与专丘() { }

	private void 丌不丁丏丂丟不丌下() { }

	[CompilerGenerated]
	internal static void 丌丙丙丅丏一且丕业(Action<ClanWarV2TaskView> 丒丂丐丘丂三丅丐丕) { }

	private void 丏丒丐丝丅丌三丞七() { }

	private void 丏丗一丕丈一不丆丘(不专三下与丟专丗丌 丗三丞丑丐业与丄丐) { }

	private void 丏丗一丕丈一不丆丘() { }

	private void 丐三丆丅上世丆丑丛() { }

	private void 丒丝专下专丐丛丛专() { }

	private void 丕丙丟丛且丏丕丏上() { }

	private void 世丂丌东丝业丘业丑() { }

	private void 世且丒世丞丌丟丁丂() { }

	internal void 丘丅业丅不丑丟丗丟(不专三下与丟专丗丌 三丆丅丆三丈下丘丙) { }

	[CompilerGenerated]
	internal static void 丘业七一三丄且丐丞(Action<ClanWarV2TaskView> 丒丂丐丘丂三丅丐丕) { }

	private ClanWarV2TaskView 丙丗上与丄丏上一不(SelectableButton 丑丈丈丂丄丟东丁丄) { }

	private void 丛丆丁丝且丑丑七丌() { }

	private void 丝东下丌丘丄丂专丙(不专三下与丟专丗丌 丗三丞丑丐业与丄丐) { }

}
