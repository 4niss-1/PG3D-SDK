//Type is in global namespace

internal sealed class InGameGUIPart_DefendTheTower : InGameGUIPartContainer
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
	private static readonly Dictionary<String, Dictionary`2<String, String>> 一丗丞丕丕丂东丞丕; //Field offset: 0x0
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
	public Dictionary<GameObject, 与丌专下与丐丒世上> messagesBase; //Field offset: 0x108

	private GameObject 丞丏丝丘不丗丟丗丄
	{
		private get { } //Length: 113
	}

	private static InGameGUIPart_DefendTheTower() { }

	public InGameGUIPart_DefendTheTower() { }

	private void Awake() { }

	public void HideAllMessages() { }

	public void SetTrainHpBarValue(float 七且东丗丙丕万丌丐) { }

	public void ShowEnemyCounter(bool 世丐丏丛东丈丒与万 = true) { }

	public void ShowMessageBossDefeated(bool 世丐丏丛东丈丒与万 = true, int 丌与丙丆且丒万下丆 = 0) { }

	public void ShowMessageBossDetected(bool 世丐丏丛东丈丒与万 = true) { }

	public void ShowMessageBriefing(bool 世丐丏丛东丈丒与万 = true, float 丄且丙丐上丞丅且丅 = 3) { }

	public void ShowMessageBriefingWave10(bool 世丐丏丛东丈丒与万 = true, float 丄且丙丐上丞丅且丅 = 3) { }

	public void ShowMessageBriefingWave5(bool 世丐丏丛东丈丒与万 = true, float 丄且丙丐上丞丅且丅 = 3) { }

	public void ShowMessageDefeat(bool 世丐丏丛东丈丒与万 = true, string 上上与专东丑丟七丘 = "") { }

	public void ShowMessageDefendObjective(bool 世丐丏丛东丈丒与万 = true, float 丄且丙丐上丞丅且丅 = 3) { }

	public void ShowMessageDefendObjectiveTimer(bool 世丐丏丛东丈丒与万 = true, float 丄且丙丐上丞丅且丅 = 3) { }

	public void ShowMessageEnemiesAttacking(bool 世丐丏丛东丈丒与万 = true) { }

	public void ShowMessageEnemiesDefeated(bool 世丐丏丛东丈丒与万 = true) { }

	public void ShowMessageIntroObjective(bool 世丐丏丛东丈丒与万 = true) { }

	public void ShowMessageRespawn(bool 世丐丏丛东丈丒与万 = true) { }

	public void ShowMessageTrainArrived(bool 世丐丏丛东丈丒与万 = true) { }

	public void ShowMessageVictory(bool 世丐丏丛东丈丒与万 = true) { }

	public void ShowWaveProgression(bool 世丐丏丛东丈丒与万 = true) { }

	private void Start() { }

	private void Update() { }

	private void 丁下丌上世上丛万丙(GameObject 丈丟丝专丞丗丗丘丄, 与丌专下与丐丒世上 三东丄三一且丈专丄) { }

	private void 丈上世万下丆丘丕丆() { }

	private GameObject 专不不三丈丅且丐下() { }

	private void 丙丕下丝丘丘东丌与() { }

	private void 业丑万业不丟丛三丂(GameObject 丕丘丞丁丈业世丏丑, bool 丟丕丝丏丏丞一世七, float 丛不丙丗丅丟丅且不 = 3) { }

	internal static string 业丕丕三丑丟丛上丌(string 业丂丈丟一丛丑丂世) { }

	private void 业丛丁丛七七不丛专() { }

}
