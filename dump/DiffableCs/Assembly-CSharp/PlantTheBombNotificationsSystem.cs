//Type is in global namespace

internal sealed class PlantTheBombNotificationsSystem : PGBehaviour
{
	private enum 与专专丅丁丏丄一世
	{
		Bomb = 0,
		Cutters = 1,
	}

	[SerializeField]
	private string keyTitle_LoseInRound; //Field offset: 0x50
	[SerializeField]
	private string keyTitle_WinInRound; //Field offset: 0x58
	[SerializeField]
	private string keyTitle_Draw; //Field offset: 0x60
	[SerializeField]
	private string Key_TheBombHasBeenPlanted; //Field offset: 0x68
	[SerializeField]
	private string Key_DefendThePoint; //Field offset: 0x70
	[SerializeField]
	private string Key_DefuseIt; //Field offset: 0x78
	[SerializeField]
	private string Key_PlantingABomb; //Field offset: 0x80
	[SerializeField]
	private string Key_PlantABomb; //Field offset: 0x88
	[SerializeField]
	private string Key_OnOneOfThePointsBeforeRoundEnds; //Field offset: 0x90
	[SerializeField]
	private string Key_OrStopTheEnemy; //Field offset: 0x98
	[SerializeField]
	private string Key_PreventOpponents; //Field offset: 0xA0
	[SerializeField]
	private string Key_FromPlantingABombBeforeTheRoundEnds; //Field offset: 0xA8
	[SerializeField]
	private string Key_Ally; //Field offset: 0xB0
	[SerializeField]
	private string Key_Enemy; //Field offset: 0xB8
	[SerializeField]
	private string Key_EnemiesAreDefusingTheBomb; //Field offset: 0xC0
	[SerializeField]
	private string Key_DontLetThem; //Field offset: 0xC8
	[SerializeField]
	private string Key_AlliesDefuseTheBomb; //Field offset: 0xD0
	[SerializeField]
	private string Key_ProtectThem; //Field offset: 0xD8
	[SerializeField]
	private string Key_PlantedTheBomb; //Field offset: 0xE0
	[SerializeField]
	private string Key_DefusedTheBomb; //Field offset: 0xE8
	[SerializeField]
	private string Key_ThaBombHasBeenDefused; //Field offset: 0xF0
	[SerializeField]
	private string Key_OpposingTeamHasBeenEliminated; //Field offset: 0xF8
	[SerializeField]
	private string Key_YourTeamHasBeenEliminated; //Field offset: 0x100
	[SerializeField]
	private string keyDescription_EnemyTeamDefeated; //Field offset: 0x108
	[SerializeField]
	private string keyDescription_YourTeamDefeated; //Field offset: 0x110
	[SerializeField]
	private string keyDescription_TimeIsUpBombDontPlaced; //Field offset: 0x118
	[SerializeField]
	private string keyDescription_BombDefused; //Field offset: 0x120
	[SerializeField]
	private string keyDescription_BombExploded; //Field offset: 0x128
	[SerializeField]
	private Color colBlue; //Field offset: 0x130
	[SerializeField]
	private Color colRed; //Field offset: 0x140
	[SerializeField]
	private Color colOrange; //Field offset: 0x150
	[SerializeField]
	private Color colWhite; //Field offset: 0x160
	[SerializeField]
	private GameObject startingState; //Field offset: 0x170
	[SerializeField]
	private GameObject startingStateIconBomb; //Field offset: 0x178
	[SerializeField]
	private GameObject startingStateIconCutters; //Field offset: 0x180
	[SerializeField]
	private UILabel startingStateLabel; //Field offset: 0x188
	[SerializeField]
	private UILabel startingStateSublabel; //Field offset: 0x190
	[SerializeField]
	private UISprite[] startingStateBgSprites; //Field offset: 0x198
	[SerializeField]
	private GameObject bombProcessState; //Field offset: 0x1A0
	[SerializeField]
	private GameObject bombProcessStateIconBomb; //Field offset: 0x1A8
	[SerializeField]
	private GameObject bombProcessStateIconCutters; //Field offset: 0x1B0
	[SerializeField]
	private UILabel bombProcessStateLabel; //Field offset: 0x1B8
	[SerializeField]
	private UILabel bombProcessStateSublabel; //Field offset: 0x1C0
	[SerializeField]
	private UISprite[] bombProcessStateBgSprites; //Field offset: 0x1C8
	[SerializeField]
	private GameObject bombCompletedState; //Field offset: 0x1D0
	[SerializeField]
	private GameObject bombCompletedStateIconBomb; //Field offset: 0x1D8
	[SerializeField]
	private GameObject bombCompletedStateIconCutters; //Field offset: 0x1E0
	[SerializeField]
	private UILabel bombCompletedStateLabel; //Field offset: 0x1E8
	[SerializeField]
	private UILabel bombCompletedStateSublabel; //Field offset: 0x1F0
	[SerializeField]
	private UISprite[] bombCompletedStateBgSprites; //Field offset: 0x1F8
	[SerializeField]
	private GameObject taskCompletedWithSubHeaderState; //Field offset: 0x200
	[SerializeField]
	private GameObject taskCompletedWithSubHeaderStateIconBomb; //Field offset: 0x208
	[SerializeField]
	private GameObject taskCompletedWithSubHeaderStateIconCutters; //Field offset: 0x210
	[SerializeField]
	private UILabel taskCompletedWithSubHeaderStateNickLabel; //Field offset: 0x218
	[SerializeField]
	private UITexture taskCompletedWithSubHeaderStateClanTexture; //Field offset: 0x220
	[SerializeField]
	private UILabel taskCompletedWithSubHeaderStateLabel; //Field offset: 0x228
	[SerializeField]
	private UILabel taskCompletedWithSubHeaderStateSublabel; //Field offset: 0x230
	[SerializeField]
	private UISprite[] taskCompletedWithSubHeaderStateBgSprites; //Field offset: 0x238
	[SerializeField]
	private WidgetLayout taskCompletedWithSubHeaderStateWidgetLayout; //Field offset: 0x240
	[SerializeField]
	private GameObject taskCompletedState; //Field offset: 0x248
	[SerializeField]
	private GameObject taskCompletedStateIconBomb; //Field offset: 0x250
	[SerializeField]
	private GameObject taskCompletedStateIconCutters; //Field offset: 0x258
	[SerializeField]
	private UILabel taskCompletedStateNickLabel; //Field offset: 0x260
	[SerializeField]
	private UITexture taskCompletedStateClanTexture; //Field offset: 0x268
	[SerializeField]
	private UILabel taskCompletedStateLabel; //Field offset: 0x270
	[SerializeField]
	private UISprite[] taskCompletedStateBgSprites; //Field offset: 0x278
	[SerializeField]
	private WidgetLayout taskCompletedStateWidgetLayout; //Field offset: 0x280
	[SerializeField]
	private GameObject taskCompletedWithoutNameState; //Field offset: 0x288
	[SerializeField]
	private GameObject taskCompletedWithoutNameStateIconBomb; //Field offset: 0x290
	[SerializeField]
	private GameObject taskCompletedWithoutNameStateIconCutters; //Field offset: 0x298
	[SerializeField]
	private UILabel taskCompletedWithoutNameStateLabel; //Field offset: 0x2A0
	[SerializeField]
	private UISprite[] taskCompletedWithoutNameStateBgSprites; //Field offset: 0x2A8
	[SerializeField]
	private GameObject allEliminatedState; //Field offset: 0x2B0
	[SerializeField]
	private GameObject allEliminatedStateIconBomb; //Field offset: 0x2B8
	[SerializeField]
	private GameObject allEliminatedStateIconCutters; //Field offset: 0x2C0
	[SerializeField]
	private UILabel allEliminatedStateLabel; //Field offset: 0x2C8
	[SerializeField]
	private UISprite[] allEliminatedStateBgSprites; //Field offset: 0x2D0
	[SerializeField]
	private GameObject endingState; //Field offset: 0x2D8
	[SerializeField]
	private UILabel endingStateHeadLabel; //Field offset: 0x2E0
	[SerializeField]
	private UILabel endingStateDescriptionLabel; //Field offset: 0x2E8
	[SerializeField]
	private UISprite[] endingStateBgSprites; //Field offset: 0x2F0
	private float 业丞丁丘丑丌丒丑丗; //Field offset: 0x2F8

