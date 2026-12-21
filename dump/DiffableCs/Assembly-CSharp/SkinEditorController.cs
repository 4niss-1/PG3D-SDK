//Type is in global namespace

public class SkinEditorController : MonoBehaviour
{
	internal enum 七丕不东丁丄丝丛专 : int
	{
		Pencil = 0,
		Brash = 1,
		Eraser = 2,
		Fill = 3,
		Pipette = 4,
	}

	internal enum 且一三万丐丅世丌丐 : int
	{
		SkinPers = 0,
		Cape = 1,
		LogoClan = 2,
	}

	[CompilerGenerated]
	private static Action<String> 丁万丒丌丅丘业丒丂; //Field offset: 0x0
	internal static Color 下丏一丐万上东丝专; //Field offset: 0x8
	internal static Color[] 丆下不不上丙七丘下; //Field offset: 0x18
	internal static 七丕不东丁丄丝丛专 丑丞丐丁上不丁丟丐; //Field offset: 0x20
	internal static 七丕不东丁丄丝丛专 丞专不丞下三丆丒丕; //Field offset: 0x24
	internal static 且一三万丐丅世丌丐 丞丅不丕丒下万万上; //Field offset: 0x28
	internal static SkinEditorController 业丈丌丄丗丄丆丏专; //Field offset: 0x30
	internal static Texture2D 丟三丄与丑丟丅丁上; //Field offset: 0x38
	internal static string 且丑丘且七与丂丏世; //Field offset: 0x40
	internal static Dictionary<String, Dictionary`2<String, Rect>> 不丆丏七丂上丆丅丗; //Field offset: 0x48
	internal static Dictionary<String, Dictionary`2<String, Texture2D>> 不与丐丁丟丕丌下一; //Field offset: 0x50
	internal static bool 丂丈世丘丕东万丒东; //Field offset: 0x58
	internal static bool 丗丟且万丄上丆上丏; //Field offset: 0x59
	public GameObject topPart; //Field offset: 0x20
	public GameObject downPart; //Field offset: 0x28
	public GameObject leftPart; //Field offset: 0x30
	public GameObject frontPart; //Field offset: 0x38
	public GameObject rigthPart; //Field offset: 0x40
	public GameObject backPart; //Field offset: 0x48
	public ButtonHandler saveButton; //Field offset: 0x50
	public ButtonHandler backButton; //Field offset: 0x58
	public ButtonHandler fillButton; //Field offset: 0x60
	public ButtonHandler eraserButton; //Field offset: 0x68
	public ButtonHandler brashButton; //Field offset: 0x70
	public ButtonHandler pencilButton; //Field offset: 0x78
	public ButtonHandler pipetteButton; //Field offset: 0x80
	public ButtonHandler colorButton; //Field offset: 0x88
	public ButtonHandler okColorInPalitraButton; //Field offset: 0x90
	public ButtonHandler setColorButton; //Field offset: 0x98
	public ButtonHandler saveChangesButton; //Field offset: 0xA0
	public ButtonHandler cancelInSaveChangesButton; //Field offset: 0xA8
	public ButtonHandler okInSaveSkin; //Field offset: 0xB0
	public ButtonHandler cancelInSaveSkin; //Field offset: 0xB8
	public ButtonHandler yesInLeaveSave; //Field offset: 0xC0
	public ButtonHandler noInLeaveSave; //Field offset: 0xC8
	public ButtonHandler prevHistoryButton; //Field offset: 0xD0
	public ButtonHandler nextHistoryButton; //Field offset: 0xD8
	public ButtonHandler yesSaveButtonInEdit; //Field offset: 0xE0
	public ButtonHandler noSaveButtonInEdit; //Field offset: 0xE8
	public ButtonHandler presetsButton; //Field offset: 0xF0
	public ButtonHandler closePresetPanelButton; //Field offset: 0xF8
	public ButtonHandler selectPresetButton; //Field offset: 0x100
	public ButtonHandler centeredPresetButton; //Field offset: 0x108
	public GameObject previewPers; //Field offset: 0x110
	public GameObject previewPersShadow; //Field offset: 0x118
	public GameObject skinPreviewPanel; //Field offset: 0x120
	public GameObject partPreviewPanel; //Field offset: 0x128
	public GameObject editorPanel; //Field offset: 0x130
	public GameObject colorPanel; //Field offset: 0x138
	public GameObject saveChangesPanel; //Field offset: 0x140
	public GameObject saveSkinPanel; //Field offset: 0x148
	public GameObject leavePanel; //Field offset: 0x150
	public GameObject savePanelInEditorTexture; //Field offset: 0x158
	public GameObject presetsPanel; //Field offset: 0x160
	public string selectedPartName; //Field offset: 0x168
	public GameObject selectedSide; //Field offset: 0x170
	public UILabel pensilLabel; //Field offset: 0x178
	public UILabel brashLabel; //Field offset: 0x180
	public UILabel eraserLabel; //Field offset: 0x188
	public UILabel fillLabel; //Field offset: 0x190
	public UILabel pipetteLabel; //Field offset: 0x198
	public UITexture editorTexture; //Field offset: 0x1A0
	public UISprite oldColor; //Field offset: 0x1A8
	public UISprite newColor; //Field offset: 0x1B0
	public UISprite[] colorHistorySprites; //Field offset: 0x1B8
	public ButtonHandler[] colorHistoryButtons; //Field offset: 0x1C0
	public UIInput skinNameInput; //Field offset: 0x1C8
	public bool isSaveAndExit; //Field offset: 0x1D0
	private List<GameObject> 万丕与丁丈丒丄丝三; //Field offset: 0x1D8
	private string 丆世丅丐丈不七下与; //Field offset: 0x1E0
	public UISprite[] colorOnBrashSprites; //Field offset: 0x1E8
	public FrameResizer frameResizer; //Field offset: 0x1F0
	public UIWrapContent skinPresentsWrap; //Field offset: 0x1F8
	private List<String> 丑丝世丕丛丆丞业丘; //Field offset: 0x200
	private CharacterInterfaceV2 丝丑不丟专且七万下; //Field offset: 0x208
	private bool 丟丌丁一七业丆不丒; //Field offset: 0x210
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x218

