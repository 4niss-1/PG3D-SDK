//Type is in global namespace

internal sealed class GMHTournamentPodiumView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<专丁丆三世丆丄丆丝, Boolean> <>9__55_0; //Field offset: 0x8
		public static Func<专丁丆三世丆丄丆丝, String> <>9__55_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 与丘丟丕一丅七业丏(专丁丆三世丆丄丆丝 e) { }

		internal string 东丞丌专丝丛上丂丌(专丁丆三世丆丄丆丝 e) { }

	}

	private sealed class 丌丐丒丆丂丈下丂专
	{
		internal GameObject 丈七丒丛丒七一万丆; //Field offset: 0x10
		internal CharacterView 丒丐丒世下万丐丂业; //Field offset: 0x18
		internal Collider 下下丞丐丐丗丕丙丌; //Field offset: 0x20
		[CanBeNull]
		internal UILabel 丐丙丂丄不三与丆且; //Field offset: 0x28
		[CanBeNull]
		internal GameObject 丁丈丒不东丟丗丏丄; //Field offset: 0x30
		[CanBeNull]
		internal UISprite 丝与丄七丙不丐三一; //Field offset: 0x38
		[CanBeNull]
		internal UIKitPriceBadgeApplier 丘丒丅业丙丗丌丘业; //Field offset: 0x40
		[CanBeNull]
		internal UISprite 丟万业丟且专下三丐; //Field offset: 0x48
		[CanBeNull]
		internal Renderer[] 世丅上世丒丙丐丐丐; //Field offset: 0x50
		[CanBeNull]
		internal 专丁丆三世丆丄丆丝 且下丛世丄下丞丏上; //Field offset: 0x58
		[CanBeNull]
		internal string 丕东上丆不丘丒一丄; //Field offset: 0x60
		internal Nullable<Single> 丌丄业丑与专下丐上; //Field offset: 0x68
		internal float 世世丌丌下不丝三不; //Field offset: 0x70
		internal bool 业下丕丂丄丘世丅丙; //Field offset: 0x74
		[CanBeNull]
		internal Animation 业丄丛丄丒丁丕上丆; //Field offset: 0x78
		internal int 七丕丙东丟丙丄业万; //Field offset: 0x80

		public 丌丐丒丆丂丈下丂专() { }

	}

	[CompilerGenerated]
	private sealed class 丗万专丕丕与三丟七
	{
		public HashSet<String> ids; //Field offset: 0x10
		public Func<String, Boolean> <>9__2; //Field offset: 0x18

		public 丗万专丕丕与三丟七() { }

		internal bool 丏丒七不丘丛丄不上(string id) { }

	}

	[CompilerGenerated]
	private sealed class 丘东上丄丘丄丆丞丐
	{
		public GMHTournamentPodiumView <>4__this; //Field offset: 0x10
		public 丌丐丒丆丂丈下丂专 leader; //Field offset: 0x18

		public 丘东上丄丘丄丆丞丐() { }

		internal void 丞丗丙丞世东上丒丒(GameObject _) { }

	}

	[CompilerGenerated]
	private sealed class 丛丄下丟丄丛丗丙丘
	{
		public RaycastHit hit; //Field offset: 0x10

		public 丛丄下丟丄丛丗丙丘() { }

		internal bool 丁东且丆丐且丗专丙(丌丐丒丆丂丈下丂专 l) { }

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
	private GameObject[] _standHiddenWhenActive; //Field offset: 0x98
	[SerializeField]
	private UISprite _leagueIconTemplate; //Field offset: 0xA0
	[SerializeField]
	private UIKitPriceBadgeApplier _cupsTemplate; //Field offset: 0xA8
	[SerializeField]
	private UIAtlas _addFriendAtlas; //Field offset: 0xB0
	[SerializeField]
	private string _addFriendSprite; //Field offset: 0xB8
	[SerializeField]
	private int _leagueIconSize; //Field offset: 0xC0
	[SerializeField]
	private int _addFriendSize; //Field offset: 0xC4
	[SerializeField]
	private float _infoGap; //Field offset: 0xC8
	[SerializeField]
	private float _addFriendGap; //Field offset: 0xCC
	private readonly 丌丐丒丆丂丈下丂专[] 丂丙丌丁丒丒丟丘丕; //Field offset: 0xD0
	private readonly HashSet<String> 下丏丗丒丘丗且上丄; //Field offset: 0xD8
	[CanBeNull]
	private UIWidget 丁丐丂丛业不下丝丌; //Field offset: 0xE0
	[CanBeNull]
	private Collider 丛世三丒丆丈丏丄三; //Field offset: 0xE8
	private Vector3 丑与专丂且业丁丅丕; //Field offset: 0xF0
	private Rect 丄丁丗丌丗丒一不丞; //Field offset: 0xFC
	private Vector3 丈丗专万丂万丑专东; //Field offset: 0x10C
	private int 丞丈与丂上丂下丝丗; //Field offset: 0x118
	private int 东丝丑三丟丟三下丆; //Field offset: 0x11C
	private float 丈三东万丘与下丗丁; //Field offset: 0x120
	[CanBeNull]
	private RenderTexture 丐且丏丄丟丐丅万专; //Field offset: 0x128
	[CanBeNull]
	private GMHCustomViewTournament 丒丆丕与丅业丄丐世; //Field offset: 0x130
	[CanBeNull]
	private UIWidget 丁丁丏丑丛丗业丄丁; //Field offset: 0x138
	private bool 丙丛丐丆丐业且丏丕; //Field offset: 0x140
	private bool 且三丙丑三丅丐丐丌; //Field offset: 0x141
	private 丄下丛丞丈丄丐丙一 丘丆丄丗丄丐丆与三; //Field offset: 0x144

	public GMHTournamentPodiumView() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 一丘丁一丕一丒上丑(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

	private bool 丁世丙一万丟上不万() { }

	private static void 丁丞丟与与七一丞丛(UILabel 丐丒丆专上丄丅丘丗) { }

	private static bool 丁丟一丁丑丘丒下丌(GameObject[] 世丟丞丝三丝丗丁丆) { }

	[CanBeNull]
	private static Animation 七丈下丆丁丁业世东(CharacterInterfaceV2 丝丑不丟专且七万下) { }

	private void 丄丅丈且不丑丕业且() { }

	[CanBeNull]
	private UILabel 丄万丙七丁丛下下与() { }

	private float 丄且丛万丞三丕丙丑() { }

	private void 丅丈丈专丂丐丕与丌(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

	private static bool 丅丑丕一丆世上且丝(int 丅丕丟丒丏丐上丘丑) { }

	private void 丅世丁丂丐丗丏世三() { }

	private void 丆上丅丕与丑与丕业() { }

	private static void 丆丒七不万世丄丟丙(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

	private void 万不丄丕丅业丟丛且(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

	private static bool 丈三专丆东上下丌丕() { }

	[CanBeNull]
	private 丌丐丒丆丂丈下丂专 丈业上丆丐七丛丞专(Vector2 业丆丟丏万不丈丈一) { }

	private static Vector3 三丕上丏丆丙丙一丝(UILabel 丐丒丆专上丄丅丘丗, float 下丅三丑丅丙丛与世) { }

	[CanBeNull]
	private static 专丁丆三世丆丄丆丝 上丈与专丌上丆丘七(丟丅丒丄丆丟丏丄万 且丈丂下万专丆丅丅) { }

	private void 上丌丗丄世不东丞丗() { }

	private void 上丐丅丐丄丑丁丛丙() { }

	private void 上丘丏丌丆丄丞丛丘(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

	private void 下七丈三丞一丝业丅(与丌上万丆七丙且丂 丗丐一丕丏丌丕且丐) { }

	private void 下丅且丈不且丛丐丙(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

	private void 下丘丈丐且丏丅丙丝(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

	private void 丌东东万七丂丏东丅() { }

	private bool 丌丟业丞与下下七丈() { }

	private void 与东世三与丞丒三东(bool 东三丅东丂下丐与世) { }

	private void 丏万下与丟丙世丌丌(东与不上丑丕专一丛 丂丆与丆与丞世丂丌) { }

	private void 丒丆丆七丄三丛丕且() { }

	private void 丒不东丑丈一且与与(专丁丆三世丆丄丆丝[] 丝丈丒丘丙丏丏丂下) { }

	private void 丒丑业与万丈与七丐(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

	private float 且七丄一丕丄三丈丙(UILabel 丐丒丆专上丄丅丘丗) { }

	private void 且丙丘丕七丆丄与丗(string 丅丐丝与一丌丛丑丒) { }

	private static void 丕丈丕与丙丘业丄且(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

	private static bool 丕丟丆丗万七丝且丞() { }

	private void 丙丅业丆下东不丑丛() { }

	private void 业丟且丌丝丑丁丑丄(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

	private void 东三丆丗丂丛丟七丝(GameObject 东丂东下丂与下丂与) { }

	private void 丝丄七万下下丛一业() { }

	private static void 丟丄业且丞世下且丙(Animation 丝上上丑丝丏业丆与, float 业丝丛上万世丙丅丝) { }

	private float 丟丏业三三丐三东下(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

	private void 丟丒丒丒丒丘丕丏丐(丌丐丒丆丂丈下丂专 不东下丁丁七世世上) { }

}
