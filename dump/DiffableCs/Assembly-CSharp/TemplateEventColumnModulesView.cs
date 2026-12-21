//Type is in global namespace

internal sealed class TemplateEventColumnModulesView : TemplateEventViewComonentBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__33_1; //Field offset: 0x8
		public static Func<GameObject, Boolean> <>9__37_0; //Field offset: 0x10
		public static Func<GameObject, Vector3> <>9__37_1; //Field offset: 0x18
		public static Func<KeyValuePair`2<String, GameObject>, Boolean> <>9__37_2; //Field offset: 0x20
		public static Func<KeyValuePair`2<String, GameObject>, String> <>9__37_3; //Field offset: 0x28
		public static Func<SectionBlock, GameObject> <>9__44_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 七丅丌丐三丞丒丘且(KeyValuePair<String, GameObject> pair) { }

		internal GameObject 万一且一东丈一丑丁(SectionBlock section) { }

		internal Vector3 万丙业三丗丕丞丏不(GameObject block) { }

		internal string 上丑丒上东丆丌七专(KeyValuePair<String, GameObject> pair) { }

		internal bool 业七万丐丛丈丁世与(string module) { }

		internal bool 丞七丈丁丏下丟下与(GameObject block) { }

	}

	public sealed class SectionBlock
	{
		[SerializeField]
		internal string code; //Field offset: 0x10
		[SerializeField]
		internal GameObject block; //Field offset: 0x18

		public SectionBlock() { }

	}

	[CompilerGenerated]
	private sealed class 一万丅丙丞三一丐丄
	{
		public string module; //Field offset: 0x10

		public 一万丅丙丞三一丐丄() { }

		internal bool 万不丄丒丕且与丗且(string name) { }

	}

	[CompilerGenerated]
	private sealed class 万世万上且丌丆东七
	{
		public string name; //Field offset: 0x10

		public 万世万上且丌丆东七() { }

		internal bool 丏七业且丏与丁与丟(string module) { }

	}

	[CompilerGenerated]
	private sealed class 下丐业万专丁丝与丙
	{
		public ICollection<String> available; //Field offset: 0x10

		public 下丐业万专丁丝与丙() { }

		internal string 丑上与上丒丅丟下丞(string name) { }

	}

	[CompilerGenerated]
	private sealed class 丗不业万丏专三丟丞
	{
		public bool isExplicit; //Field offset: 0x10
		public TemplateEventColumnModulesView <>4__this; //Field offset: 0x18

		public 丗不业万丏专三丟丞() { }

		internal bool 三与东上东丞丝与丞(丅专三一专丘丌丄丑 code) { }

	}

	[CompilerGenerated]
	private sealed class 丘东上丄丘丄丆丞丐
	{
		public string section; //Field offset: 0x10

		public 丘东上丄丘丄丆丞丐() { }

		internal bool 世丂丛丄上丝七丛丌(SectionBlock pair) { }

	}

	internal const string 东东且丂七丆丐且丟; //Field offset: 0x0
	internal const string 下丁上专世上丒丗丅; //Field offset: 0x0
	internal const string 丕丏业丕丛丞丈丈丝; //Field offset: 0x0
	internal const string 丅丂七丕丟丕三丐万; //Field offset: 0x0
	internal const string 丂与丒丁丑东业业丏; //Field offset: 0x0
	internal const string 不丄七专丁三丌丐丆; //Field offset: 0x0
	private const int 七丟丆万丈丙丕丗丒; //Field offset: 0x0
	private static readonly List<String> 丁东世上丞与丂丛且; //Field offset: 0x0
	[SerializeField]
	private List<String> defaultModules; //Field offset: 0x70
	[SerializeField]
	private GameObject offersBlock; //Field offset: 0x78
	[SerializeField]
	private GameObject tasksBlock; //Field offset: 0x80
	[SerializeField]
	private GameObject shopBlock; //Field offset: 0x88
	[Header("Catalog")]
	[SerializeField]
	private GameObject getTemplate; //Field offset: 0x90
	[SerializeField]
	private TemplateEventCurrencySourceLinkView eventTemplate; //Field offset: 0x98
	[SerializeField]
	private List<SectionBlock> sectionBlocks; //Field offset: 0xA0
	[SerializeField]
	private bool horizontal; //Field offset: 0xA8
	[SerializeField]
	private float step; //Field offset: 0xAC
	[SerializeField]
	private float getScale; //Field offset: 0xB0
	[SerializeField]
	private Transform eventRow; //Field offset: 0xB8
	[SerializeField]
	private float eventStep; //Field offset: 0xC0
	[SerializeField]
	private List<GameObject> showWithoutColumn; //Field offset: 0xC8
	[SerializeField]
	private List<GameObject> hideWithoutColumn; //Field offset: 0xD0
	[SerializeField]
	private TemplateEventStoreOfferView storeOfferView; //Field offset: 0xD8
	[SerializeField]
	private DialogBannerView eventOverDialog; //Field offset: 0xE0
	private List<Vector3> 丌丕丒丘三专丅专丝; //Field offset: 0xE8
	private readonly Dictionary<String, GameObject> 丞专上丘一丂丑与丝; //Field offset: 0xF0
	private readonly List<Collider> 丆一丑万上丅丌丛丟; //Field offset: 0xF8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"position", "active"})]
	private Dictionary<Transform, ValueTuple`2<Vector3, Boolean>> 丆专七丄丕丛一丒丞; //Field offset: 0x100

	private bool 丄丑丏丅丏丙丏丏丝
	{
		private get { } //Length: 150
	}

	private static TemplateEventColumnModulesView() { }

	public TemplateEventColumnModulesView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_Get() { }

	private void 一上不丑丒下丏丄世() { }

	internal static List<String> 万丆丁丌丒丂丐专七(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, List<String> 丘七丙丐丝东丅下东 = null) { }

	private void 万不丟专丛业专且与() { }

	private void 万丒上丛丒丌与万三(一丄与丒丐丌丆万丅 丛丞七不上丘丒丆上, 七丗丛丁丗与三不万 丘万丗丙丆丟丒丂万) { }

	private void 丈丂丑丟丙丙丆丄三(List<GameObject> 世丟丞丝三丝丗丁丆) { }

	internal static bool 丈上丕丌不丝三且丒(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, string 丆东丟丁丅丏丞下丄) { }

	private GameObject 丈丙丑丟丏丁丆世上(string 丆专丝丒丞丙丄下丌) { }

	private bool 不丈专与丗与丁下不() { }

	internal static List<String> 丒丑世一丅七业业丟(List<String> 丆丟丌丏丝丟丆丟业, ICollection<String> 与丆丑丟丂丌丑且丏, int 万丏业丑业专丂丐丒) { }

	internal virtual void 丒丝专下专丐丛丛专() { }

	private void 专不丛业万丘与且丝() { }

	private bool 丕丒丒东丟丈丒丘丕(丅专三一专丘丌丄丑 丂丞七不丌下专丆丝) { }

	private void 业丒世丒丐丝丝丗丘() { }

	private bool 业东丈下专丂丟丏三(string 丆专丝丒丞丙丄下丌) { }

	private void 丛丆业丗丄丅不三上() { }

	private GameObject 丛丕东丒丆丕丄丏丞(丅专三一专丘丌丄丑 丂丞七不丌下专丆丝) { }

}
