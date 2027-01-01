//Type is in global namespace

internal sealed class InGameGUIPart_PlantTheBomb : InGameGUIPartContainer
{
	private enum 与专专丅丁丏丄一世
	{
		Bomb = 0,
		Cutters = 1,
	}

	private enum 丒丙专丆三丆丕一业
	{
		NotVisible = 0,
		Plant = 1,
		Defuse = 2,
	}

	[Header("Buttons")]
	[SerializeField]
	private PlantingButton plantButton; //Field offset: 0x28
	[SerializeField]
	private PlantingButton defuseButton; //Field offset: 0x30
	[SerializeField]
	private Color colBlue; //Field offset: 0x38
	[SerializeField]
	private Color colRed; //Field offset: 0x48
	[SerializeField]
	private Color colOrange; //Field offset: 0x58
	[SerializeField]
	private Color colWhite; //Field offset: 0x68
	public PlantTheBombScoresPanel scoresPanel; //Field offset: 0x78
	public PlantTheBombNotificationsSystem notificationsSystem; //Field offset: 0x80
	[SerializeField]
	private GameObject goalsContainer; //Field offset: 0x88
	[SerializeField]
	private GameObject goalIconBomb; //Field offset: 0x90
	[SerializeField]
	private GameObject goalIconCutters; //Field offset: 0x98
	[SerializeField]
	public GameObject enableOnSuccessfulCompletion; //Field offset: 0xA0
	public bool needShowBombTween; //Field offset: 0xA8
	private 丒丙专丆三丆丕一业 与丘且丁丅万上丅与; //Field offset: 0xAC
	private float 一丝丄丛且丅丂丘三; //Field offset: 0xB0

	public InGameGUIPart_PlantTheBomb() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Update() { }

	internal void 丅丒三丞与丈丒且三(bool 丐丏下下万世与丕世, bool 一丘丙丝不丞下丑业 = true) { }

	internal void 丆下丗世上下丗与丕() { }

	private void 丆丝丆一丛丞丁丐丈(丈丆丈丂且丟丘丆三 丂丈丙丞丌专丏一丌, 丞下与上丞丗丞丙业 丟丝丛上丑不丛丒业) { }

	internal void 三丕不丅丈一丐世丄() { }

	internal void 上不万丕丏丐上丞下(PlantedBomb 一丘丙丝不丞下丑业) { }

	internal void 下丏丂丏且丟丞一丏() { }

	private void 丌万丑丝下丏丅丒丏(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丏与丅丝东丕丄万丞() { }

	internal void 丗下世下丘世丛下专(bool 丁丗世下七丒丑丏丒, bool 不丆上丟丛丕不且丌 = false) { }

	internal void 丗丌业东丄丘业丟一(PlantingZone 下丄丌丙丂丅一丐丏) { }

	private void 丕丌万丞与万东专丞() { }

	private void 世丅不一与丒丈万世(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	internal void 丟专丒丑丅丝丌丟丛(bool 丁丗世下七丒丑丏丒) { }

}
