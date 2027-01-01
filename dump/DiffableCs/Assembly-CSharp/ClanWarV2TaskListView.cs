//Type is in global namespace

internal sealed class ClanWarV2TaskListView : SelectableButtonController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丞三专三且专丙世东, bool> <>9__43_0; //Field offset: 0x8
		public static Func<丞三专三且专丙世东, bool> <>9__43_1; //Field offset: 0x10
		public static Func<丞三专三且专丙世东, bool> <>9__43_2; //Field offset: 0x18
		public static Func<丞三专三且专丙世东, bool> <>9__43_3; //Field offset: 0x20
		public static Func<丞三专三且专丙世东, bool> <>9__48_0; //Field offset: 0x28
		public static Func<ClanWarV2TaskView, bool> <>9__50_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 上东丘上丄丂丑一上(丞三专三且专丙世东 x) { }

		internal bool 下万丕七三丆丕丁丑(丞三专三且专丙世东 x) { }

		internal bool 下丒丝丑且一丁丄一(ClanWarV2TaskView x) { }

		internal bool 丐世丕丟丙丛丑丈万(丞三专三且专丙世东 x) { }

		internal bool 丝东丆丏丌上一丁丟(丞三专三且专丙世东 x) { }

		internal bool 丟丕丝丌下丒丂丁七(丞三专三且专丙世东 x) { }

	}

	[CompilerGenerated]
	private sealed class 三丄上丄丈世丟丟丝
	{
		public int selectedTaskIndex; //Field offset: 0x10

		public 三丄上丄丈世丟丟丝() { }

		internal bool 丑世丂丒专且丌且丄(丞三专三且专丙世东 x) { }

	}

	[CompilerGenerated]
	private sealed class 丑丑丟丌丈且丕业一
	{
		public SelectableButton button; //Field offset: 0x10

		public 丑丑丟丌丈且丕业一() { }

		internal bool 专不丑丝丂不万丏丄(ClanWarV2TaskView x) { }

	}

	[CompilerGenerated]
	private sealed class 丛丌世不与下三丐丂
	{
		public 丞三专三且专丙世东 taskToSelect; //Field offset: 0x10

		public 丛丌世不与下三丐丂() { }

		internal bool 丒丛丏三下丒丌不万(ClanWarV2TaskView x) { }

	}

	[CompilerGenerated]
	private static Action<ClanWarV2TaskView> 丁丘丅业丙丙丄丘丒; //Field offset: 0x0
	internal static bool 业七专且丝丙专丅丝; //Field offset: 0x8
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
	private List<ClanWarV2TaskView> 与丂丒丞东丆丂丟丛; //Field offset: 0x120
	private List<ClanWarV2TaskView> 丆丏丟专一专丆丏世; //Field offset: 0x128
	private List<ClanWarV2TaskView> 丈业丑丈丐下与丝业; //Field offset: 0x130
	private int 丆丙丙丄丗一上业丒; //Field offset: 0x138

	internal static event Action<ClanWarV2TaskView> 丁丘丅业丙丙丄丘丒
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	private ClanWarV2TaskView 业丛丕专丆丐不丒专
	{
		 get { } //Length: 296
	}

	private static ClanWarV2TaskListView() { }

	public ClanWarV2TaskListView() { }

	public void BackFromGameModeHub() { }

	public void BackFromSquad() { }

	public void GoToSquad() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override bool SelectButton(SelectableButton 丁不丂丘丄丌丈丌丐) { }

	public void U_Solo() { }

	public void U_Squad() { }

	private void 丄丅丑丒丝世下丏丌() { }

	internal void 丅丞与业世七丂万丂(丞三专三且专丙世东 丌上世丕丒丐三与丏) { }

	private void 丆一专丝丒丗丄世一() { }

	private void 丆业丆丛且丄东丛丑() { }

	private void 万与丌一三丂与丞一(丞三专三且专丙世东 世丝丐丌丄三不丌丁) { }

	private void 万与丌一三丂与丞一() { }

	private void 三丙丁丟七丘不世丆() { }

	private void 上丒丁丑上三丂专且() { }

	[CompilerGenerated]
	internal static void 不丂万与丕三丟下丄(Action<ClanWarV2TaskView> 丁丗世下七丒丑丏丒) { }

	private void 丐东丄丅丞专丛一丕() { }

	private void 专上与业丗且丑上丗(丞三专三且专丙世东 世丝丐丌丄三不丌丁) { }

	internal void 丗下一丆七且三丘丅(丞三专三且专丙世东 丌上世丕丒丐三与丏) { }

	private void 丗下一丆七且三丘丅(ClanWarV2TaskView 丌丗专丐丈万世且丗 = null) { }

	private ClanWarV2TaskView 且与丘且专与不七丟() { }

	private void 丕丑丑丐丈丙下丐丅() { }

	[CompilerGenerated]
	internal static void 世下丌专丑丞丙世不(Action<ClanWarV2TaskView> 丁丗世下七丒丑丏丒) { }

	private void 世业丕丈与上丝业丞() { }

	private void 丛丝丐丒丐丑万丌上() { }

	private ClanWarV2TaskView 东丙丟丌丑丞丙三丙(SelectableButton 丟丝丛上丑不丛丒业) { }

	private void 丝丏专丏下下丒丁丆() { }

}
