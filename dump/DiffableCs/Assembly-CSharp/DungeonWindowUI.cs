//Type is in global namespace

public class DungeonWindowUI : MonoBehaviour
{
	internal struct 丏丅东上上丄东丝丆
	{
		public 与丅丌丒东丆丂丏丂 世丝丛丒与上业丂丑; //Field offset: 0x0
		public ModuleType 丟丆丆丐丝丙万丑且; //Field offset: 0x4

		public 丏丅东上上丄东丝丆(与丅丌丒东丆丂丏丂 世丝丛丒与上业丂丑, ModuleType 丟丆丆丐丝丙万丑且) { }

	}

	internal struct 丗丙丈丒业三一丆丒
	{
		public int 丐专万下一不丘不七; //Field offset: 0x0
		public 丏丅东上上丄东丝丆[] 世下丁丄丘丝丑业丕; //Field offset: 0x8
		public 丏丅东上上丄东丝丆[] 丆丌丏万丗上上丟上; //Field offset: 0x10
		public int 业专丅丟专下三且与; //Field offset: 0x18
		public int 丛下丅且上丞与业丐; //Field offset: 0x1C
		public int 下七丐下丆丞丄东不; //Field offset: 0x20
		public int 丁世专丙东丆世丂丘; //Field offset: 0x24
		public int 丈三丙丕丅丒丑丞丘; //Field offset: 0x28
		public int 丟丆丛丞丁丁丐丁东; //Field offset: 0x2C
		public string 丂丘三丁不丆丛丈业; //Field offset: 0x30
		public string 万三上丈下丛丅丕且; //Field offset: 0x38

		public 丗丙丈丒业三一丆丒(int 丐专万下一不丘不七, 丏丅东上上丄东丝丆[] 世下丁丄丘丝丑业丕, 丏丅东上上丄东丝丆[] 丆丌丏万丗上上丟上, string 丂丘三丁不丆丛丈业, string 万三上丈下丛丅丕且, int 业专丅丟专下三且与, int 丛下丅且上丞与业丐, int 下七丐下丆丞丄东不, int 丁世专丙东丆世丂丘, int 丈三丙丕丅丒丑丞丘, int 丟丆丛丞丁丁丐丁东) { }

		internal bool 丁丝下丐七与万丘丒(int 丟丁丆丗丆丂丆与丐, 与丅丌丒东丆丂丏丂 世丝丛丒与上业丂丑) { }

		internal int 丁丝丟业专三丘丅丅(与丅丌丒东丆丂丏丂 世丝丛丒与上业丂丑) { }

		private bool 丈丅专丑与且东丌丌(Int32[] 下丁丟丁丝丌丛七七, 与丅丌丒东丆丂丏丂 世丝丛丒与上业丂丑, 丏丅东上上丄东丝丆[] 且丆一与丟丄丞丟与) { }

		public int 三世丛七东丆丝不丕(与丅丌丒东丆丂丏丂 世丝丛丒与上业丂丑) { }

		internal bool 丝丂上丈丙世上万丈(Int32[] 下丁丟丁丝丌丛七七, 与丅丌丒东丆丂丏丂 世丝丛丒与上业丂丑) { }

	}

	[CompilerGenerated]
	private sealed class 丕丏丐东专丙东丁世
	{
		public Nullable<丁丆下丌三业不与丘> chestType; //Field offset: 0x10

		public 丕丏丐东专丙东丁世() { }

		internal bool 丛七丂丒专丈上业东(ModuleChestData x) { }

	}

