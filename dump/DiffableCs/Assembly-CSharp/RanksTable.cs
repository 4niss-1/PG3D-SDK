//Type is in global namespace

public class RanksTable : MonoBehaviour
{
	private const int 丆不下丈丁专专丅东; //Field offset: 0x0
	private const int 三且万丂专丅七丈丆; //Field offset: 0x0
	private const int 七三且丏丙丌丂万且; //Field offset: 0x0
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
	private Vector3 丕七丏下丐丗丈东丞; //Field offset: 0x1B8
	private Vector3 丗丆丏丌业丏与丑丕; //Field offset: 0x1C4
	private Vector3 丘丂丘且世丗丐丏丙; //Field offset: 0x1D0
	private Vector3 下七一七丞丆丘丅一; //Field offset: 0x1DC
	private List<NetworkStartTable> 丞丂丆丑丁丘专丕丕; //Field offset: 0x1E8
	private List<NetworkStartTable> 世下丛下与丘丁东丝; //Field offset: 0x1F0
	private List<NetworkStartTable> 丈丅不丒丙丂丛丛业; //Field offset: 0x1F8
	private List<NetworkStartTable> 丁丘七丗丟丞上丞专; //Field offset: 0x200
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
	private bool 丛丅丑丄东业丞与丙; //Field offset: 0x260
	private string 丐专下丟丅三丂丁下; //Field offset: 0x268
	private bool 丌下丕丘丒丑丘万业; //Field offset: 0x270
	public int totalBlue; //Field offset: 0x274
	public int totalRed; //Field offset: 0x278
	public int sumBlue; //Field offset: 0x27C
	public int sumRed; //Field offset: 0x280
	private Vector3 丁东丕丗丅丘丛丗上; //Field offset: 0x284
	private Vector3 上世丑丐丟丗不三丕; //Field offset: 0x290
	private bool 不东业丑丐丅东丁七; //Field offset: 0x29C

	public RanksTable() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	private void Start() { }

	private void Update() { }

	internal void 一上丆且丙丒丟丐丒(int 丘丟丙丗丅丐东三丏) { }

	private void 丁一东丕丝丟丅丄丂() { }

	private void 丄与专丄丙丞三丅万() { }

	internal void 丄丒丙专丕丕世下丑(bool 丟丁丈世丒丌上世丄, int 丞与专上七丒丝丆上 = 0) { }

	private void 丅丈与专与丌丏丝丕(ActionInTableButton 丑丈丈丂丄丟东丁丄, 丅一三丝丅丗丅不三 丅丕丐丏丌丏丌与丙, int 丟丕丈业专丗丛丙专 = 0) { }

	private void 丅丌且丏丐丏丟丐丗() { }

	internal void 丆三丌丑丅不丗七丝(bool 丟丁丈世丒丌上世丄) { }

	private void 丈丗丌丛丑丆且丝丑(bool 不业丁丏丞丕丏丆丆 = false) { }

	private void 三丁丛丐丄丟丞丒专(UILabel[] 丈丗一下且且与专丂, string 丄丏丈不丆丆东丝丘) { }

	private void 三丄丟不丏丅东丂三(ActionInTableButton 丑丈丈丂丄丟东丁丄, NetworkStartTable 丂下与丞丏丟三且业, int 业东且东下业丐东丛, int 丟丕丈业专丗丛丙专 = 0) { }

	private void 三丐与不丄专丙七丐() { }

	private bool 上下七不不丂丂丗丌() { }

	private void 上丌万丕丛万专且且() { }

	private void 下丒丌丒不万丙丗丐(bool 不业丁丏丞丕丏丆丆 = false) { }

	private void 下丕万丛与丐丆不丐() { }

	private void 与与丁丗丈丐丗业丌() { }

	private void 丐丅丈丙丛业且丙丆(bool 不业丁丏丞丕丏丆丆 = false) { }

	private void 丐万业丁万丑丌丂丘(bool 不业丁丏丞丕丏丆丆 = false) { }

	private void 丗丂丞不东丞与与丅() { }

	private void 丕丆丅丞丛一丂丌丁(bool 不业丁丏丞丕丏丆丆 = false) { }

	internal void 丕下丑丙下丞业东丗() { }

	private void 世且与丏三丝丄不丁() { }

	private void 业丘一丌丅丛七丈丆(bool 不业丁丏丞丕丏丆丆 = false) { }

	private void 东丌一东不丅专业丅(bool 不业丁丏丞丕丏丆丆 = false) { }

	private void 丝丙丆万丙七丞丄丒(bool 不业丁丏丞丕丏丆丆 = false) { }

	private void 丝东丆丑丂丏丞丗丝(bool 不业丁丏丞丕丏丆丆 = false) { }

}
