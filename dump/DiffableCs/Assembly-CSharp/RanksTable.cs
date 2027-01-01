//Type is in global namespace

public class RanksTable : MonoBehaviour
{
	private const int 丏上业丐与与丘下东; //Field offset: 0x0
	private const int 丙与丌且丗丗丙三丂; //Field offset: 0x0
	private const int 丐不东三丒丁丏专丟; //Field offset: 0x0
	[SerializeField]
	private NetworkStartTableNGUIController _networkStartTableNGUIController; //Field offset: 0x20
	public GameObject panelRanks; //Field offset: 0x28
	public GameObject panelRanksTeam; //Field offset: 0x30
	public GameObject panelRanksTeamDuel; //Field offset: 0x38
	public GameObject tekPanel; //Field offset: 0x40
	public GameObject panelRanksBattleRoyale; //Field offset: 0x48
	public GameObject panelRanksBattleRoyaleList; //Field offset: 0x50
	public GameObject panelRanksDungeons; //Field offset: 0x58
	public GameObject panelRanksScroll; //Field offset: 0x60
	public GameObject panelRanksArmRace; //Field offset: 0x68
	public GameObject panelRanksPlantTheBomb; //Field offset: 0x70
	[SerializeField]
	internal MutationTable panelRanksMutation; //Field offset: 0x78
	[SerializeField]
	internal PixelLegendsTable panelRanksPixelLegends; //Field offset: 0x80
	[SerializeField]
	internal HoldPositionsLargeTable panelRanksHoldPositionsLarge; //Field offset: 0x88
	[SerializeField]
	internal PixelLegendsTable panelRanksPumpkinHunting; //Field offset: 0x90
	public GameObject modePC1; //Field offset: 0x98
	public GameObject modeFC1; //Field offset: 0xA0
	public GameObject modeTDM1; //Field offset: 0xA8
	public GameObject modeSiege; //Field offset: 0xB0
	public ImposterRoomSettings imposterRoomSettingsPanel; //Field offset: 0xB8
	public ActionInTableButton[] playersButtonsDeathmatch; //Field offset: 0xC0
	public ActionInTableButton[] playersButtonsTeamFight; //Field offset: 0xC8
	public ActionInTableButton[] playersButtonsTeamDuel; //Field offset: 0xD0
	public ActionInTableButton[] playersButtonsBattleRoyale; //Field offset: 0xD8
	public ActionInTableButton[] playersButtonsArmRace; //Field offset: 0xE0
	public ActionInTableButton[] playersButtonsPlantTheBomb; //Field offset: 0xE8
	public ActionInTableButton[] playersButtonsMutation; //Field offset: 0xF0
	public DungeonTableItem[] playersButtonsDungeons; //Field offset: 0xF8
	public UILabel[] totalBlueTeam; //Field offset: 0x100
	public UILabel[] totalRedTeam; //Field offset: 0x108
	public UILabel[] totalBlueTeamDuel; //Field offset: 0x110
	public UILabel[] totalRedTeamDuel; //Field offset: 0x118
	public UILabel[] totalBlueTeamPlantTheBomb; //Field offset: 0x120
	public UILabel[] totalRedTeamPlantTheBomb; //Field offset: 0x128
	public UILabel teamOneLabel; //Field offset: 0x130
	public UILabel teamTwoLabel; //Field offset: 0x138
	public UILabel teamDuelOneLabel; //Field offset: 0x140
	public UILabel teamDuelTwoLabel; //Field offset: 0x148
	public UILabel plantTheBombTeamOneLabel; //Field offset: 0x150
	public UILabel plantTheBombTeamTwoLabel; //Field offset: 0x158
	public GameObject teamOneWinner; //Field offset: 0x160
	public GameObject teamTwoWinner; //Field offset: 0x168
	public GameObject teamDuelOneWinner; //Field offset: 0x170
	public GameObject teamDuelTwoWinner; //Field offset: 0x178
	public GameObject plantTheBombTeamOneWinner; //Field offset: 0x180
	public GameObject plantTheBombTeamTwoWinner; //Field offset: 0x188
	public GameObject plantTheBombChangeSidesLabelObject; //Field offset: 0x190
	public UILabel revBlueScore; //Field offset: 0x198
	public UILabel revBlueKills; //Field offset: 0x1A0
	public UILabel revRedLvl; //Field offset: 0x1A8
	public UILabel revRedNick; //Field offset: 0x1B0
	private Vector3 丁丈与上与丒东专东; //Field offset: 0x1B8
	private Vector3 丐与丗丌丂丝丂专与; //Field offset: 0x1C4
	private Vector3 丏丒丌丐丂三丞且丛; //Field offset: 0x1D0
	private Vector3 丝丈且丙丙丘丟与丁; //Field offset: 0x1DC
	private List<NetworkStartTable> 丅一丑丗丟丆且丞丒; //Field offset: 0x1E8
	private List<NetworkStartTable> 丛丑丅丛东丛丁丛丒; //Field offset: 0x1F0
	private List<NetworkStartTable> 东不丝丆七一三丒丘; //Field offset: 0x1F8
	private List<NetworkStartTable> 丝丒丑世丘丘丕与业; //Field offset: 0x200
	public bool isShowRanks; //Field offset: 0x208
	public bool isShowTableWin; //Field offset: 0x209
	public GameObject revengeContainer; //Field offset: 0x210
	public bool isShowOldRanks; //Field offset: 0x218
	public ActionInTableButton playerButtonItemInScroll; //Field offset: 0x220
	public List<ActionInTableButton> playerButtonsInScroll; //Field offset: 0x228
	public UIScrollView playersScroll; //Field offset: 0x230
	public UIGrid playersGrid; //Field offset: 0x238
	public ActionInTableButton playerButtonItemInScrollTableScroll; //Field offset: 0x240
	public List<ActionInTableButton> playerButtonsInScrollTableScroll; //Field offset: 0x248
	public UIScrollView playersScrollTableScroll; //Field offset: 0x250
	public UIGrid playersGridTableScroll; //Field offset: 0x258
	private bool 一丝上一不丛丛一丕; //Field offset: 0x260
	private string 丒丗上丝丅一丑丕丈; //Field offset: 0x268
	private bool 丈丟丐丒丏丂下且丆; //Field offset: 0x270
	public int totalBlue; //Field offset: 0x274
	public int totalRed; //Field offset: 0x278
	public int sumBlue; //Field offset: 0x27C
	public int sumRed; //Field offset: 0x280
	private Vector3 丝专丆不专丏七丝丟; //Field offset: 0x284
	private Vector3 与丅万丆丒丄专专丌; //Field offset: 0x290
	private bool 丞丌丌且丅七业一丌; //Field offset: 0x29C

