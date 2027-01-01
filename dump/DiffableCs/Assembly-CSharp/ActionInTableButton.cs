//Type is in global namespace

public sealed class ActionInTableButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject, bool> <>9__49_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丛丐一丅丒丙丄世丐(GameObject frame, bool active) { }

	}

	[SerializeField]
	private GameObject plusButton; //Field offset: 0x20
	[SerializeField]
	private UIButton buttonScript; //Field offset: 0x28
	public LikeButtonHandler likeButton; //Field offset: 0x30
	public UILabel rankLabel; //Field offset: 0x38
	public GameObject check; //Field offset: 0x40
	public UILabel namesPlayers; //Field offset: 0x48
	public Vector3 defaultNameLabelPos; //Field offset: 0x50
	private int 丑丅丛一且丁一专丞; //Field offset: 0x5C
	public UILabel scorePlayers; //Field offset: 0x60
	public UILabel countKillsPlayers; //Field offset: 0x68
	public UILabel countDeathPlayers; //Field offset: 0x70
	public UILabel placeLabel; //Field offset: 0x78
	private Vector3 世七丞丁丗丑业丁丅; //Field offset: 0x80
	private Vector3 丐三万丕丞丙丗七丒; //Field offset: 0x8C
	private Vector3 且丒丈下丐丌丝万丌; //Field offset: 0x98
	public UILabel distanceScore; //Field offset: 0xA8
	public UILabel timeScore; //Field offset: 0xB0
	public UITexture clanTexture; //Field offset: 0xB8
	public string pixelbookID; //Field offset: 0xC0
	public string nickPlayer; //Field offset: 0xC8
	internal bool 丏丑丝三且世丑与丌; //Field offset: 0xD0
	[SerializeField]
	internal NetworkStartTableNGUIController networkStartTableNGUIController; //Field offset: 0xD8
	public bool isMine; //Field offset: 0xE0
	public GameObject isMineSprite; //Field offset: 0xE8
	public GameObject isTeammateSprite; //Field offset: 0xF0
	public GameObject playerDisconnected; //Field offset: 0xF8
	public GameObject oddPanel; //Field offset: 0x100
	[Header("Subscription indication")]
	public GameObject subscriptionBackground; //Field offset: 0x108
	public GameObject subscriptionLeftSide; //Field offset: 0x110
	public GameObject subscriptionRightSide; //Field offset: 0x118
	[Header("Tournament frame: 1st, 2nd, 3rd place")]
	public GameObject[] tournamentFrames; //Field offset: 0x120
	[SerializeField]
	private UITexture _avatarTexture; //Field offset: 0x128
	private readonly 丘丆丏丘丌东丟丆丛 东万三丞丌与世丒丒; //Field offset: 0x130
	[Space(10)]
	public MeshRenderer playerPreviewRenderer; //Field offset: 0x138
	public UITexture revengeCheckmark; //Field offset: 0x140
	public Material playerPreviewMaterial; //Field offset: 0x148
	public PixelLegendsTableAvatar playerPreviewState; //Field offset: 0x150
	public bool initialized; //Field offset: 0x158
	[SerializeField]
	private UIButton reportButton; //Field offset: 0x160
	private bool 上不七丟丆丏丁丒三; //Field offset: 0x168
	private bool 丘丗丌且下丒丌丟丘; //Field offset: 0x169

	public ActionInTableButton() { }

	internal void OnClick() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	public void SetPlace(int 万七丆丛丅世且万不) { }

	public void ShowPlaceAndPlus(bool 丁丗世下七丒丑丏丒) { }

	private void Start() { }

	private void Update() { }

	public void UpdateAddState() { }

	public void UpdateState(bool 丗丗七丕万丗丄丞丂, bool 三丟上丌上专丝丗不 = false, bool 下丐丞丗一丛且丑丈 = false, int 丛丅丕丝丞丑一丈丛 = 0, string 丌与丈下丝丗业丆丂 = "", string 丐世丑丈一东丗业七 = "", string 丏丛丌丆丛丟丗丅丌 = "", string 丘上丏一万丆且丐世 = "", int 丆且万一丛丛丏一丞 = 1, Texture 东且丐丆不丞丗丁丕 = null, string 下业丗丂丈三丅丆丁 = "", bool 七且丛业丝丏丑丘丒 = false, Texture 世丈丟丞丗上与丐丗 = null, bool 丝丑上丄上三丗万下 = false, bool 万丌丗东丑丙丅丒丂 = false, bool 业七丐丒丘丘丝丕丂 = false, 丅丈丏业专丑丕业丙 丄下下世专东丈丂丗 = 0, bool 丑业七丆不丝东世业 = false, bool 一丈丂七丘丌丗丗万 = false, int 与业专丝丟丅丆丆丘 = 0) { }

	private void 丄丙一与下丛丝下业(bool 一丈丂七丘丌丗丗万, int 丛丅丕丝丞丑一丈丛) { }

	private bool 丏专丞丝上丞业专丕() { }

	private void 专一丞且丏世世丗丝(string 专业丙东丑七万且丕) { }

	private void 丗不专业丑丝世丏丅(Texture 世丈丟丞丗上与丐丗) { }

	private void 世业丁丝丝丒业丝丈() { }

	private void 丝丐丙丆丁业丗丟世() { }

}
