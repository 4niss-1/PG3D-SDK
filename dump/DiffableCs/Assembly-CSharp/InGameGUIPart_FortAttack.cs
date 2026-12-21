//Type is in global namespace

public class InGameGUIPart_FortAttack : InGameGUIPartContainer
{
	public static InGameGUIPart_FortAttack instance; //Field offset: 0x0
	[SerializeField]
	internal SiegeContainerGUI containerUI; //Field offset: 0x28
	public UILabel tankHealthLabel; //Field offset: 0x30
	public UISprite tankRepairProgress; //Field offset: 0x38
	public Color defaultTankRepairColor; //Field offset: 0x40
	public FortKilledByUI killedByUI; //Field offset: 0x50
	[SerializeField]
	private ProgressBarUI _progressBar; //Field offset: 0x58
	[SerializeField]
	private GameObject _injuryPanel; //Field offset: 0x60
	[SerializeField]
	private GameStageEvent _fortDefenceMainLabel; //Field offset: 0x68
	[SerializeField]
	private ButtonHandler _respawnNowButton; //Field offset: 0x70
	private float 三丒三丟丛万万专丘; //Field offset: 0x78
	[SerializeField]
	private float grayBlinkDelay; //Field offset: 0x7C
	[SerializeField]
	private float colorBlinkDelay; //Field offset: 0x80
	private bool 七三丛且上上丈丘世; //Field offset: 0x84

	internal GameObject 万一丑世且且丂丙丞
	{
		internal get { } //Length: 5
	}

	internal ProgressBarUI 下丐与不一业不丅丑
	{
		internal get { } //Length: 5
	}

	internal GameStageEvent 不丄丞上丞丑且三上
	{
		internal get { } //Length: 5
	}

	internal ButtonHandler 世丏丅东丌丄下丝丝
	{
		internal get { } //Length: 5
	}

	public InGameGUIPart_FortAttack() { }

	private void Awake() { }

	public void TankDestroyedBlink(Color 丟丗丁丒不下七三丐) { }

	private void Update() { }

	private void 丂丑丌丈三丟丏丂丈() { }

	internal GameObject 上三专丌丑业三不丁() { }

	private void 下丅丁丛丈下丁世上(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	internal GameStageEvent 世业万不万丝且丄丒() { }

	internal ProgressBarUI 丛且七丞下与丈丗丑() { }

	internal ButtonHandler 丝丐丘丈丑业一丁丅() { }

}