	public PlantTheBombNotificationsSystem() { }

	private void Awake() { }

	public void ShowAlliesDefusingBomb() { }

	public void ShowAlliesSettingBomb() { }

	public void ShowAllyDefuseBomb() { }

	public void ShowBombIsPlacedDefuseIt() { }

	public void ShowBombIsPlacedProtectIt() { }

	public void ShowDontLetEnemiesSetBomb() { }

	public void ShowEnemiesDefusingBombDontLetThem() { }

	public void ShowEnemiesKilled() { }

	public void ShowEnemiesSettingBomb() { }

	public void ShowEnemyDefuseBomb() { }

	public void ShowMyTeamKilled() { }

	public void ShowResults(上下丛三东丄上下一 七丅丏不世且七丗专, int 丞丐与丏丙丕丏三丞) { }

	public void ShowSetBombOnOneOfPoints() { }

	public void ShowSetBombOrDontLetEnemiesDo() { }

	public void ShowStartMessage() { }

	private void Update() { }

	private void 丁丆丑丅一一丘丈丏(与专专丅丁丏丄一世 丕丙下丕丈世丒丒丑, string 丈丟丐与三丕丈万七, string 丅与丆丅丑与与丛丒, string 与丕丅丅丟丟丄丈下, string 专丈丈丌丏丏丘且丒) { }

