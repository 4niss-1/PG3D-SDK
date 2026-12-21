//Type is in global namespace

internal sealed class PixelPassView : PGBehaviour
{
	public class ViewSettings
	{
		[SerializeField]
		internal 东丐丐世丅上丐丒丌 aspectRatio; //Field offset: 0x10
		[SerializeField]
		internal float pagesScrollScale; //Field offset: 0x14
		[SerializeField]
		internal int mainViewHeight; //Field offset: 0x18
		[SerializeField]
		internal int buttonsPosition; //Field offset: 0x1C

		public ViewSettings() { }

	}

	[CompilerGenerated]
	private sealed class 七丙丙丕上专下丛不
	{
		public 丒丝丂丁不丙万且丝 level; //Field offset: 0x10

		public 七丙丙丕上专下丛不() { }

		internal bool 丏丘丐丏丕丆丄世且(世三丞与丈不业七丗 x) { }

	}

	[CompilerGenerated]
	private sealed class 上丟上七丌七丗丆丌
	{
		public 丂丂与丅丗下丏丂一 viewParams; //Field offset: 0x10

		public 上丟上七丌七丗丆丌() { }

		internal bool 丟七专丈丕与丁丑丑(七丗丛丁丗与三不万 itemParams) { }

	}

	private static PixelPassView 丏世丑丌且丂业丒世; //Field offset: 0x0
	private 丟丟丑七丙与三丟一 丂丂与丞丁丌丝丄丞; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丐下且丂世丛丘且专; //Field offset: 0x58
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
	private 三丝七专业七七丛丆 丟万丘业下下丂丑丘; //Field offset: 0x120
	internal 丂丂与丅丗下丏丂一 丁东下与丘万丒业丕; //Field offset: 0x128
	private bool 丝不丌丞业业专丂万; //Field offset: 0x130
	private IDisposable 丗万丗丝与丁丗丄丗; //Field offset: 0x138
	private PresentationView 且丝丝丒东丙丕丞丆; //Field offset: 0x140
	[SerializeField]
	private GameObject _mainContainer; //Field offset: 0x148
	[SerializeField]
	private GameObject _presentationContainer; //Field offset: 0x150
	[SerializeField]
	private GameObject precentationButton; //Field offset: 0x158
	private 万丈三丝丞丄丅丝丗 上丒与东丆七丗丂东; //Field offset: 0x160

	internal event Action 丐下且丂世丛丘且专
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static PixelPassView 下专专丆丞下东丂万
	{
		internal get { } //Length: 54
	}

	internal bool 丙一专万东与丞七下
	{
		internal get { } //Length: 186
	}

	internal static 丐丟不丘丘丐一丗丗 业万与丏丘丆丆丁下
	{
		internal get { } //Length: 233
	}

	internal 三丝七专业七七丛丆 丛丐专丝丕东一且万
	{
		internal get { } //Length: 8
	}

	private 丟丟丑七丙与三丟一 东三丆丛丘一三丝丒
	{
		private get { } //Length: 186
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

	internal void 一丞一丈丙丝丟丈丘(PixelPassLevelView 丐三丄七丈丛下丟丏) { }

	[CompilerGenerated]
	internal void 丁与上丒下一丑丗丌(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丁丐上东东丆下丛专() { }

	[CompilerGenerated]
	internal void 丂丄丄且丈丏万万丞(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 丂专世七丏东一丟七() { }

	private void 七丏丗丅丙丅丏丟丆() { }

	[CompilerGenerated]
	private void 七丟丝丙丛下丗丏三() { }

	private void 丄七丂丝万上万丈业(丂上丏与上丟丄丘业 上丘东丕丒丟丄上丁) { }

	private void 丅丘丝丕东丌与丈丞() { }

	private void 丅丙丂业丒与丟丄万() { }

	private void 丅业丁丕与下丝丕丑(下一丅丘丑丟世丙丈 丕丒丝丏丟丙下丒万) { }

	internal 三丝七专业七七丛丆 万一丕丁丛专丘丕丒() { }

	private bool 丈七丈东不上丘丅丙() { }

	private void 三七上丝世三丟丁丄() { }

	private void 上世万业丆丝丝丟上() { }

	private void 丌丂丐上三丙业丝专() { }

	internal bool 丌七丈丗丈与丝上丈() { }

	internal static 丐丟不丘丘丐一丗丗 丌丗丁丘与东丄三上() { }

	internal bool 不一专丈三专一丏一() { }

	private void 丏业专下上专丟丐丂(丂丂与丅丗下丏丂一 丑东专丝与丈丕丛丗 = null) { }

	private void 丑丁世丞丞丘丌下丅() { }

	internal static PixelPassView 专丅丈丅丗七一丕丛() { }

	private void 丗三丟一丝丒且丐丝() { }

	private void 且一丙丒丅不丄丂丅() { }

	private void 丕丆丐丕丘世丒丛下() { }

	internal void 世丝丐丅丄丁丌三丌(string 丛丞七不上丘丒丆上) { }

	internal void 丘丅业丅不丑丟丗丟(三丝七专业七七丛丆 丗丐不丞丗三丞丈丙 = null, 丂丂与丅丗下丏丂一 丑东专丝与丈丕丛丗 = null) { }

	private 丟丟丑七丙与三丟一 丙丕丄丁东丗丈丟丛() { }

	private void 业七丒丕且丘丈业七() { }

	internal void 东丆丟丛丄丝丒丞业() { }

	private void 丝丆丞丈丌不世东丟() { }

	private void 丟丑丏丘不丌丑丛丒(丂丂与丅丗下丏丂一 丑东专丝与丈丕丛丗 = null) { }

}
