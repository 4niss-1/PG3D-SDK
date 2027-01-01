//Type is in global namespace

internal sealed class GMHTournamentPodiumView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<世世丕与丒丑丕丐丌, bool> <>9__63_0; //Field offset: 0x8
		public static Func<世世丕与丒丑丕丐丌, string> <>9__63_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 一丈与丐一世丐丑丌(世世丕与丒丑丕丐丌 e) { }

		internal string 七丕专丁七与丞一且(世世丕与丒丑丕丐丌 e) { }

	}

	private struct StandScaleSettings
	{
		public 丁下丙下丏丒丏丑丗 aspectRatio; //Field offset: 0x0
		public float scale; //Field offset: 0x4

	}

	[CompilerGenerated]
	private sealed class 上丛东一丐丄上与不
	{
		public RaycastHit hit; //Field offset: 0x10

		public 上丛东一丐丄上与不() { }

		internal bool 与七丈且丅专丕与三(丟丟业一万丅丁丄专 l) { }

	}

	[CompilerGenerated]
	private sealed class 丛丆丟丁丘不丘业与
	{
		public HashSet<string> ids; //Field offset: 0x10
		public Func<string, bool> <>9__2; //Field offset: 0x18

		public 丛丆丟丁丘不丘业与() { }

		internal bool 专丟万丁丐丝丆丞丛(string id) { }

	}

	[CompilerGenerated]
	private sealed class 丛丌世不与下三丐丂
	{
		public GMHTournamentPodiumView <>4__this; //Field offset: 0x10
		public 丟丟业一万丅丁丄专 leader; //Field offset: 0x18

		public 丛丌世不与下三丐丂() { }

		internal void 东丄丘丄丝丞丑万与(GameObject _) { }

	}

	private sealed class 丟丟业一万丅丁丄专
	{
		internal GameObject 丒东下不丆丙丕丞世; //Field offset: 0x10
		internal CharacterView 丄丝丙丂丂丄丐七丑; //Field offset: 0x18
		internal Collider 丞丅丑丂丄且业丒一; //Field offset: 0x20
		[CanBeNull]
		internal UILabel 丌世与丏丆丑东且专; //Field offset: 0x28
		[CanBeNull]
		internal GameObject 万丆且一业上丗专三; //Field offset: 0x30
		[CanBeNull]
		internal UISprite 东三且三丌一丕丒丛; //Field offset: 0x38
		[CanBeNull]
		internal UIKitPriceBadgeApplier 丘不丏一丒丆丙三上; //Field offset: 0x40
		[CanBeNull]
		internal UISprite 万与丆丂丂丑专丛丁; //Field offset: 0x48
		[CanBeNull]
		internal Renderer[] 丘丂业业丄丘下丗丈; //Field offset: 0x50
		[CanBeNull]
		internal 世世丕与丒丑丕丐丌 丟不世丆丝世丄东丝; //Field offset: 0x58
		[CanBeNull]
		internal string 不丈丐丈丐世丈丒丑; //Field offset: 0x60
		internal Nullable<float> 东丄一与丈丑七丈下; //Field offset: 0x68
		internal float 丌丈三一丒业丕丒丛; //Field offset: 0x70
		internal bool 东丟丈三丐丒丒七丈; //Field offset: 0x74
		[CanBeNull]
		internal Animation 且丞丏丗丙七不上丛; //Field offset: 0x78
		internal int 且下丟七丛丟丗下丞; //Field offset: 0x80

		public 丟丟业一万丅丁丄专() { }

	}

	[SerializeField]
	private StoreCharacterHelper _character; //Field offset: 0x50
	[SerializeField]
	private GameObject[] _hiddenWhenActive; //Field offset: 0x58
	[SerializeField]
	private Camera _characterCamera; //Field offset: 0x60
	[SerializeField]
	private Transform _placePoint; //Field offset: 0x68
	[SerializeField]
	private UIWidget _standAnchor; //Field offset: 0x70
	[SerializeField]
	private Vector2 _standOffset; //Field offset: 0x78
	[SerializeField]
	private UILabel _nicknameLabel; //Field offset: 0x80
	[SerializeField]
	private float _nicknameOffset; //Field offset: 0x88
	[SerializeField]
	private float _nicknameGap; //Field offset: 0x8C
	[SerializeField]
	private GameObject _stand; //Field offset: 0x90
	[SerializeField]
	private float _standScale; //Field offset: 0x98
	[SerializeField]
	private List<StandScaleSettings> _standScaleByAspectRatio; //Field offset: 0xA0
	[SerializeField]
	private GameObject[] _standHiddenWhenActive; //Field offset: 0xA8
	[SerializeField]
	private UISprite _leagueIconTemplate; //Field offset: 0xB0
	[SerializeField]
	private UIKitPriceBadgeApplier _cupsTemplate; //Field offset: 0xB8
	[SerializeField]
	private UIAtlas _addFriendAtlas; //Field offset: 0xC0
	[SerializeField]
	private string _addFriendSprite; //Field offset: 0xC8
	[SerializeField]
	private int _leagueIconSize; //Field offset: 0xD0
	[SerializeField]
	private int _addFriendSize; //Field offset: 0xD4
	[SerializeField]
	private float _infoGap; //Field offset: 0xD8
	[SerializeField]
	private float _addFriendGap; //Field offset: 0xDC
	private readonly 丟丟业一万丅丁丄专[] 丈丆丏丑丞丒与万丏; //Field offset: 0xE0
	private readonly HashSet<string> 三三丝丌丈且丂七上; //Field offset: 0xE8
	[CanBeNull]
	private UIWidget 丑丏丒上专三丞丞丞; //Field offset: 0xF0
	[CanBeNull]
	private Collider 业丛与丛不专丛且丒; //Field offset: 0xF8
	private Vector3 一七丈上丆丑丟丟七; //Field offset: 0x100
	private Rect 一丞丌专三丕丟东一; //Field offset: 0x10C
	private Vector3 丐一与业丗与丛东专; //Field offset: 0x11C
	private Vector3 丛专丞丕东丂丐丅七; //Field offset: 0x128
	private Vector3 丘丘不专东万七丁不; //Field offset: 0x134
	private float 不丏丙与丕丐下丕丑; //Field offset: 0x140
	private int 丒丅丐业万丟丂丒丈; //Field offset: 0x144
	private int 三丂丙不业丐丘丐且; //Field offset: 0x148
	private float 丏七丛三且下丘与丈; //Field offset: 0x14C
	[CanBeNull]
	private RenderTexture 丝七丐三丁丐东丕丙; //Field offset: 0x150
	[CanBeNull]
	private GMHCustomViewTournament 业丕丛丅丛丂业丕东; //Field offset: 0x158
	[CanBeNull]
	private UIWidget 丒丒东丆丝丝丕丄丈; //Field offset: 0x160
	private bool 丝丑丌丂丘三丅丄丈; //Field offset: 0x168
	private bool 丏丗丄三丄丌丙丑万; //Field offset: 0x169
	private 七丑丛丐丌且丅丛万 丆丏丑丄丝上东七丏; //Field offset: 0x16C

	public GMHTournamentPodiumView() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private float 一丐七业七一丘不丙() { }

	private void 一丒丝丏丗丝与世丒(GameObject 七丙丛丕丘七且丒不) { }

	private void 丁丄丏且下下丞七丝(世世丕与丒丑丕丐丌[] 专丄丁丈万丐万与且) { }

	private bool 丁丅丟丘一万丑丄不() { }

	private static bool 丂业东丌不丝万丗丈(int 下丙丘万上不丞业丟) { }

	private void 七丗业专丆丐丕丁下() { }

	private void 丄专且专三丈丝丆世() { }

	private void 丅丙丁不且万丗丟丈(string 不丟丏丑丆丄丝丛丑) { }

	private void 丅丙丐三下丌与与不() { }

	private void 丆不丛与丞上三且丄(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private static void 丈世丌丕丙七东不丛(UILabel 丑丁不丁丛不丁丑丙) { }

	private float 丈丝丆丕丈丏七三丛(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private void 丈丞丛七丅上丙下与() { }

	private void 三不下丌丞丘下丌丐(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private void 三世不丁丄不七丛丌(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private int 上万丑丕丙丟丒丘丘(int 丟专七且丂丛丞专丌) { }

	[CanBeNull]
	private 丟丟业一万丅丁丄专 上东丐七丞一丈丕丏(Vector2 丏世一世丅丛三万丗) { }

	private void 下丌丛丑丁丁一三丅(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private void 下丏不万丙丛且丈上() { }

	private bool 丌万丞丘东东东丙七() { }

	private void 丌不专丝且丅下丒下(丆丕专七专丈丑三丞 不丈丘丙丐丆丅一丆) { }

	private void 不丂与与上专一业专(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private static void 不丞一丗丆不丏业丙(Animation 万丅丙一下丁丌丑丆, float 丈七丑丅丑丆下丛丁) { }

	private void 与丞丘上东丕丛业东() { }

	private void 与丟上丒丕丝世不丞(bool 三丌丛丙业万丁不丒) { }

	[CanBeNull]
	private static Animation 丏七一丗万丆丗且丈(CharacterInterfaceV2 丛丟丛上东丑丛下丙) { }

	private static bool 丏丏丈下专上丑丅丑(GameObject[] 丗丄与丛丙丏丂不丆) { }

	private void 丏丛丆丐丞丁业丝丄(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private void 丏丞东丆丙丈丘丆丌() { }

	[CanBeNull]
	private static 世世丕与丒丑丕丐丌 丑丐与丌与业专丒丛(丂世丝下七世丆丐丝 丘丂三丕与丛东一业) { }

	private void 丑世七丆丏丂丁丅万(丕上专且丒丛世业丙 丕丛丘丟且丗丑东丒) { }

	private void 丑业七与丗丐与与丟() { }

	private void 丒不丑上丕万与丈七() { }

	private float 专丂丟丗丐三丑丁丝() { }

	private void 丗下业专丂万丕丟专() { }

	private void 丗且丝丕世专专下业(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private void 且丑丌七三丈丕与丞(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private static void 丕丈丄七丒丌丅丟与(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private static bool 丙丛不丅不东丗丞丞() { }

	private static Vector3 业丈丁丐丆丞丗丙丌(UILabel 丑丁不丁丛不丁丑丙, float 丄丘一丄丗丑且三丄) { }

	private static void 丛丌丞丘东东丒专丈(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private static bool 丛不丈丐丛丈专丂丕() { }

	private void 东丛且上三丂专丝丙(丟丟业一万丅丁丄专 丛上丞丌丑丆三丂万) { }

	private void 丝丆专丗丝丈丗丁专(UILabel 丑丁不丁丛不丁丑丙) { }

	[CanBeNull]
	private UILabel 丝丛下丁丝上丆不不() { }

	private float 丟丌丐与丙且丒丂丝(UILabel 丑丁不丁丛不丁丑丙) { }

}
