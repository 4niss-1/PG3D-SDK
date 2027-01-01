//Type is in global namespace

internal class BonusController : VTableHolder, 业丐丌专七丞丙丘丌
{
	[CompilerGenerated]
	private sealed class 丅专丈万上丄丘丘丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BonusController <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丅专丈万上丄丘丘丝(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丈丗东专丟不丐一丝
	{
		public int _index; //Field offset: 0x10

		public 丈丗东专丟不丐一丝() { }

		internal bool 丘丝一七上丞东万丏(WeaponBonusPreview p) { }

	}

	public struct 上不丛丙丁丏七上丂
	{
		internal 丟丏丆与丗与丁丂一 丄三下且下丂世丙三; //Field offset: 0x0
		public string 一丆下三万丒世世且; //Field offset: 0x8
		public int 丗丛下且丆丘丟丄东; //Field offset: 0x10
		public int 丅丟丟世丛世丈丄丄; //Field offset: 0x14

		public int 且专丙丛丞七丒七丝() { }

	}

	[CompilerGenerated]
	private sealed class 与丒丑丗丛丙丒丛不 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int step; //Field offset: 0x20
		public BonusController <>4__this; //Field offset: 0x28
		public 上不丛丙丁丏七上丂 parameters; //Field offset: 0x30
		public Vector3 force; //Field offset: 0x48
		public ItemRecord rec; //Field offset: 0x58
		public Vector3 pos; //Field offset: 0x60

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 与丒丑丗丛丙丒丛不(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 专丑不丂丗丗丒丕丏
	{
		public int _ownerId; //Field offset: 0x10
		public int _previewId; //Field offset: 0x14

		public 专丑不丂丗丗丒丕丏() { }

		internal bool 丒下丂与丂三丑一丛(WeaponBonusItem _item) { }

	}

	[CompilerGenerated]
	private sealed class 丟丙上专万丂丑万且
	{
		public int owner; //Field offset: 0x10
		public int _index; //Field offset: 0x14

		public 丟丙上专万丂丑万且() { }

		internal bool 丂东七丅且不丟三丏(WeaponBonusItem _item) { }

	}

	internal static BonusController 丒丙不丌不专与丕七; //Field offset: 0x0
	internal static List<BonusCreationZone> 丒丑七丙丅丈东丞七; //Field offset: 0x8
	public GameObject bonusPrefab; //Field offset: 0x30
	public BonusItem[] bonusStack; //Field offset: 0x38
	internal List<SettingBonus> 东丏丂万世世丁业丒; //Field offset: 0x40
	public GameObject bonusWeaponPrefab; //Field offset: 0x48
	public List<WeaponBonusItem> bonusWeaponStack; //Field offset: 0x50
	private float 丝丘丅丒七丅丏三上; //Field offset: 0x58
	public float timerToAddBonus; //Field offset: 0x5C
	private bool 丙上丒丝世丏丝且且; //Field offset: 0x60
	private bool 丏丗专丈丛丝丂丕丒; //Field offset: 0x61
	private bool 丕丁丅丙丄丛万丏世; //Field offset: 0x62
	public bool isBeginCreateBonuses; //Field offset: 0x63
	private WeaponManager 丂丙业且丏丝上丈丕; //Field offset: 0x68
	private ZombieCreator 丅专丏下丐丞七丆且; //Field offset: 0x70
	private PhotonView 丘丐丑丕丈丞丙且丆; //Field offset: 0x78
	public int maxCountBonus; //Field offset: 0x80
	public int startCountBonus; //Field offset: 0x84
	private int 丒丕丄世七丈丙东丁; //Field offset: 0x88
	private int 丒丂丂丘业丟上丄上; //Field offset: 0x8C
	private Dictionary<int, int> 丅丒丞丏丈一丄一丁; //Field offset: 0x90
	private Dictionary<int, Dictionary<string, int>> 丂与丝丆丛丗丛万丂; //Field offset: 0x98
	private int 丘一东丘丅下东丝丅; //Field offset: 0xA0
	private bool 丂丑世丈丙上万丝东; //Field offset: 0xA4
	private readonly List<CampaignWeaponPickup> 且丈丗丂上业丟丈丑; //Field offset: 0xA8
	private List<WeaponBonusPreview> 丟丂一一丛丙与丕丈; //Field offset: 0xB0
	private int 万丗七丏万丝丁丂丄; //Field offset: 0xB8
	private int 业东七丙不七丛丒不; //Field offset: 0xBC

	private static BonusController() { }

	internal BonusController() { }

	private void Awake() { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	[IteratorStateMachine(typeof(丅专丈万上丄丘丘丝))]
	private IEnumerator Start() { }

	private void Update() { }

	internal void 一万世丑且丒丙丕丈(Vector3 丘丘丒下且七下丄丁, float 丛丛上七丕丞一一丅, Dictionary<三专与不丞东且丑丒, float> 丂业专万万丟丞且丆, float 丕丏丈丌丞丗丏下东) { }

	private void 一丟丈丐丙专丞世业(string 七东丁丈三丕万一丒, Vector3 丆丐万丐世与丟丂丈) { }

	internal void 丁下丘丒丄丞丄丁丑(CampaignWeaponPickup 丂一丈七丈丂且丂丑) { }

	private void 丁丛一万丅世一丐东(int 丒丐丑万丝丗七丕丑, int 丝下专丂下与丛东丏, Vector3 丘丘丒下且七下丄丁, float 丕丑丞丂且不世专丘, int 丘丛上下三专丒丒丑) { }

	internal void 七与丅世丁丒东万丈(Vector3 丟丆七丐丐一丗丒世, string 丗下丗世丗七专丄丟) { }

	internal void 七丛万丌世七丄丐丐(Vector3 丆丐万丐世与丟丂丈) { }

	private void 丅不下七丅万丌丙丕(东丌不丁万万万丒七 丄世下七丄丏丟下丗, int 丒丐丑万丝丗七丕丑) { }

	internal void 丅丑丐丛丅不丟丈专() { }

	private 三专与不丞东且丑丒 丆丐丄世业上丏不三() { }

	private void 万丑丐丟业一一丞业() { }

	internal void 丈丁上丞上不业三丑(int 丒丐丑万丝丗七丕丑) { }

	private void 丈丄且丄万丕丁且丆() { }

	internal void 三丁丁下专与且丈丈(string 七东丁丈三丕万一丒, int 下丘丑丅世下丑一且 = -1, int 丆丝丙上丗丅丟丙丗 = -1, float 丆丒上不丁且丗且且 = -1000, 丟丏丆与丗与丁丂一 上丂东丐丗丏丌丙丘 = 1) { }

	internal void 三丑丘世丑丁不丞丞() { }

	internal void 上不丒丏七丛丅专丕(CampaignWeaponPickup 丂一丈七丈丂且丂丑) { }

	private void 下业丅丌专丙丑丂业(int 丒丐丑万丝丗七丕丑) { }

	private void 不丏丞上一丝丑三丅(int 丒丐丑万丝丗七丕丑) { }

	internal void 与丅业丑丄丄万万下(int 丏丞东且丟与丒与丁, int 丈丟丁丞丐丁三丏丑, int 专业丙东丑七万且丕) { }

	private static bool 与且丞丅丁丘丛专上(int 丝下专丂下与丛东丏) { }

	internal void 与丝丑业丕万丟世丘() { }

	internal void 丏丗业下与丕丛丐上(string 七东丁丈三丕万一丒, WeaponBonusPreview 不丟三丗丙丌丝丝丆) { }

	internal void 丐三丆丞上一丗一三(int 世丕丛丙且专丝不丏, Vector3 丆丐万丐世与丟丂丈, float 丕丏丈丌丞丗丏下东) { }

	internal void 丑东丈与丌下东丒东(Vector3 一一丛与丝丝丅丞丏, int 业丘下丝丘丟丘专与, int 丙丙东世不丕丘丅丆) { }

	internal void 丒七且万丗丞丑上一() { }

	private void 丒丑丂丁丅丁上丙丕(上不丛丙丁丏七上丂 世与三丘丏丟上专业, Vector3 三丌丛丙业万丁不丒, ItemRecord 丞业不七上与丏丑丞, Vector3 一一丛与丝丝丅丞丏) { }

	internal void 丒丞丛上丏丑丕丞东(Vector3 一一丛与丝丝丅丞丏, int 业丘下丝丘丟丘专与) { }

	internal void 丗丆丙丐丝丞丏上丂(int 丒丐丑万丝丗七丕丑) { }

	private int 且丑三丄丒万丘丄丗() { }

	private bool 丕且丂丐丞丏丆一丐(Vector3 一一丛与丝丝丅丞丏, int 业丘下丝丘丟丘专与, float 丑世上万七七丐世丐 = 0) { }

	internal void 丕且丗不七丂与不上(List<上不丛丙丁丏七上丂> 一丙世东丕丗专丟丝, Transform 丗丛丏丞丏世七下东, Transform 丕丘与丝丕专丆丙丌, float 丘丌丗丈一丑丌与丘 = -1000) { }

	internal void 丕且丗不七丂与不上(List<上不丛丙丁丏七上丂> 一丙世东丕丗专丟丝, float 丘丌丗丈一丑丌与丘 = -1000) { }

	private bool 丕世丐下丙一业丒丈() { }

	private void 世丆丂丄下丐万丗业(int 丒丐丑万丝丗七丕丑, 东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	private void 丘专万东一丆丈不丈(string 七东丁丈三丕万一丒, Vector3 丆丐万丐世与丟丂丈, float 丌万丄上丛丐丙丌业, int 丛丆丙丅丅丈丅三不, int 七丐专不世上丌丝且) { }

	internal void 丘世丁一丑丑丆丘丄(string 七东丁丈三丕万一丒, Vector3 丆丐万丐世与丟丂丈) { }

	internal void 丙东丌丅丕不丅且丁(WeaponBonusPreview 丁丑丘不下丑上丐丑) { }

	internal void 丙丝一丝丂丄专丈三(int 丏丞东且丟与丒与丁, int 丈丟丁丞丐丁三丏丑, int 专业丙东丑七万且丕) { }

	[IteratorStateMachine(typeof(与丒丑丗丛丙丒丛不))]
	private IEnumerator 业丁一丗丁与三丄丘(上不丛丙丁丏七上丂 世与三丘丏丟上专业, Vector3 三丌丛丙业万丁不丒, ItemRecord 丞业不七上与丏丑丞, int 一一业上业丗丗世丟, Vector3 一一丛与丝丝丅丞丏) { }

	private void 业万丐丏丞丅丟东丛(Vector3 丄万丛世丘丅丐丝上, int 丘丙丝与专丆东丞丘) { }

	internal void 丛东丆丅业丗丅丁丅(Vector3 一丞丙丂七丏丙丏丝) { }

	private double 东丙丂丁丐东下三世(float 世业丐世丌丑丘丑且 = 0) { }

	internal void 丞上丙东且上丑不丑(int 七丐专不世上丌丝且, WeaponBonusItem 与三丝丙丄丏东专丞 = null) { }

	private void 丞丐丅丈丂专丄不丐(Vector3 丆丐万丐世与丟丂丈) { }

	private void 丞丐丅丈丂专丄不丐(int 业丘下丝丘丟丘专与, Vector3 丆丐万丐世与丟丂丈, float 丑世上万七七丐世丐 = 0) { }

	internal void 丞东与东七万丄万丏() { }

	private static ValueTuple<bool, Vector3> 丟丂丝丘丗丌丗丞丛(Vector3 丘丘丒下且七下丄丁) { }

}
