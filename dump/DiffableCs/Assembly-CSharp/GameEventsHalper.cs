//Type is in global namespace

[CreateAssetMenu(fileName = "GEHalper", menuName = "Rilisoft/SO/GameEventsHalper")]
public class GameEventsHalper : ScriptableObject
{
	public class AnimationSettings
	{
		[Header("Roulettes")]
		[Header("Dice")]
		[SerializeField]
		[Space(10)]
		internal float diceStep; //Field offset: 0x10
		[SerializeField]
		internal float diceLapBlink; //Field offset: 0x14
		[SerializeField]
		internal float diceDelay_1; //Field offset: 0x18
		[SerializeField]
		internal float diceDelay_2; //Field offset: 0x1C
		[Header("Spin")]
		[SerializeField]
		[Space(5)]
		internal float spinStep; //Field offset: 0x20
		[SerializeField]
		internal float spinBlink; //Field offset: 0x24
		[Header("Tap")]
		[SerializeField]
		[Space(5)]
		internal float tapMoveTime; //Field offset: 0x28
		[SerializeField]
		internal float tapDaly_1; //Field offset: 0x2C
		[SerializeField]
		internal float tapDaly_2; //Field offset: 0x30
		[SerializeField]
		internal float tapDaly_3; //Field offset: 0x34
		[SerializeField]
		internal float tapDaly_4; //Field offset: 0x38

		public AnimationSettings() { }

	}

	private static GameEventsHalper _instance; //Field offset: 0x0
	public const string DefaultRouletteBundleName; //Field offset: 0x0
	public const string DefaultChestsHubBundleName; //Field offset: 0x0
	public const string DefaultChestsBundleName; //Field offset: 0x0
	public const string DefaultBundleName; //Field offset: 0x0
	internal const string DefaultResourcesPath; //Field offset: 0x0
	public const string DefaultRouletteHubBundleName; //Field offset: 0x0
	private static List<EventGuiSettings> _geGuiSettingsList; //Field offset: 0x8
	private static Dictionary<String, EventGuiSettings> _geGuiSettingsDict; //Field offset: 0x10
	public int maxCount; //Field offset: 0x18
	public int topOffset_CurrencyList; //Field offset: 0x1C
	public int oneLineOffset_CurrencyList; //Field offset: 0x20
	public bool needShowWarStartBanner; //Field offset: 0x24
	public List<ResouceElement> gmhCategorySettings; //Field offset: 0x28
	public int lootBoxAllItemsCount; //Field offset: 0x30
	public int lootBoxRewardItemsCount; //Field offset: 0x34
	public int count; //Field offset: 0x38
	[Header("Animation Settings")]
	[SerializeField]
	internal AnimationSettings animation; //Field offset: 0x40

	private static List<EventGuiSettings> geGuiSettingsList
	{
		private get { } //Length: 601
	}

	internal static GameEventsHalper Instance
	{
		internal get { } //Length: 311
	}

	private static GameEventsHalper() { }

	public GameEventsHalper() { }

	private static List<EventGuiSettings> get_geGuiSettingsList() { }

	internal static GameEventsHalper get_Instance() { }

	internal static void 一上丙丐丐东三丄万(string 丑上丝丗丘业丂丐丞, string 丆万丘丑七专丆七且, string 丕七丁丈丏丒万业上) { }

	internal static T 一丛丕丌业丞三业丌(string 丑上丝丗丘业丂丐丞, string 丆万丘丑七专丆七且) { }

	internal static Texture 丂丑万且专不丞一丏(string 丑上丝丗丘业丂丐丞, string 丆万丘丑七专丆七且) { }

	internal static Texture 丂丑万且专不丞一丏(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, string 丆万丘丑七专丆七且) { }

	internal static string 丂丒专万丙东丌与丛(string 丑上丝丗丘业丂丐丞, string 丆万丘丑七专丆七且) { }

	internal static string 丂丒专万丙东丌与丛(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, string 丆万丘丑七专丆七且) { }

	public static void 七丅丑丁丏且丐丒与() { }

	internal static string 丄丌与丁丛丌丂丞且(业丕丆三丁丏丒且丒 丒丐一世丁不与专万) { }

	internal static string 丄丌与丁丛丌丂丞且(GameEventType 上丏七三丗世丗与丐) { }

	internal static string 丄丝丂丆万且丆三丞(丛万不丏专丏丁丈与 丌丐上丄丑丛与东上, string 丆万丘丑七专丆七且) { }

	internal static string 丄丝丂丆万且丆三丞(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, string 丆万丘丑七专丆七且) { }

	internal static string 下一丝丘东丒丑东丅(string 丆万丘丑七专丆七且) { }

	internal static string 下丒丏万不丗丛丙丕(string 丛不万且丙七丛与东, string 丆万丘丑七专丆七且) { }

	internal static Material 与世业丗业丅丁丌丌(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, string 丆万丘丑七专丆七且) { }

	internal static Material 与世业丗业丅丁丌丌(string 丑上丝丗丘业丂丐丞, string 丆万丘丑七专丆七且) { }

	internal static void 与丞万丂丒东东丏上(string 丑上丝丗丘业丂丐丞, string 丆万丘丑七专丆七且, string 丄三丘丞丒丗与丘丌) { }

	internal static T 丒丛丑丙丐万且丄下(string 丛不万且丙七丛与东, string 丆万丘丑七专丆七且, bool 丒专丂且丒丙丌丝东 = false) { }

	internal static T 且丏专丛丞丗丈三丑(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, string 丆万丘丑七专丆七且, Transform 上丈丛丕丙三丆下丙, bool 丙丝丒世丈丂下且丄) { }

	internal static T 且丏专丛丞丗丈三丑(string 专丛丒丟丝世丂丄七, string 丆万丘丑七专丆七且, Transform 上丈丛丕丙三丆下丙, bool 丙丝丒世丈丂下且丄) { }

	public static EventGuiSettings 且丐且七与不下丈丗(string 丑上丝丗丘业丂丐丞) { }

	internal static Color 丘且丄专专丁且三上(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, string 丆万丘丑七专丆七且) { }

	internal static Color 丘且丄专专丁且三上(string 丑上丝丗丘业丂丐丞, string 丆万丘丑七专丆七且) { }

	internal static void 丙不丆丗丈丏与与丆(string 丑上丝丗丘业丂丐丞, string 丆万丘丑七专丆七且, Color 丌丆丗丙专丄东与丕) { }

	internal static void 丞三专丂专七且丌东(string 丑上丝丗丘业丂丐丞, string 丆万丘丑七专丆七且, string 且七七丏丐丘丂与丕) { }

}
