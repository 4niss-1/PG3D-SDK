//Type is in global namespace

internal sealed class InGameGUIPart_DefendTheTower : InGameGUIPartContainer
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
	private static readonly Dictionary<string, Dictionary<string, string>> 一丑不专丆丁万丒丄; //Field offset: 0x0
	public UILabel livesAmount; //Field offset: 0x28
	public UILabel wavesLabel; //Field offset: 0x30
	public UILabel myScoreLabel; //Field offset: 0x38
	public GameObject holderIntroObjective; //Field offset: 0x40
	public GameObject holderDefendObjectiveTimer; //Field offset: 0x48
	public UILabel[] defendObjectiveTimerLabel; //Field offset: 0x50
	public GameObject holderInfoBriefing; //Field offset: 0x58
	public GameObject holderInfoBriefingWave1; //Field offset: 0x60
	public GameObject holderInfoBriefingWave5; //Field offset: 0x68
	public GameObject holderInfoBriefingWave10; //Field offset: 0x70
	public GameObject holderDefendObjective; //Field offset: 0x78
	public GameObject holderEnemyCounter; //Field offset: 0x80
	public GameObject holderWaveProgression; //Field offset: 0x88
	public DefendTheTowerWaveLayout waveLayout; //Field offset: 0x90
	public UILabel[] holderWaveProgressionWaveLabel; //Field offset: 0x98
	public GameObject holderEnemiesAttacking; //Field offset: 0xA0
	public GameObject holderEnemiesDefeated; //Field offset: 0xA8
	public GameObject holderBossDetected; //Field offset: 0xB0
	public GameObject holderBossDefeated; //Field offset: 0xB8
	public UILabel[] bossDefeatedLivesRestorationLabel; //Field offset: 0xC0
	public GameObject holderWaitingForTeammates; //Field offset: 0xC8
	public GameObject holderTrainArrived; //Field offset: 0xD0
	public GameObject holderRespawn; //Field offset: 0xD8
	public GameObject holderFinVictory; //Field offset: 0xE0
	public GameObject holderFinDefeat; //Field offset: 0xE8
	public UILabel[] finDefeatReasonLabel; //Field offset: 0xF0
	public GameObject holderTrainHp; //Field offset: 0xF8
	public UISprite trainHpBar; //Field offset: 0x100
	public Dictionary<GameObject, 上丁丅丟丂丏丄丂丅> messagesBase; //Field offset: 0x108

	private GameObject 丟不丙丌丙与丁与与
	{
		 get { } //Length: 113
	}

	private static InGameGUIPart_DefendTheTower() { }

	public InGameGUIPart_DefendTheTower() { }

	private void Awake() { }

	public void HideAllMessages() { }

	public void SetTrainHpBarValue(float 上丒丝丏业丌丂丆上) { }

	public void ShowEnemyCounter(bool 丄丞丑丟丌丏丆丛下 = true) { }

	public void ShowMessageBossDefeated(bool 丄丞丑丟丌丏丆丛下 = true, int 丕丑不丂丞三丈业丂 = 0) { }

	public void ShowMessageBossDetected(bool 丄丞丑丟丌丏丆丛下 = true) { }

	public void ShowMessageBriefing(bool 丄丞丑丟丌丏丆丛下 = true, float 丐业丁丞不丕且与七 = 3) { }

	public void ShowMessageBriefingWave10(bool 丄丞丑丟丌丏丆丛下 = true, float 丐业丁丞不丕且与七 = 3) { }

	public void ShowMessageBriefingWave5(bool 丄丞丑丟丌丏丆丛下 = true, float 丐业丁丞不丕且与七 = 3) { }

	public void ShowMessageDefeat(bool 丄丞丑丟丌丏丆丛下 = true, string 丅丛一丏下丕丏丅丒 = "") { }

	public void ShowMessageDefendObjective(bool 丄丞丑丟丌丏丆丛下 = true, float 丐业丁丞不丕且与七 = 3) { }

	public void ShowMessageDefendObjectiveTimer(bool 丄丞丑丟丌丏丆丛下 = true, float 丐业丁丞不丕且与七 = 3) { }

	public void ShowMessageEnemiesAttacking(bool 丄丞丑丟丌丏丆丛下 = true) { }

	public void ShowMessageEnemiesDefeated(bool 丄丞丑丟丌丏丆丛下 = true) { }

	public void ShowMessageIntroObjective(bool 丄丞丑丟丌丏丆丛下 = true) { }

	public void ShowMessageRespawn(bool 丄丞丑丟丌丏丆丛下 = true) { }

	public void ShowMessageTrainArrived(bool 丄丞丑丟丌丏丆丛下 = true) { }

	public void ShowMessageVictory(bool 丄丞丑丟丌丏丆丛下 = true) { }

	public void ShowWaveProgression(bool 丄丞丑丟丌丏丆丛下 = true) { }

	private void Start() { }

	private void Update() { }

	private void 一丛丝丑丌丗丕丛业() { }

	private void 丂与丆东丛业七三世(GameObject 丞丂三丑丐三丝三与, 上丁丅丟丂丏丄丂丅 丙丈三丘丄与丙丁东) { }

	private GameObject 丈世丛丝万七业丕一() { }

	internal static string 三东且业一丝丐东丙(string 丞七一丗与丛丝上丏) { }

	private void 丑丕丑丁丐上业且万(GameObject 丝与丟三丕丙下七丑, bool 丐丏下下万世与丕世, float 上丆与丛万丐丗丐丌 = 3) { }

	private void 世丐丛丂丗丛丙丐万() { }

	private void 丞丝且与且丌丂丑丆() { }

}