	public RanksTable() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	private void Start() { }

	private void Update() { }

	private void 丁丐丝万丗上不丄三() { }

	private void 丁丑丐丌丐与一丆丂() { }

	private void 丂丕丌丐丏丙丕丄丛(bool 丛丐丛丁三丂丙丌丄 = false) { }

	private void 丈业丏丁丙且丒丛丅(ActionInTableButton 丟丝丛上丑不丛丒业, NetworkStartTable 不丄与七丛一丙丕东, int 东丘丗丗丆丕丅丒上, int 丅丆不丙丈丘七专丐 = 0) { }

	private void 三且丝丐丒丕丞丐丁() { }

	private void 上三上下丅且丝丁丘() { }

	private void 下业且丅丛丑丛丙三(bool 丛丐丛丁三丂丙丌丄 = false) { }

	private void 丌与丑专丑丞丕上丝() { }

	private void 丌丒下丂丟丈丑丆一(bool 丛丐丛丁三丂丙丌丄 = false) { }

	private bool 丌丘丄世丞且不不一() { }

	private void 与不专丙丝业专丟丄() { }

	private void 丑丅丌丏丘丛丐丄专(bool 丛丐丛丁三丂丙丌丄 = false) { }

	private void 专丅丆丒丏世业专丐() { }

	internal void 丗丘丁丈丌丐东业丈(int 丗专且万上丑万丗世) { }

	internal void 且丞丐上丘丘丅专七() { }

	internal void 丕丅丆丂上丘丒丄丅(bool 业专丅专丂丙丘丁丐) { }

	private void 丘且丞丘丁丌丆丁丈(bool 丛丐丛丁三丂丙丌丄 = false) { }

	private void 丘丙丏业丝丘七丐世() { }

	internal void 丙下专一丂丁丂丞不(bool 业专丅专丂丙丘丁丐, int 且丌下一业丐三一丝 = 0) { }

	private void 丙丏七丘丗专与丕一(UILabel[] 丕一下丏业专七丄丄, string 丘业丙丅丙丆丏三丐) { }

	private void 业丅一丌丘一丟丟一() { }

	private void 业不丕丂丘与与丄丟(bool 丛丐丛丁三丂丙丌丄 = false) { }

	private void 东丈七一丗丞丟万三(bool 丛丐丛丁三丂丙丌丄 = false) { }

	private void 东丐专与丅丆丆丌丂(ActionInTableButton 丟丝丛上丑不丛丒业, 专与丂不丞丘丅丅丒 丈丅丆丌丄一世三丘, int 丅丆不丙丈丘七专丐 = 0) { }

	private void 丞七与丅不丆丏丗丏(bool 丛丐丛丁三丂丙丌丄 = false) { }

	private void 丞丐三丙丛不与且丁(bool 丛丐丛丁三丂丙丌丄 = false) { }

}
