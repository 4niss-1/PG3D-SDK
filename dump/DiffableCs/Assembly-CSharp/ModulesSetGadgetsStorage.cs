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

		internal ModulesSetGadgetsStorage 七丞丏丟丒丌七丞丌() { }

	}

	public enum GadgetModuleType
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

	public enum GadgetProperty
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

	public class ModuleGadgetRecord
	{
		public string gadgetID; //Field offset: 0x10
		public List<string> gadgetUps; //Field offset: 0x18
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

	public struct PropertyLocalization
	{
		public GadgetProperty property; //Field offset: 0x0
		public string localizationKey; //Field offset: 0x8
		public string iconName; //Field offset: 0x10

	}

	private static 丛东下一丂丈与东丂<ModulesSetGadgetsStorage> _instance; //Field offset: 0x0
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
	private Dictionary<string, ModuleGadgetRecord> _moduleGadgets; //Field offset: 0x48
	private Dictionary<GadgetProperty, PropertyLocalization> _propertiesDependencies; //Field offset: 0x50

	internal static ModulesSetGadgetsStorage Instance
	{
		 get { } //Length: 111
	}

	internal Dictionary<string, ModuleGadgetRecord> ModuleGadgets
	{
		 get { } //Length: 143
	}

	internal Dictionary<GadgetProperty, PropertyLocalization> PropertiesDependencies
	{
		 get { } //Length: 143
	}

	private static ModulesSetGadgetsStorage() { }

	public ModulesSetGadgetsStorage() { }

	internal static ModulesSetGadgetsStorage get_Instance() { }

	internal Dictionary<string, ModuleGadgetRecord> get_ModuleGadgets() { }

	internal Dictionary<GadgetProperty, PropertyLocalization> get_PropertiesDependencies() { }

	internal static 七丏万丂丝丘丆丝与 一丏丘丗丄丟丌丆业(string 一丛丐下丁丛且丄丐, ModuleGadgetRecord 与丄丅世丞专丙一世) { }

	internal static float 丁丏丈万丅万下丕一(string 丅业丘丐丌丄丑丄丑) { }

	internal string 丁丐业丗专丐业世丂(GadgetProperty 丈世业丛丂丑丛丑丁) { }

	internal static float 丂一丞丕与一丑三且(string 丌丏丝一丆丌业专丘) { }

	internal static bool 丂专下丙业下三丈丘(string 三丛丈丌丞与丞业丘) { }

	internal ModuleGadgetRecord 丂且丂丁丘三丁东丝(string 一丝丅一万丈丛丄与) { }

	internal string 三东三丑世下丙世丙(GadgetProperty 丈世业丛丂丑丛丑丁) { }

	private void 不与东丕一丝丘丞丈() { }

	internal static float 丑七业丑丂丛业丌下(string 丅业丘丐丌丄丑丄丑) { }

	internal static float 且万上东丅丈丅不丏(string 丅业丘丐丌丄丑丄丑) { }

	internal static bool 世七丈下下丂丝丞世(GadgetModuleType 丝下专丂下与丛东丏) { }

	internal float 世丗丅丈丌丏专不万(string 一丝丅一万丈丛丄与, GadgetProperty 丈世业丛丂丑丛丑丁) { }

	internal string 丛丛丈三丑上业丝丂(GadgetProperty 丈世业丛丂丑丛丑丁) { }

	internal static float 丝专丌丐一下丒丏丗(string 丅业丘丐丌丄丑丄丑) { }

	internal static void 丝且丙世七丆专丙不(string 三丛丈丌丞与丞业丘) { }

	internal string 丞丝业丄丗万七专丘(string 一丝丅一万丈丛丄与, GadgetProperty 丈世业丛丂丑丛丑丁) { }

}
