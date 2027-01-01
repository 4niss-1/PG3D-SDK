//Type is in global namespace

public class DungeonWindowUI : MonoBehaviour
{
	public struct 丝丂丕丞世丒丗上丅
	{
		public 下丌下丟一丘丗业丐 丘专丟世专丗三丕业; //Field offset: 0x0
		public ModuleType 丝下专丂下与丛东丏; //Field offset: 0x4

		public 丝丂丕丞世丒丗上丅(下丌下丟一丘丗业丐 丘专丟世专丗三丕业, ModuleType 丝下专丂下与丛东丏) { }

	}

	public struct 丞丞不丌下不丈下下
	{
		public int 一丟丁且丏丏丟丆东; //Field offset: 0x0
		public 丝丂丕丞世丒丗上丅[] 一上且丙丈世万丌丑; //Field offset: 0x8
		public 丝丂丕丞世丒丗上丅[] 世业丘丄丘七下且丅; //Field offset: 0x10
		public int 丝世丂不丞丑丙丁丂; //Field offset: 0x18
		public int 丗丝万丒世丁七丗丄; //Field offset: 0x1C
		public int 一下丅丌业丕专与丝; //Field offset: 0x20
		public int 丑专丕丌一上一万下; //Field offset: 0x24
		public int 丝丟上丏丘丗七东不; //Field offset: 0x28
		public int 丘专丟丝七丟专且丘; //Field offset: 0x2C
		public string 下与丆丝丘且上丁丙; //Field offset: 0x30
		public string 东七丛丕专万丂丄丂; //Field offset: 0x38

		public 丞丞不丌下不丈下下(int 一丟丁且丏丏丟丆东, 丝丂丕丞世丒丗上丅[] 一上且丙丈世万丌丑, 丝丂丕丞世丒丗上丅[] 世业丘丄丘七下且丅, string 下与丆丝丘且上丁丙, string 东七丛丕专万丂丄丂, int 丝世丂不丞丑丙丁丂, int 丗丝万丒世丁七丗丄, int 一下丅丌业丕专与丝, int 丑专丕丌一上一万下, int 丝丟上丏丘丗七东不, int 丘专丟丝七丟专且丘) { }

		internal bool 一丘丌丛东三丈丑上(int[] 丙下丞三丘下丂丙丙, 下丌下丟一丘丗业丐 丘专丟世专丗三丕业) { }

		internal int 丏丝上丙丗丏丈丟丌(下丌下丟一丘丗业丐 丘专丟世专丗三丕业) { }

		private bool 丕不世丒三丈不不丟(int[] 丙下丞三丘下丂丙丙, 下丌下丟一丘丗业丐 丘专丟世专丗三丕业, 丝丂丕丞世丒丗上丅[] 万丄专丅万丘丕三丏) { }

		public int 丝三东丅丘丅万丝丆(下丌下丟一丘丗业丐 丘专丟世专丗三丕业) { }

		internal bool 丝丑丂丅丁丑东丘丆(int 丝业丙丁丗丄丕丄丏, 下丌下丟一丘丗业丐 丘专丟世专丗三丕业) { }

	}

	[CompilerGenerated]
	private sealed class 丟丆世丁且业下万万
	{
		public Nullable<丅丄丅一丕丂丝丐丑> chestType; //Field offset: 0x10

		public 丟丆世丁且业下万万() { }

		internal bool 丂七丐三丑丌万丂丂(ModuleChestData x) { }

	}

	public static Dictionary<int, 丞丞不丌下不丈下下> dungeonsInfo; //Field offset: 0x0
	public static Dictionary<int, ModuleType[]> dungeonsCheckModulesParams; //Field offset: 0x8
	public static string[] mobModuleTypeLocalizations; //Field offset: 0x10
	private static int[] 七丅东上且丕世专丅; //Field offset: 0x18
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
	private 下丌下丟一丘丗业丐 下丁丈与丗丏丞丁丅; //Field offset: 0x130
	private bool 丅万丂丐且上丏丘丈; //Field offset: 0x134
	private bool 丟丄一丆不丐业丈万; //Field offset: 0x135
	private int 一丟丁且丏丏丟丆东; //Field offset: 0x138
	internal bool 丟三上丘下丂与丑丆; //Field offset: 0x13C
	public bool squadInstance; //Field offset: 0x13D

	private static DungeonWindowUI() { }

	public DungeonWindowUI() { }

	private void Awake() { }

	public void HandleGoBtnClick() { }

	private void LateUpdate() { }

	public void OnHardSelectionValueChanged() { }

	public void SetDifficulty(下丌下丟一丘丗业丐 丘专丟世专丗三丕业) { }

	internal bool 一丘丌丛东三丈丑上(丞丞不丌下不丈下下 丝丙不且一七上东丅) { }

	internal static 下丅上丐丆丁丄丒丗 万丌丛丏丗万东丈东(下丌下丟一丘丗业丐 丘专丟世专丗三丕业) { }

	internal void 三丙丁丟七丘不世丆(int 一丟丁且丏丏丟丆东, Texture 丟丁丗丈万且丒丒丘) { }

	internal void 三丙丁丟七丘不世丆(且丆与七丂丑专丅万 专丄丄丁与七丁万丌) { }

	internal void 三丙丁丟七丘不世丆(MapPreviewController 专丄丄丁与七丁万丌) { }

	private void 上丘丑丙丄世七丐丁() { }

	private void 丌丗丛世丒专丆丌丈() { }

	internal static int[] 丌且丈丑丄下丐万下() { }

	private void 丗万丈且丝丈丛丑丂() { }

	private void 业丗丒万丕丝丝丆一() { }

	internal void 丞丏三七丒丌丟丘三(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

}
