//Type is in global namespace

public class Base_BuildingUI : PGBehaviour, 一丙丘七东丂世专丒
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject> <>9__40_0; //Field offset: 0x8
		public static Action<GameObject> <>9__40_1; //Field offset: 0x10
		public static Action<GameObject> <>9__51_0; //Field offset: 0x18
		public static Action<GameObject> <>9__51_1; //Field offset: 0x20
		public static Action<GameObject> <>9__52_0; //Field offset: 0x28
		public static Action<GameObject> <>9__52_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void 一丆丛丅与万丟丆丏(GameObject x) { }

		internal void 丅丈东业与丕万丗七(GameObject x) { }

		internal void 与万三丁丕万不丌丝(GameObject x) { }

		internal void 与丙丞丞丟丝丂丐上(GameObject x) { }

		internal void 业丏丆与与丁丂丛丕(GameObject x) { }

		internal void 业丗丑丑丝丅丒丕丑(GameObject x) { }

	}

	public static Base_BuildingUI instance; //Field offset: 0x0
	[CompilerGenerated]
	private Action 丆丑一一丅丙万丆丙; //Field offset: 0x50
	[CompilerGenerated]
	private Action 三丞上上丕丕丆丌丑; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丞东一丈丘丂丌与丗; //Field offset: 0x60
	public string supercategory; //Field offset: 0x68
	[SerializeField]
	private Transform holder; //Field offset: 0x70
	public string selectedCategory; //Field offset: 0x78
	public string selectedSubcategory; //Field offset: 0x80
	public string selectedItem; //Field offset: 0x88
	public PlaceableItemSettings selectedItemSettings; //Field offset: 0x90
	public PlacebleItemCategoryUI categoryUI; //Field offset: 0x98
	public PlacebleItemSubcategoryUI subcategoryUI; //Field offset: 0xA0
	public PlacebleItemsListUI itemsListUI; //Field offset: 0xA8
	public GameObject bBuildInfoUI; //Field offset: 0xB0
	public GameObject rightAnchorUI; //Field offset: 0xB8
	public PlaceableItemInfoUI itemInfoUI; //Field offset: 0xC0
	[SerializeField]
	private List<UIWidget> widgetsAlpha; //Field offset: 0xC8
	[SerializeField]
	private List<GameObject> enableOnSlideUp; //Field offset: 0xD0
	[SerializeField]
	private List<GameObject> enableOnSlideDown; //Field offset: 0xD8
	[SerializeField]
	private GameObject tankTestButton; //Field offset: 0xE0
	[SerializeField]
	private GameObject fortTestButton; //Field offset: 0xE8
	[SerializeField]
	private GameObject clanDivisionPromo; //Field offset: 0xF0
	public Vector3 slideUpPos; //Field offset: 0xF8
	public Vector3 slideDownPos; //Field offset: 0x104
	public bool slideUp; //Field offset: 0x110
	public float slideSpeed; //Field offset: 0x114
	public UILabel selectadSubategoryLabel; //Field offset: 0x118
	public PlaceableItemUpgradeUI itemUpgradeUI; //Field offset: 0x120
	public GameObject clanLogoHolder; //Field offset: 0x128
	public UILabel clanHeaderLabel; //Field offset: 0x130
	public UITexture[] clanLogos; //Field offset: 0x138
	public GameObject cameraObject; //Field offset: 0x140
	[SerializeField]
	private List<GameObject> devUI; //Field offset: 0x148
	private IDisposable 丙七丄丄丈丑丐丕万; //Field offset: 0x150

	internal event Action 丆丑一一丅丙万丆丙
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 三丞上上丕丕丆丌丑
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丞东一丈丘丂丌与丗
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public Base_BuildingUI() { }

	protected override void Awake() { }

	public void DEV_DecreaseMaxEnergy() { }

	public void DEV_IncreaseMaxEnergy() { }

	public override float GetDelayTurnOff() { }

	public override void GoToStore(PlaceableItemSettings 业丏丆丐三七丗丑丌) { }

	public override bool IsEnabledLobbyCamera() { }

	public override bool IsVisibleLobbyMenu() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void ShowDivisionPromoInfoView() { }

	public void SlideToggle() { }

	protected override void Start() { }

	public override void TurnOff() { }

	public override void TurnOn() { }

	public override void U_BackButton() { }

	public override void U_BankButton() { }

	public void U_ShowTutorialInfo() { }

	public override void U_StartTestButton() { }

	protected override void Update() { }

	internal void 丂丌业丝不专专世且(bool 丐丛东东丗丁丟上东 = false) { }

	[CompilerGenerated]
	internal void 丄丅七下且丅丘万丒(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丄丕丈业与丐不丟丟() { }

	protected override void 丆与丛上上丟三丌丏() { }

	[CompilerGenerated]
	internal void 万丐与上丕丐七丘丙(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丈丙丑丘一丞丄丕丞(Action 丒丂丐丘丂三丅丐丕) { }

	internal override void 下丘丕万丕丒丁丏三(PlaceableItemSettings 丂丛且丒且丈上不东) { }

	internal override void 下丘丕万丕丒丁丏三(string 丌丌下一丒不丒丌业 = "", string 三一丗与丒丘丞东丁 = "", string 丂丛且丒且丈上不东 = "") { }

	protected override void 丌丅丙与丆丘业丗丅() { }

	protected override void 丌东上丙东丟丟不一() { }

	protected override void 不丁丗丈丑丕万丝丏() { }

	[CompilerGenerated]
	internal void 丑一不丈且丂丝不丅(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丒丛上丑丆万丒丞世(Action 丒丂丐丘丂三丅丐丕) { }

	private void 世丌七丙丟丞丘丆丄() { }

	[CompilerGenerated]
	internal void 业且不丒七丗下丈且(Action 丒丂丐丘丂三丅丐丕) { }

	private void 业东丛丁业三七丄不() { }

	internal void 东不业丅下上丁与丆(bool 丐丛东东丗丁丟上东 = false) { }

	private void 东且丞七上丕丅丝丏() { }

}