	private void 七丞丕丈不下丑丁业(string 丒丘下世丆丏下丅丘, string 东七丛丕专万丂丄丂, string 与丕丅丅丟丟丄丈下, string 专丈丈丌丏丏丘且丒) { }

	private void 不丝世丙下专丁丏丂(与专专丅丁丏丄一世 丕丙下丕丈世丒丒丑, string 丈丟丐与三丕丈万七, string 丅与丆丅丑与与丛丒, string 与丕丅丅丟丟丄丈下, string 专丈丈丌丏丏丘且丒) { }

	private void 与一与丏丅丅专业丏(string 丈丟丐与三丕丈万七, string 与丕丅丅丟丟丄丈下, string 专丈丈丌丏丏丘且丒) { }

	private void 丐丝丗业丑上东丈丏() { }

	private void 且专三丗丝业丏丐丞(与专专丅丁丏丄一世 丕丙下丕丈世丒丒丑, string 丈丟丐与三丕丈万七, string 与丕丅丅丟丟丄丈下, string 专丈丈丌丏丏丘且丒) { }

	private void 世一业丆三丘不七万(与专专丅丁丏丄一世 丕丙下丕丈世丒丒丑, string 丈丟丐与三丕丈万七, string 与丕丅丅丟丟丄丈下, string 专丈丈丌丏丏丘且丒) { }

	internal void 丛三丆丐专且丏丙丁(bool 丁专丑丄丌丐丂丅丅 = false) { }

	private void 丝丄丟丑丛上世丏丂(与专专丅丁丏丄一世 丕丙下丕丈世丒丒丑, string 丈丟丐与三丕丈万七, string 丅与丆丅丑与与丛丒, string 与丕丅丅丟丟丄丈下, string 专丈丈丌丏丏丘且丒) { }

	private void 丟丈三三丟丂丁一上(与专专丅丁丏丄一世 丕丙下丕丈世丒丒丑, string 丈丟丐与三丕丈万七, string 丅与丆丅丑与与丛丒, string 与丕丅丅丟丟丄丈下, string 专丈丈丌丏丏丘且丒) { }

}
