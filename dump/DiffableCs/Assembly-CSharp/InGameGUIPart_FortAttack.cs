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
	private float 万七丘丅一丑七七丈; //Field offset: 0x78
	[SerializeField]
	private float grayBlinkDelay; //Field offset: 0x7C
	[SerializeField]
	private float colorBlinkDelay; //Field offset: 0x80
	private bool 丙下丑不丛丕丁上丙; //Field offset: 0x84

	internal GameObject 丐丛与业丒与丄丗七
	{
		 get { } //Length: 5
	}

	internal ProgressBarUI 丑三丈丝丈丗业丌且
	{
		 get { } //Length: 5
	}

	internal GameStageEvent 且丝丞业丕丐一丛不
	{
		 get { } //Length: 5
	}

	internal ButtonHandler 东上丏丐丒丈丝丒东
	{
		 get { } //Length: 5
	}

	public InGameGUIPart_FortAttack() { }

	private void Awake() { }

	public void TankDestroyedBlink(Color 不丟丆下丌与丞世丞) { }

	private void Update() { }

	internal ButtonHandler 上丄与丅丄丏七世丁() { }

	private void 丐丛丌与丁丙一东丆(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	internal GameObject 丑东三丄世丛万丆丛() { }

	internal GameStageEvent 丒丆万丛东丙且下丒() { }

	internal ProgressBarUI 丛丞七专丟丐丟专万() { }

	private void 东丙丈世丆丕丅丌丁() { }

}
