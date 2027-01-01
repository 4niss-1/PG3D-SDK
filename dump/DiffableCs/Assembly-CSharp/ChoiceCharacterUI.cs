//Type is in global namespace

internal sealed class ChoiceCharacterUI : MonoBehaviour
{
	private enum 世丙丅三丗一丗丏一
	{
		start = 0,
		firstChoice = 1,
		changeCharacter = 2,
	}

	private enum 丛七七不丐与丒丞丒
	{
		active = 0,
		blocked = 1,
		waiting = 2,
	}

	[SerializeField]
	private CharacterCell[] cells; //Field offset: 0x20
	[SerializeField]
	private UIGrid grid; //Field offset: 0x28
	[SerializeField]
	private ButtonHandler chooseButton; //Field offset: 0x30
	[SerializeField]
	private GameObject chooseButtonInactive; //Field offset: 0x38
	[SerializeField]
	private GameObject chooseButtonWaiting; //Field offset: 0x40
	[SerializeField]
	private UILabel characterNameLabel; //Field offset: 0x48
	[SerializeField]
	private UILabel characterDescriptionLabel; //Field offset: 0x50
	[SerializeField]
	private UILabel characterClassLabel; //Field offset: 0x58
	[SerializeField]
	private WeaponCell primaryWeapon; //Field offset: 0x60
	[SerializeField]
	private WeaponCell secondaryWeapon; //Field offset: 0x68
	[SerializeField]
	private WeaponCell gadget; //Field offset: 0x70
	[SerializeField]
	private WeaponCell gadget2; //Field offset: 0x78
	[SerializeField]
	private UIBasicSprite classIcon; //Field offset: 0x80
	[SerializeField]
	private GameObject normalTimerContainer; //Field offset: 0x88
	[SerializeField]
	private GameObject redTimerContainer; //Field offset: 0x90
	[SerializeField]
	private GameObject suicidePenalty; //Field offset: 0x98
	[SerializeField]
	private UILabel timerLabel; //Field offset: 0xA0
	[SerializeField]
	private UILabel redTimerLabel; //Field offset: 0xA8
	[SerializeField]
	private GameObject limitMessage; //Field offset: 0xB0
	[SerializeField]
	private StoreCharacterHelper characterView; //Field offset: 0xB8
	[SerializeField]
	private UILabel playersReadyLabel; //Field offset: 0xC0
	[SerializeField]
	private UIGrid gadgetsGrid; //Field offset: 0xC8
	private bool 七丌丅一一丆丌不丁; //Field offset: 0xD0
	private bool 上丛丏丌丝专丈万丄; //Field offset: 0xD1
	private int 三丂丅一下与丒专业; //Field offset: 0xD4
	private CharactersTracker 丌业专丅丐丐丕丙丂; //Field offset: 0xD8
	private float 丙且上三丟丘且丕丑; //Field offset: 0xE0
	private float 丞丕丐丟丘丅丄不丏; //Field offset: 0xE4
	private float 丂业丝丄业丘丆业丝; //Field offset: 0xE8
	private 世业上丟七世丑万世 一丟丝七与七东下丕; //Field offset: 0xF0
	private 世丙丅三丗一丗丏一 丈不丐专丗丏不不丙; //Field offset: 0xF8

	private UIBasicSprite 丆七丁丁丆丌不下丄
	{
		 get { } //Length: 119
	}

	internal bool 丌丝丁丅且丂丗下不
	{
		 get { } //Length: 8
	}

	private List<世业上丟七世丑万世> 丑世丗一东万不三万
	{
		 get { } //Length: 85
	}

	public ChoiceCharacterUI() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Update() { }

	private void 一不丟丅丞丅丏丛丘(bool 丐丏下下万世与丕世) { }

	private void 七丟丙丁丁丕丗丛万() { }

	private void 丆丞与东丝丁丟丄丅(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 万丄丅丛丙丒丕丒丅(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	internal void 三丞丛丟丌丄丆丕下(bool 丁丗世下七丒丑丏丒) { }

	private void 下上世且丒上不上一() { }

	private void 不丌丏万丗丒专东世() { }

	private void 与专丝丏丅丟一丘三() { }

	internal void 与丞万丟丐丟世丟与() { }

	private void 丐丝与丟且一一不丏() { }

	private void 丑丁丝上七丄丗丏丟() { }

	private void 丑世丌丑东丏丕且丂(bool 丁丗世下七丒丑丏丒) { }

	private void 专丘丁三上丘丅丏丅(CharacterCell 世丘丂且丄丗一七世) { }

	private void 丗丁且七丄丆丄东丙() { }

	internal void 丕丗丅业丈丈上丂丅(float 且三丙丏专与丄丒丈) { }

	internal void 世丐丏上万东丙丂下() { }

	private UIBasicSprite 丙丗丐不且丒丕东丝() { }

	private void 东下东丈丂丄丑丘丙(int 丙丆与丏东七三业下) { }

	private void 东与丌不丒丞丌丙丘(float 丂世丒七丌业万业万, float 丘三一丗丈丕专丛东) { }

	private List<世业上丟七世丑万世> 丝不丏不上丐丗世且() { }

	internal void 丝丐丙丆丁业丗丟世(CharactersTracker 丌业专丅丐丐丕丙丂) { }

	internal bool 丞丛丆丆丅丏业丆下() { }

	private void 丟与丌丂丈与不丞丑() { }

	internal void 丟且不丅一业丆东丞() { }

	private void 丟业丄世上丙与东且(丛七七不丐与丒丞丒 下上丞丐专三丁三丕) { }

}