	public static Dictionary<Int32, 丗丙丈丒业三一丆丒> dungeonsInfo; //Field offset: 0x0
	public static Dictionary<Int32, ModuleType[]> dungeonsCheckModulesParams; //Field offset: 0x8
	public static String[] mobModuleTypeLocalizations; //Field offset: 0x10
	private static Int32[] 世下业上专丞丆丌丗; //Field offset: 0x18
	public Texture[] mobModuleTypeIcons; //Field offset: 0x20
	public ButtonHandler backBtn; //Field offset: 0x28
	public GameObject easyLock; //Field offset: 0x30
	public GameObject mediumLock; //Field offset: 0x38
	public GameObject hardLock; //Field offset: 0x40
	public GameObject easyToggleLabel; //Field offset: 0x48
	public GameObject mediumToggleLabel; //Field offset: 0x50
	public GameObject hardToggleLabel; //Field offset: 0x58
	public UILabel easyLockLevel; //Field offset: 0x60
	public UILabel mediumLockLevel; //Field offset: 0x68
	public UILabel hardLockLevel; //Field offset: 0x70
	public UIButton easyToggleBtn; //Field offset: 0x78
	public UIButton mediumToggleBtn; //Field offset: 0x80
	public UIButton hardToggleBtn; //Field offset: 0x88
	public UIToggle easyToggle; //Field offset: 0x90
	public UIToggle mediumToggle; //Field offset: 0x98
	public UIToggle hardToggle; //Field offset: 0xA0
	public GameObject easyToggledObj; //Field offset: 0xA8
	public GameObject mediumToggledObj; //Field offset: 0xB0
	public GameObject hardToggledObj; //Field offset: 0xB8
	public GameObject goBattleObj; //Field offset: 0xC0
	public GameObject goBattleDisabledObj; //Field offset: 0xC8
	public UITable monsterTypeTable; //Field offset: 0xD0
	public UITexture[] monsterTypes; //Field offset: 0xD8
	public UILabel[] monsterTypesLevels; //Field offset: 0xE0
	public UITexture[] bossTypes; //Field offset: 0xE8
	public UILabel[] bossTypesLevels; //Field offset: 0xF0
	public UITexture dungeonIcon; //Field offset: 0xF8
	public UILabel[] headerLabel; //Field offset: 0x100
	public UILabel descLabel; //Field offset: 0x108
	public DungeonWindowRewardItem[] rewardItems; //Field offset: 0x110
	public DungeonWindowRewardItem[] specRewardItems; //Field offset: 0x118
	public UIGrid rewardGrid; //Field offset: 0x120
	public UIGrid specRewardGrid; //Field offset: 0x128
	private 与丅丌丒东丆丂丏丂 三专丂三丒世丗且专; //Field offset: 0x130
	private bool 世丘丄七丄丂下丈丆; //Field offset: 0x134
	private bool 不丟丕丁东东上三丄; //Field offset: 0x135
	private int 丐专万下一不丘不七; //Field offset: 0x138
	internal bool 丅丒丙丌业万丙专丝; //Field offset: 0x13C
	public bool squadInstance; //Field offset: 0x13D

	private static DungeonWindowUI() { }

	public DungeonWindowUI() { }

	private void Awake() { }

	public void HandleGoBtnClick() { }

	private void LateUpdate() { }

	public void OnHardSelectionValueChanged() { }

	public void SetDifficulty(与丅丌丒东丆丂丏丂 世丝丛丒与上业丂丑) { }

	internal void 丅丙业专丌丕东与与(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 万下下丏丝丟不丕三() { }

	internal void 丐三丆丅上世丆丑丛(int 丐专万下一不丘不七, Texture 不世丝下丞丐且不丑) { }

	internal void 丐三丆丅上世丆丑丛(三丙丐万丁丅且丌丄 丛丏丏丞丈丛下丗丁) { }

	internal void 丐三丆丅上世丆丑丛(MapPreviewController 丛丏丏丞丈丛下丗丁) { }

	private void 丐丝且丁下丏专丕丝() { }

	private void 且丛丅一丛万东丄世() { }

	private void 丘丂丌丕丛丐丒丙不() { }

	internal static Int32[] 丘不七丁下丐丅一与() { }

	internal static 一丟丙与丝丛不丈且 东丙丟丈丟丄丗丑丟(与丅丌丒东丆丂丏丂 世丝丛丒与上业丂丑) { }

	internal bool 丝丂上丈丙世上万丈(丗丙丈丒业三一丆丒 丏丟丈不下一丏三丘) { }

}