	internal static event Action<String> 丁万丒丌丅丘业丒丂
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	private List<String> 与丈丕丟世丄丌丈丌
	{
		private get { } //Length: 110
		private set { } //Length: 19
	}

	private static SkinEditorController() { }

	public SkinEditorController() { }

	private void Awake() { }

	public void HandleSetColorClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	public void HandleSetHistoryColorClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SelectPart(string 丅丐七与丒一三业世) { }

	public void SetColorClickedUp() { }

	private void Start() { }

	public void UpdateTexturesPartsInDictionary() { }

	private void 一丑丙万不丄丅七业() { }

	private void 一世丗丆丑丄一下丂(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丁丟丑丅丅丙丕专东() { }

	[CompilerGenerated]
	private void 丄丄丄与与东下万丗() { }

	private void 丄不不丏丅世下丌万(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丅不丟丟丅丛丅丐万(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丆丝一丙丘丑与三丌(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 万丐丙丕丕丐与丅丄(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 万丘业东丕业丆上丐(GameObject 丅丆丏丄七丂丑世七, int 丏丌上三万丑丄丕上, int 丘业丐丞七万一三丅) { }

	private void 万丝东丈丞丒丏业且(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	internal void 丈丒东丄一丑一东丙() { }

	private void 上不丛且丏且万丝丆(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 下专且东丌丗丂三世(Color 丌丆丗丙专丄东与丕) { }

	private void 丌万下丟丛丒世丘一(List<String> 丒丂丐丘丂三丅丐丕) { }

	private void 丌丌丅三三一丐丗业(EventArgs 世与丄不丕上世丄丆 = null) { }

	internal void 丌与丞丁专一丒丒丞() { }

	private void 丌丒丂丆丘丝丕丞上(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丌丞丌丟与三丏丕丞(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丏丄业丟丑丂上东三() { }

	private void 丏东丘世丟丘丕丐丙(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	[CompilerGenerated]
	internal static void 丑东丕丁丘专且丂丘(Action<String> 丒丂丐丘丂三丅丐丕) { }

	internal static Texture2D 丒丂丙丟丗丛丛丝丁(Dictionary<String, Dictionary`2<String, Texture2D>> 世七丏丈丝东且丒丑) { }

	private void 丒七丌丗丒不上丅三(int 丄三东丂丘丅丅丄一) { }

	private void 丒七丌丗丒不上丅三(GameObject 丅丆丏丄七丂丑世七) { }

	private void 丒丒业丟且丅上丈世(string 丅丐七与丒一三业世) { }

	private void 专丘丞丆丕不丄丘丞(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private List<String> 丗业丞丂丛东丂丁上() { }

	private void 且丄丁丘丒丏专丟丗(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丕丘世三丄丒专丌丅() { }

	private void 世七丑丞丄丂丌且丗() { }

	private void 世不丌丁三七上业丌(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丙不丐一与丏丕上世(Color 丌丆丗丙专丄东与丕) { }

	private void 丙丛丟专丌丘丅丘丈(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private Texture2D 丙东业丈丗上丐丘丏(Texture2D 丈丅丘下东且与下专, Rect 一与不丐丛世丐业丄) { }

	private void 业下上丛丕丟丞专业(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丛丑世丂不丕丏万一(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丞与丅丝丄世东东东() { }

	[CompilerGenerated]
	private void 丞与三上上不一丏丞() { }

	[CompilerGenerated]
	internal static void 丟业丆丁上丗丅世丌(Action<String> 丒丂丐丘丂三丅丐丕) { }

}
