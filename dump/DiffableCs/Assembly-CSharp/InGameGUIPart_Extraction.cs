//Type is in global namespace

internal sealed class InGameGUIPart_Extraction : InGameGUIPartContainer
{
	internal struct 与丌专下与丐丒世上
	{
		public float 丒丕东不不丂丒丄丁; //Field offset: 0x0
		public float 丆丁业七丄丕丘世且; //Field offset: 0x4
		public int 业丛丕下一业丒丞丂; //Field offset: 0x8
		public bool 与丒七专丘与丌丛丐; //Field offset: 0xC
		public bool 丛一且丞丄丑且万东; //Field offset: 0xD

		public 与丌专下与丐丒世上(int 业丟丐专下丈丟丌丑 = 0, bool 七丘世丞三丙丟丕与 = false, float 丂丅丘丕丆不丛丘万 = 0, float 丅与丄丑丌不丑不丟 = 0, bool 丁丑不下丗与与世丆 = false) { }

	}

	private const float 世丕与下丂丕不七与; //Field offset: 0x0
	public GameObject messageObject_onMatchStart; //Field offset: 0x28
	public GameObject messageObject_onMatchStartOutro; //Field offset: 0x30
	public GameObject messageObject_evacuationStart; //Field offset: 0x38
	[SerializeField]
	private GameObject evacuationStart_step1; //Field offset: 0x40
	[SerializeField]
	private GameObject evacuationStart_step2; //Field offset: 0x48
	[SerializeField]
	private GameObject evacuationOnPointHolder; //Field offset: 0x50
	[SerializeField]
	private GameObject evacuationOutsidePointHolder; //Field offset: 0x58
	public GameObject messageObject_evacuationRun; //Field offset: 0x60
	public GameObject messageObject_bossAppeared; //Field offset: 0x68
	public GameObject messageObject_bossHpHolder; //Field offset: 0x70
	public UIProgressBar bossHpBar; //Field offset: 0x78
	public GameObject messageObject_briefing; //Field offset: 0x80
	public GameObject messageObject_wanted; //Field offset: 0x88
	public GameObject messageObject_onEvacZone; //Field offset: 0x90
	public GameObject endMatchHolder; //Field offset: 0x98
	public GameObject messageObject_youMadeItAndTookPortalium; //Field offset: 0xA0
	public UILabel portaliumCountMadeItLabel; //Field offset: 0xA8
	public GameObject messageObject_youDidNotGetOut; //Field offset: 0xB0
	public UILabel playersLeftLabel; //Field offset: 0xB8
	public UILabel timeLeftLabel; //Field offset: 0xC0
	public GameObject iconTimer; //Field offset: 0xC8
	public GameObject iconEvacuation; //Field offset: 0xD0
	public UILabel evacuationTimeLeftLabel; //Field offset: 0xD8
	public GameObject holderTotalScore; //Field offset: 0xE0
	public UILabel scoreLabel; //Field offset: 0xE8
	public GameObject messageObject_onScoreIncrease; //Field offset: 0xF0
	public SimpleTweenePlayer messageObject_onScoreIncreaseTween; //Field offset: 0xF8
	public GameObject holderExtractionObjectiveProgress; //Field offset: 0x100
	public UISprite healthMainBar; //Field offset: 0x108
	public UISprite healthTakeHealBar; //Field offset: 0x110
	public UISprite healthTakeDamageBar; //Field offset: 0x118
	public UISprite armorMainBar; //Field offset: 0x120
	public UISprite armorTakeHealBar; //Field offset: 0x128
	public UISprite armorTakeDamageBar; //Field offset: 0x130
	public GameObject multiplicatorLayoutHolder; //Field offset: 0x138
	public GameObject timesInfoHolder; //Field offset: 0x140
	public ExtractionMultiplicatorUpgradeFillBar[] multiplicatorUpgradeFillBars; //Field offset: 0x148
	public ExtractionMultiplicatorUpgradeFillEffect[] multiplicatorUpgradeFillEffects; //Field offset: 0x150
	public UILabel wantedLevelLabel; //Field offset: 0x158
	public UILabel portaliumProgressBarLabel; //Field offset: 0x160
	public GameObject portaliumProgressBarHolderGather; //Field offset: 0x168
	public GameObject portaliumProgressBarHolderOpened; //Field offset: 0x170
	public GameObject holderHaunted; //Field offset: 0x178
	private bool 丑丗丌丌东丒万丈丛; //Field offset: 0x180
	public Dictionary<GameObject, 与丌专下与丐丒世上> messagesBase; //Field offset: 0x188
	[SerializeField]
	private GameObject healthBarHolder; //Field offset: 0x190
	[SerializeField]
	private GameObject armorBarHolder; //Field offset: 0x198
	private float 丐丛业丄下丄丏丁丒; //Field offset: 0x1A0
	private float 丝丏一丙丅丏丌东丙; //Field offset: 0x1A4
	[SerializeField]
	private GameObject healthBarHDamage; //Field offset: 0x1A8
	[SerializeField]
	private GameObject healthBarHHeal; //Field offset: 0x1B0
	private float 丙丂丟下丙一丞丐且; //Field offset: 0x1B8
	private float 丝下丘丅业七丝丑丆; //Field offset: 0x1BC
	[SerializeField]
	private GameObject armorBarHDamage; //Field offset: 0x1C0
	[SerializeField]
	private GameObject armorBarHHeal; //Field offset: 0x1C8
	public float barsChangeTime; //Field offset: 0x1D0

	public InGameGUIPart_Extraction() { }

	private void Awake() { }

	public void HideAllMessages() { }

	public void SetBossHpFill(float 丅丞丅东丂且丑丂丘) { }

	public void ShowMessageBossHp(bool 世丐丏丛东丈丒与万 = true) { }

	public void ShowMessageBossSpawn() { }

	public void ShowMessageBriefing(bool 世丐丏丛东丈丒与万 = true, float 东世丂丗丄丏丁不丝 = 3) { }

	public void ShowMessageEvacuationStart(bool 丟丕丝丏丏丞一世七 = true) { }

	public void ShowMessageLose() { }

	public void ShowMessageOnEvacuationZone(bool 世丐丏丛东丈丒与万 = true) { }

	public void ShowMessageOnMatchStart() { }

	public void ShowMessageOnScoreIncrease() { }

	public void ShowMessageWanted() { }

	public void ShowMessageWin(string 三且丟丐丏世丅东业) { }

	public void ShowTotalScoreHolder(bool 世丐丏丛东丈丒与万 = true) { }

	public void ShowWorldMap(bool 丟丕丝丏丏丞一世七) { }

	private void Start() { }

	private void Update() { }

	private void 丈上世万下丆丘丕丆() { }

	internal void 上丕东丙三丌丟丌下() { }

	private void 与业丄不丌丕与丄丂() { }

	private void 丐丐且丘丛专丐不不() { }

	private void 丕丗丅丐丗丁东丈丐() { }

	private void 业丑万业不丟丛三丂(GameObject 丕丘丞丁丈业世丏丑, bool 丟丕丝丏丏丞一世七, float 丛不丙丗丅丟丅且不 = 3, float 丕丛丅丏丟且丛丏丗 = 0) { }

	private void 业丛丁丛七七不丛专() { }

}
