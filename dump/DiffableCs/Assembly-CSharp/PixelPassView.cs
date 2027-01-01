//Type is in global namespace

internal sealed class PixelPassView : PGBehaviour
{
	internal class ViewSettings
	{
		[SerializeField]
		internal 丁下丙下丏丒丏丑丗 aspectRatio; //Field offset: 0x10
		[SerializeField]
		internal float pagesScrollScale; //Field offset: 0x14
		[SerializeField]
		internal int mainViewHeight; //Field offset: 0x18
		[SerializeField]
		internal int buttonsPosition; //Field offset: 0x1C

		public ViewSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丂丅丞七丕丌丂且一
	{
		public 丙丏与丌丆丈丑丞专 level; //Field offset: 0x10

		public 丂丅丞七丕丌丂且一() { }

		internal bool 不丑丑且丛丈且丅丙(东七业丆丞万七丛上 x) { }

	}

	[CompilerGenerated]
	private sealed class 下丒丒三丐万上与七
	{
		public 丘丈丄丆丛丑世丏丟 viewParams; //Field offset: 0x10

		public 下丒丒三丐万上与七() { }

		internal bool 与不万与丁丐东丑不(丅万丟丂丆丙且一丂 itemParams) { }

	}

	private static PixelPassView 丙丞三东丐丈下丛丝; //Field offset: 0x0
	private 下丙丝丁东丆世丑丆 丏丄丁丈丑丂丕丅丘; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丘上丝丞丗丕丕一丛; //Field offset: 0x58
	[SerializeField]
	private GameObject dev; //Field offset: 0x60
	[SerializeField]
	internal PixelPassRewardsLineView rewardsLineView; //Field offset: 0x68
	[SerializeField]
	private PixelPassTaskListView taskListView; //Field offset: 0x70
	[SerializeField]
	private PixelPassElitTasksList elitTaskListView; //Field offset: 0x78
	[SerializeField]
	private PixelPassEliteTaskGiveRewardView eliteTaskGiveRewardView; //Field offset: 0x80
	[SerializeField]
	private bool alwaysCloseBannerOnBack; //Field offset: 0x88
	[SerializeField]
	private PixelPassMigrationBanner migrationBanner; //Field offset: 0x90
	[SerializeField]
	private PixelPassBuyPremium buyPremiumView; //Field offset: 0x98
	[SerializeField]
	private PixelPassBuyPremiumBanner buyPremiumBanner; //Field offset: 0xA0
	[SerializeField]
	private PixelPassSeasonEnd seasonEnd; //Field offset: 0xA8
	[SerializeField]
	private TimerUI timerUI; //Field offset: 0xB0
	[SerializeField]
	private GameObject mainHolder; //Field offset: 0xB8
	[SerializeField]
	private GameObject characterHolder; //Field offset: 0xC0
	[SerializeField]
	private StoreCharacterHelper character; //Field offset: 0xC8
	[SerializeField]
	private List<GameObject> enableIfPremium; //Field offset: 0xD0
	[SerializeField]
	private List<GameObject> enableIfNotPremium; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> enableIfUpgradeSeason; //Field offset: 0xE0
	[SerializeField]
	private List<GameObject> enableIfNotUpgradeSeason; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> setUILayer; //Field offset: 0xF0
	[SerializeField]
	private List<GameObject> setRocketLayer; //Field offset: 0xF8
	[SerializeField]
	private GuiApplyersGroup applyersGroup; //Field offset: 0x100
	[SerializeField]
	private BankBannersHolder bannersHolder; //Field offset: 0x108
	[SerializeField]
	private GameObject upgradePixelPassAnimation; //Field offset: 0x110
	[SerializeField]
	private float upgradePixelPassAnimationDuration; //Field offset: 0x118
	private 东丒丗三丒丈下一专 不丁丌丝上与丅世一; //Field offset: 0x120
	internal 丘丈丄丆丛丑世丏丟 专丗业丙三丏丄不丝; //Field offset: 0x128
	private bool 万丟与丌丒丞丘东一; //Field offset: 0x130
	private IDisposable 丏上七万与丒丄丂丌; //Field offset: 0x138
	private PresentationView 丈万丈世丁上丌专丑; //Field offset: 0x140
	[SerializeField]
	private GameObject _mainContainer; //Field offset: 0x148
	[SerializeField]
	private GameObject _presentationContainer; //Field offset: 0x150
	[SerializeField]
	private GameObject precentationButton; //Field offset: 0x158
	private 丛丙东丆丙丄丄丝丐 三丌下上不下丆与丞; //Field offset: 0x160

