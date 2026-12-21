//Type is in global namespace

[CreateAssetMenu(fileName = "ModulesSetGadgetsSO", menuName = "Rilisoft/SO/ModulesSetGadgetsStorage")]
internal class ModulesSetGadgetsStorage : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ModulesSetGadgetsStorage 不一三丕丈丞丅东世() { }

	}

	internal enum GadgetModuleType : int
	{
		TurboCharger = 0,
		PiercingShells = 1,
		Oracle = 2,
		Fortune = 3,
		Disguise = 4,
		EnergyShield = 5,
		StoneSkin = 6,
		LuckyShot = 7,
		ChainLightning = 8,
		LuckyCase = 9,
		LastWord = 10,
		BloodThirst = 11,
		SteelHands = 12,
		ExplosiveAmmunition = 13,
		Minefield = 14,
		Shock = 15,
		HomingRocket = 16,
		Vampire = 17,
		TurtleShell = 18,
	}

	internal enum GadgetProperty : int
	{
		Duaration = 0,
		ScatterReduction = 1,
		Chance = 2,
		PercentageOfClip = 3,
		DamageMultiplier = 4,
		PercentageOfHealth = 5,
		Damage = 6,
		Slowdown = 7,
		Acceleration = 8,
	}

	internal class ModuleGadgetRecord
	{
		public string gadgetID; //Field offset: 0x10
		public List<String> gadgetUps; //Field offset: 0x18
		public string nameLocalizationKey; //Field offset: 0x20
		public string descriptionLocalizationKey; //Field offset: 0x28
		public List<GadgetProperty> properties; //Field offset: 0x30
		public GadgetModuleType type; //Field offset: 0x38
		public Texture icon; //Field offset: 0x40
		public AudioClip soundOnUse; //Field offset: 0x48

		public AudioClip SoundOnUse
		{
			 get { } //Length: 255
		}

		public ModuleGadgetRecord() { }

		public AudioClip get_SoundOnUse() { }

	}

	internal struct PropertyLocalization
	{
		public GadgetProperty property; //Field offset: 0x0
		public string localizationKey; //Field offset: 0x8
		public string iconName; //Field offset: 0x10

	}

	private static 丈一七七丂三丐东丆<ModulesSetGadgetsStorage> _instance; //Field offset: 0x0
	private static bool _initialized; //Field offset: 0x8
	public AudioClip defaultSoundOnUseGadget; //Field offset: 0x18
	[SerializeField]
	private List<ModuleGadgetRecord> _listRecords; //Field offset: 0x20
	[SerializeField]
	private List<PropertyLocalization> propertiesLocalizations; //Field offset: 0x28
	[Header("Test gadget")]
	public string testGadgetID; //Field offset: 0x30
	public string testGadgetUp; //Field offset: 0x38
	public bool testMode; //Field offset: 0x40
	private Dictionary<String, ModuleGadgetRecord> _moduleGadgets; //Field offset: 0x48
	private Dictionary<GadgetProperty, PropertyLocalization> _propertiesDependencies; //Field offset: 0x50

	internal static ModulesSetGadgetsStorage Instance
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, ModuleGadgetRecord> ModuleGadgets
	{
		internal get { } //Length: 143
	}

	internal Dictionary<GadgetProperty, PropertyLocalization> PropertiesDependencies
	{
		internal get { } //Length: 143
	}

	private static ModulesSetGadgetsStorage() { }

	public ModulesSetGadgetsStorage() { }

	internal static ModulesSetGadgetsStorage get_Instance() { }

	internal Dictionary<String, ModuleGadgetRecord> get_ModuleGadgets() { }

	internal Dictionary<GadgetProperty, PropertyLocalization> get_PropertiesDependencies() { }

	internal static void 丂丛业万下丙丘专丙(string 丘下万丘丐业三专不) { }

	internal static float 丄丕丄丄丗丌丝东丟(string 业丌万世丂丘丟丑丌) { }

	internal static float 丆丈丛丈丒七万丑丈(string 不三丘丈东丆丄万丘) { }

	internal ModuleGadgetRecord 丈丝且丂丟专且业专(string 万万下丅丝丈不丞丗) { }

	internal static 丞业丛丛丂丛丗世一 三且业丕丐不丑东与(string 丐且上七丘丟丄丞丞, ModuleGadgetRecord 上三丗丈丝丟丆丏丂) { }

	internal string 下丐丆上丕丗丑万东(string 万万下丅丝丈不丞丗, GadgetProperty 专丈世丟七丘丅丝与) { }

	private void 不丕专丆丆上东七丁() { }

	internal static bool 丏丁丛丘丆三专七丕(string 丘下万丘丐业三专不) { }

	internal static float 丏丌东丁丞丆与下业(string 业丌万世丂丘丟丑丌) { }

	internal static bool 丏丘丌一丅丘丆丄丂(GadgetModuleType 丟丆丆丐丝丙万丑且) { }

	internal static float 丏丟丑丛专丘丟丈丅(string 业丌万世丂丘丟丑丌) { }

	internal static float 丑丙一丑且丗三三丟(string 业丌万世丂丘丟丑丌) { }

	internal float 丒丙世不业东世下丁(string 万万下丅丝丈不丞丗, GadgetProperty 专丈世丟七丘丅丝与) { }

	internal string 且上三一丘不丈丑东(GadgetProperty 专丈世丟七丘丅丝与) { }

	internal string 丝不上丙丄丁丁与七(GadgetProperty 专丈世丟七丘丅丝与) { }

	internal string 丞上丈业业丁专与世(GadgetProperty 专丈世丟七丘丅丝与) { }

}
