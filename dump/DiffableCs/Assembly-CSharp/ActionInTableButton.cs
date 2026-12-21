//Type is in global namespace

public sealed class ActionInTableButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject, Boolean> <>9__49_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 业东丐上且万丑丕丐(GameObject frame, bool active) { }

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
	private int 丛世丞东丙丟丐丗七; //Field offset: 0x5C
	public UILabel scorePlayers; //Field offset: 0x60
	public UILabel countKillsPlayers; //Field offset: 0x68
	public UILabel countDeathPlayers; //Field offset: 0x70
	public UILabel placeLabel; //Field offset: 0x78
	private Vector3 不丟七七丛东丝丛七; //Field offset: 0x80
	private Vector3 上丁一丙丘丌丏丒不; //Field offset: 0x8C
	private Vector3 丛丛不东丐丝一丝三; //Field offset: 0x98
	public UILabel distanceScore; //Field offset: 0xA8
	public UILabel timeScore; //Field offset: 0xB0
	public UITexture clanTexture; //Field offset: 0xB8
	public string pixelbookID; //Field offset: 0xC0
	public string nickPlayer; //Field offset: 0xC8
	internal bool 丞丅下东专世丌丑上; //Field offset: 0xD0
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
	private readonly 业丘且丘上丞专专丄 丆丅丄丂七与丏万丑; //Field offset: 0x130
	[Space(10)]
	public MeshRenderer playerPreviewRenderer; //Field offset: 0x138
	public UITexture revengeCheckmark; //Field offset: 0x140
	public Material playerPreviewMaterial; //Field offset: 0x148
	public PixelLegendsTableAvatar playerPreviewState; //Field offset: 0x150
	public bool initialized; //Field offset: 0x158
	[SerializeField]
	private UIButton reportButton; //Field offset: 0x160
	private bool 丁丛七下东下丙丆丁; //Field offset: 0x168
	private bool 丕丞丅丁丕丙且丅丛; //Field offset: 0x169

	public ActionInTableButton() { }

	internal void OnClick() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	public void SetPlace(int 丅东下七世丛丞万七) { }

	public void ShowPlaceAndPlus(bool 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	private void Update() { }

	public void UpdateAddState() { }

	public void UpdateState(bool 世丙丑丆丅丌万丟下, bool 丘丑丕上丅且丞丘丌 = false, bool 丆业丘与万下专万丗 = false, int 专七不七丄丂丛丄丞 = 0, string 不专丆万丅丂丌三丏 = "", string 丛丗丁丙丈一业一丈 = "", string 丘丗丕丌七丂丑丂与 = "", string 万丂丅丈世丏业丌东 = "", int 世与不七丅丑丌与丞 = 1, Texture 三丐丞下丒下与丑丒 = null, string 丑丛丐一丛不丒丅下 = "", bool 专丘丘与丆下三下业 = false, Texture 万丈丈东丄丒世专世 = null, bool 万丘与一丛丆世丒下 = false, bool 丅一丒丛万三丝上丁 = false, bool 且与丄世万专丕万丅 = false, 丁丄丆丙丑下上丈三 东丝世与丌丂万下丅 = 0, bool 丒与世丟一东上丗东 = false, bool 丒丐丈丕丁丈与丁丌 = false, int 东丟三与丛丝丒三丁 = 0) { }

	private void 丅业丂上七丁东丞世(string 丝丑七丌万丁丆七丏) { }

	private bool 丐丙丐七丑上丙丐丙() { }

	private void 丒丙丝上世丟丙丏丑() { }

	private void 且丒东不专丗世业一(bool 丒丐丈丕丁丈与丁丌, int 专七不七丄丂丛丄丞) { }

	private void 东丑丒丕丏丟丑丌丆() { }

	private void 丞丞丑丙七丘丌丌丐(Texture 万丈丈东丄丒世专世) { }

}
