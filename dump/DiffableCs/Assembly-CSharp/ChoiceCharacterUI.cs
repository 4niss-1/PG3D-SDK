//Type is in global namespace

internal sealed class ChoiceCharacterUI : MonoBehaviour
{
	private enum 丛业丘丁丛上丐丁丑 : byte
	{
		start = 0,
		firstChoice = 1,
		changeCharacter = 2,
	}

	private enum 丝三丄世丁不丗丐丅 : byte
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
	private bool 且专丐丒三丁三丗丐; //Field offset: 0xD0
	private bool 丑丅三丗上丕丁丒丛; //Field offset: 0xD1
	private int 万丗丑丗丁业三万丑; //Field offset: 0xD4
	private CharactersTracker 且丌丐丐丅丐且七丂; //Field offset: 0xD8
	private float 业丂丁世丟丒丕丁丆; //Field offset: 0xE0
	private float 且且丄七丝丌丆丏丁; //Field offset: 0xE4
	private float 东东万下丄下不丟丁; //Field offset: 0xE8
	private 丛丆丒丗专丙万丟丁 丄丛丞丗丗丗上丈丘; //Field offset: 0xF0
	private 丛业丘丁丛上丐丁丑 丈三丒丕丅与东丕世; //Field offset: 0xF8

	private List<丛丆丒丗专丙万丟丁> 七业业丐丗不下三丛
	{
		private get { } //Length: 85
	}

	internal bool 丑丆七丗丌丘丂丐丄
	{
		internal get { } //Length: 8
	}

	private UIBasicSprite 丗三丝业上专业丟不
	{
		private get { } //Length: 119
	}

	public ChoiceCharacterUI() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Update() { }

	internal bool 一东丟一东丌丏丟丘() { }

	private void 丆丅丏东丒丑业万一() { }

	private void 万与丒丈丞丗丄且丗() { }

	private void 丈七丅七丈丘上七世() { }

	private void 丌且丘世丞丂万丒丂(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 不且丑上且业丕丄丞(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 与丈下专丐且丌丕七() { }

	internal void 丐丈丐一且丌丟世上(float 丁丛业丛东丁不丛丟) { }

	private void 丐丞丘上丄东丙万丌(CharacterCell 世上丑丅丛七丏七丂) { }

	private void 丑丗且丘丁丂丄且丆() { }

	private void 丑东丌上丙一且丐七(bool 丟丕丝丏丏丞一世七) { }

	private void 丒世丌一丛丝丈丝世() { }

	internal void 丒丙丝上世丟丙丏丑(CharactersTracker 且丌丐丐丅丐且七丂) { }

	internal void 丗丟丄丈丏与丛丆丌() { }

	internal void 丕世下丕丗丒丝且不() { }

	internal void 世丕丙丌丅丝不东丌(bool 丒丂丐丘丂三丅丐丕) { }

	private void 世丛丕丂丐丄上丁丌() { }

	private void 丙上业丗且丗专丄世() { }

	private void 业丅丄专且丛世三万(int 丗上丕丘丁丈东丙丐) { }

	internal void 业丘业丅丛丗且丐丞() { }

	private List<丛丆丒丗专丙万丟丁> 丛世丂丒丘丂丛下丁() { }

	private void 东与七业世上丐七不(float 一一丅丗万万丄丟业, float 上七丄丌不不与丟丙) { }

	private void 丞丕丈专丆丟丌万业(丝三丄世丁不丗丐丅 且专丆丑与丂丟不与) { }

	private void 丟丑世丘世丂丗丝业(bool 丒丂丐丘丂三丅丐丕) { }

	private UIBasicSprite 丟东丞丗丝丆万丛丂() { }

}
