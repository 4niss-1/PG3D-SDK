//Type is in global namespace

[CreateAssetMenu(fileName = "GEHalper", menuName = "Rilisoft/SO/GameEventsHalper")]
public class GameEventsHalper : ScriptableObject
{
	internal class AnimationSettings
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
	private static Dictionary<string, EventGuiSettings> _geGuiSettingsDict; //Field offset: 0x10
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
		 get { } //Length: 601
	}

	internal static GameEventsHalper Instance
	{
		 get { } //Length: 311
	}

	private static GameEventsHalper() { }

	public GameEventsHalper() { }

	private static List<EventGuiSettings> get_geGuiSettingsList() { }

	internal static GameEventsHalper get_Instance() { }

	internal static string 丂丁不与丂丒丄与丞(string 丏不万丌万丄丁世万, string 丐丆不丞丕东丂不一) { }

	internal static string 丂丁不与丂丒丄与丞(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, string 丐丆不丞丕东丂不一) { }

	internal static void 七丆三一专一丙丕丈(string 丏不万丌万丄丁世万, string 丐丆不丞丕东丂不一, Color 一丁专丄丑专丄七丐) { }

	internal static string 丄三上丈世丈业上且(string 丐丆不丞丕东丂不一) { }

	internal static string 丈一丒与且三专七业(不专丗丞丅丒丝丆丈 丏丁丁上丕丘丟丁丂, string 丐丆不丞丕东丂不一) { }

	internal static string 丈一丒与且三专七业(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, string 丐丆不丞丕东丂不一) { }

	public static void 丈七丂东丅丗世一丞() { }

	internal static Material 三下丈丛东万丂东丒(string 丏不万丌万丄丁世万, string 丐丆不丞丕东丂不一) { }

	internal static Material 三下丈丛东万丂东丒(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, string 丐丆不丞丕东丂不一) { }

	public static EventGuiSettings 上世与丂丌丅丌丏丂(string 丏不万丌万丄丁世万) { }

	internal static void 下丘上丞丆三丞东与(string 丏不万丌万丄丁世万, string 丐丆不丞丕东丂不一, string 丝下丌丒丄丏丄上丗) { }

	internal static T 与丐丂东丙一丛一不(string 丏东专与一下业三三, string 丐丆不丞丕东丂不一, Transform 丄丝丑东丞丆丈不丞, bool 丁下丝丂三不丄丂下) { }

	internal static T 与丐丂东丙一丛一不(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, string 丐丆不丞丕东丂不一, Transform 丄丝丑东丞丆丈不丞, bool 丁下丝丂三不丄丂下) { }

	internal static Color 与丑世下丑丞东丛丛(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, string 丐丆不丞丕东丂不一) { }

	internal static Color 与丑世下丑丞东丛丛(string 丏不万丌万丄丁世万, string 丐丆不丞丕东丂不一) { }

	internal static void 丑上世世丘丈三丏丒(string 丏不万丌万丄丁世万, string 丐丆不丞丕东丂不一, string 业一丐丒丕世丗世一) { }

	internal static string 专丆三丝丑丗丗丏与(string 丐丄下丁丅丞七丅且, string 丐丆不丞丕东丂不一) { }

	internal static T 丗不丕丐丝丘东七丛(string 丏不万丌万丄丁世万, string 丐丆不丞丕东丂不一) { }

	internal static string 业一丈丑丕业丕不不(GameEventType 专丂丞丒三下东丂上) { }

	internal static string 业一丈丑丕业丕不不(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东) { }

	internal static void 东丗世丘丛丟丁业三(string 丏不万丌万丄丁世万, string 丐丆不丞丕东丂不一, string 丂专世丗上丗丌丝丗) { }

	internal static T 丝万且丐丅丌专下且(string 丐丄下丁丅丞七丅且, string 丐丆不丞丕东丂不一, bool 一七丛丕丏业丈七丆 = false) { }

	internal static Texture 丝下丐丕丗丘丐丘丁(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, string 丐丆不丞丕东丂不一) { }

	internal static Texture 丝下丐丕丗丘丐丘丁(string 丏不万丌万丄丁世万, string 丐丆不丞丕东丂不一) { }

}
