//Type is in global namespace

internal sealed class InGameGUIPart_Extraction : InGameGUIPartContainer
{
	public struct 上丁丅丟丂丏丄丂丅
	{
		public float 丐丅丑丂丒丟一万丁; //Field offset: 0x0
		public float 七丕东丏丏丁丒三丗; //Field offset: 0x4
		public int 丗三丁丛丐丛丒丛万; //Field offset: 0x8
		public bool 丙丗东丝下七万丑世; //Field offset: 0xC
		public bool 丅七丟丘丛丆世丐世; //Field offset: 0xD

		public 上丁丅丟丂丏丄丂丅(int 丟七丟丞丞业丕丏丒 = 0, bool 丛世专丈七丗丗丝丒 = false, float 丛且世丌东上三业丕 = 0, float 丒七丄丏世丕丟丁丂 = 0, bool 与丟丑上丏上丙丘丝 = false) { }

	}

	private const float 丞丁丁三丑丘丛不丒; //Field offset: 0x0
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
	private bool 丐业三东三不丞丙丈; //Field offset: 0x180
	public Dictionary<GameObject, 上丁丅丟丂丏丄丂丅> messagesBase; //Field offset: 0x188
	[SerializeField]
	private GameObject healthBarHolder; //Field offset: 0x190
	[SerializeField]
	private GameObject armorBarHolder; //Field offset: 0x198
	private float 丁专丛丑丛上东丅三; //Field offset: 0x1A0
	private float 丘丆一丗丅丌丟丒丄; //Field offset: 0x1A4
	[SerializeField]
	private GameObject healthBarHDamage; //Field offset: 0x1A8
	[SerializeField]
	private GameObject healthBarHHeal; //Field offset: 0x1B0
	private float 一业丅且万不丙丁与; //Field offset: 0x1B8
	private float 丘丗丕丟丌专万丆不; //Field offset: 0x1BC
	[SerializeField]
	private GameObject armorBarHDamage; //Field offset: 0x1C0
	[SerializeField]
	private GameObject armorBarHHeal; //Field offset: 0x1C8
	public float barsChangeTime; //Field offset: 0x1D0

	public InGameGUIPart_Extraction() { }

	private void Awake() { }

	public void HideAllMessages() { }

	public void SetBossHpFill(float 丘丐东且不丙丄不下) { }

	public void ShowMessageBossHp(bool 丄丞丑丟丌丏丆丛下 = true) { }

	public void ShowMessageBossSpawn() { }

	public void ShowMessageBriefing(bool 丄丞丑丟丌丏丆丛下 = true, float 丕丙下丕丈世丒丒丑 = 3) { }

	public void ShowMessageEvacuationStart(bool 丐丏下下万世与丕世 = true) { }

	public void ShowMessageLose() { }

	public void ShowMessageOnEvacuationZone(bool 丄丞丑丟丌丏丆丛下 = true) { }

	public void ShowMessageOnMatchStart() { }

	public void ShowMessageOnScoreIncrease() { }

	public void ShowMessageWanted() { }

	public void ShowMessageWin(string 丁丂丐丄不一丅丙一) { }

	public void ShowTotalScoreHolder(bool 丄丞丑丟丌丏丆丛下 = true) { }

	public void ShowWorldMap(bool 丐丏下下万世与丕世) { }

	private void Start() { }

	private void Update() { }

	private void 一丛丝丑丌丗丕丛业() { }

	private void 一丝一东丌丏丁丟三() { }

	private void 丈丐三丘丑丏专丝下() { }

	private void 丑丕丑丁丐上业且万(GameObject 丝与丟三丕丙下七丑, bool 丐丏下下万世与丕世, float 上丆与丛万丐丗丐丌 = 3, float 丅丟与丟上丛且东一 = 0) { }

	private void 丝丕下丑业丒上丌丟() { }

	private void 丞丝且与且丌丂丑丆() { }

	internal void 丟丄丁下丅丒丌世丗() { }

}
