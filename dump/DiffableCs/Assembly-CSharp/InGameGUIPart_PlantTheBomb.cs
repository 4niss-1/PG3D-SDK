//Type is in global namespace

internal sealed class InGameGUIPart_PlantTheBomb : InGameGUIPartContainer
{
	private enum 丂七丈且世丅丞丑丒 : int
	{
		NotVisible = 0,
		Plant = 1,
		Defuse = 2,
	}

	private enum 万丙下丆丁丟丄与丂 : int
	{
		Bomb = 0,
		Cutters = 1,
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
	private 丂七丈且世丅丞丑丒 丝丐丁丐与丗丟不七; //Field offset: 0xAC
	private float 丗丅丛丟丐不业丂丘; //Field offset: 0xB0

	public InGameGUIPart_PlantTheBomb() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Update() { }

	internal void 七丈丕东丁丛丛业丒(PlantedBomb 上丞一且世丌三丛与) { }

	internal void 七丗三专世丅丗丟丅() { }

	internal void 万丁丂丛丑上丏一丕(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丈丏东丏与丒一丒不(bool 丟丕丝丏丏丞一世七, bool 上丞一且世丌三丛与 = true) { }

	private void 丈丝丆丕一上丟丛七() { }

	private void 三丐丑上丗世丏丆丗(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	internal void 丌丛业丏丝丒丛丄与() { }

	private void 丏丌与不丅专丁一上(不丐丕丌丑丕万东丈 丌且丁丘丈丗丅丒丅, 丘且丄丗三万丘丑丗 丑丈丈丂丄丟东丁丄) { }

	internal void 丐一丈万下世七世业(bool 丒丂丐丘丂三丅丐丕, bool 丝丑业丂丞七七丈丝 = false) { }

	private void 世上三不丁丙丛下且() { }

	internal void 丛丝丟业丒东丗丅丕() { }

	internal void 东丄三丂上丕丞丈三(PlantingZone 丒丑一且三业丗丏且) { }

	private void 东丞丂不东专丐丒且(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

}