	internal event Action 丘上丝丞丗丕丕一丛
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	private 下丙丝丁东丆世丑丆 丄丐丌与且丟丛丟丆
	{
		 get { } //Length: 186
	}

	internal bool 丅下三业丒丄世上丁
	{
		 get { } //Length: 186
	}

	internal 东丒丗三丒丈下一专 丅专一丌丈东三丁一
	{
		 get { } //Length: 8
	}

	internal static 丆丘七七丟丐丐丘丈 业一丌丕丗一万东东
	{
		 get { } //Length: 233
	}

	internal static PixelPassView 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 54
	}

	public PixelPassView() { }

	public void DEV_CollecrRewards() { }

	public void DEV_ShowSeasonEnd() { }

	public void EnablePresentation() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ShowBuyPremium() { }

	public void U_Back() { }

	public void U_GoToMainStore() { }

	public void U_GoToTicketsBank() { }

	public void U_Quit() { }

	public void U_ShowEliteTaskList() { }

	public void U_ShowRewardList() { }

	public void U_ShowTaskList() { }

	private void 丁不丂下三丙丌丈世() { }

	private void 丁与不丌丞东丆丅丏(万丒丏丅丟丆丌万丘 与东丆丄不七丈丙丝) { }

	private 下丙丝丁东丆世丑丆 丂丑专一与丁且丛七() { }

	private bool 丄丅与丁且丝丁世上() { }

	private void 丅七丁丏世丆丅丛丕(丘丈丄丆丛丑世丏丟 丂丌丟丆上七东三丙 = null) { }

	private void 丅世东丏专万丒丟丐() { }

	private void 丅业丟一专丝丌专丙() { }

	internal void 丅丞与业世七丂万丂(东丒丗三丒丈下一专 丐丁七丒下丅万丐丆 = null, 丘丈丄丆丛丑世丏丟 丂丌丟丆上七东三丙 = null) { }

	private void 万七下丂丌丂丗丛上() { }

	[CompilerGenerated]
	internal void 三世三专丆丂丌不与(Action 丁丗世下七丒丑丏丒) { }

	internal void 下丌丐丅与丑与丅丒() { }

	internal void 丌一丘业万三丒丕上(string 下丛一世丛不七世丙) { }

	private void 丌万丑丑世丛丘丝东() { }

	[CompilerGenerated]
	internal void 与丘东下丒丗丘下丈(Action 丁丗世下七丒丑丏丒) { }

	private void 与丝丏丘三上一上一() { }

	internal static PixelPassView 与丟丏丏丌丛丟专丝() { }

	private void 丐丕丗丕万下丟丅丘() { }

	internal void 丑丐丂业丘七不丕丝() { }

	internal static 丆丘七七丟丐丐丘丈 丑丝丂丘丆三不业世() { }

	private void 丒丂丝丛丂不不丘丂() { }

	private void 丒丕丛丗丁专三业丑(丘丈丄丆丛丑世丏丟 丂丌丟丆上七东三丙 = null) { }

	internal bool 专丏丗丗丄三丒丁与() { }

	private void 丗三丛业丐世东丁丁() { }

	private void 丕丑一丒不上丛丛一() { }

	internal 东丒丗三丒丈下一专 世丕丒丁丁下且丝丁() { }

	private void 丙丘万一上丌丈丘丆() { }

	private void 业一丂东丝丂丄不丝(专丁三丆丛业业丕专 丅丟上下与丐丝与下) { }

	private void 丛业丗且丂上东丌丙() { }

	private void 丝东丏丑丝一丅上丆() { }

	internal bool 丞业丏丒丑丁与三丗() { }

	[CompilerGenerated]
	private void 丞丞丗东丒万丕一丞() { }

	internal void 丟丛丄世上丈丕世且(PixelPassLevelView 丕丒丗丏一三丏丐丆) { }

}
