//Type is in global namespace

public class SkinEditorController : MonoBehaviour
{
	public enum 不丛上丐下丆东丘与
	{
		SkinPers = 0,
		Cape = 1,
		LogoClan = 2,
	}

	public enum 丐丘丌丛上万东不万
	{
		Pencil = 0,
		Brash = 1,
		Eraser = 2,
		Fill = 3,
		Pipette = 4,
	}

	[CompilerGenerated]
	private static Action<string> 丁且上丑丑丐丄丛专; //Field offset: 0x0
	internal static Color 丙丙不世丁专业丗丂; //Field offset: 0x8
	internal static Color[] 万一下丌丅丟不丘丅; //Field offset: 0x18
	internal static 丐丘丌丛上万东不万 丗七下丄丅丅丒丆丌; //Field offset: 0x20
	internal static 丐丘丌丛上万东不万 七丕丒东丙丛世丅世; //Field offset: 0x24
	internal static 不丛上丐下丆东丘与 丑丌丂丈三丛万丏丌; //Field offset: 0x28
	internal static SkinEditorController 丒丙不丌不专与丕七; //Field offset: 0x30
	internal static Texture2D 丐世丒丐上丑且丙丞; //Field offset: 0x38
	internal static string 丛丂一一七丐七丘不; //Field offset: 0x40
	internal static Dictionary<string, Dictionary<string, Rect>> 丘丏三丂世万丙不七; //Field offset: 0x48
	internal static Dictionary<string, Dictionary<string, Texture2D>> 丐丐丝下上万与丆丞; //Field offset: 0x50
	internal static bool 丈丑丆丄且一与丑丌; //Field offset: 0x58
	internal static bool 丁丕业专丅上专丆专; //Field offset: 0x59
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
	private List<GameObject> 丏东与且丕下与上丆; //Field offset: 0x1D8
	private string 上丘丅丌丆七丟丏业; //Field offset: 0x1E0
	public UISprite[] colorOnBrashSprites; //Field offset: 0x1E8
	public FrameResizer frameResizer; //Field offset: 0x1F0
	public UIWrapContent skinPresentsWrap; //Field offset: 0x1F8
	private List<string> 东丛丞丕不丅上七世; //Field offset: 0x200
	private CharacterInterfaceV2 丛丟丛上东丑丛下丙; //Field offset: 0x208
	private bool 丒世丌下世丒丆万下; //Field offset: 0x210
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x218

	internal static event Action<string> 丁且上丑丑丐丄丛专
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	private List<string> 丗七丒丙丟丄一丛丆
	{
		 get { } //Length: 110
		 set { } //Length: 19
	}

	private static SkinEditorController() { }

	public SkinEditorController() { }

	private void Awake() { }

	public void HandleSetColorClicked(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	public void HandleSetHistoryColorClicked(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SelectPart(string 不丌万七世丒丘三丝) { }

	public void SetColorClickedUp() { }

	private void Start() { }

	public void UpdateTexturesPartsInDictionary() { }

	private void 一下丈丑三三东丙丏(List<string> 丁丗世下七丒丑丏丒) { }

	private void 一丗丁丗丒丑丐丗三(GameObject 丛且丈丕丅上下世不, int 丏世丘丞丟丘丟丛世, int 丁七丑丂不丂七与上) { }

	private void 丁业丄丕世不丏丆下(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丁业东丆万万丒丁丄(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丁丛上丌万三丒丕丙(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丂丕丛七丒不专丆丗(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	[CompilerGenerated]
	private void 万丁丂丂丏丛丄七与() { }

	private void 万万业丏丗丞丘丆上(Color 一丁专丄丑专丄七丐) { }

	internal static Texture2D 万专上专丕三上丙上(Dictionary<string, Dictionary<string, Texture2D>> 下丗丈丆丞下三丘丅) { }

	private void 三东专三丆丅专一丑(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 上东丈东丟万丅丛万(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丌丏丈业丐专丞丟丘(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	[CompilerGenerated]
	private void 与一业丆丑丟且世丏() { }

	private void 与丅丏专且丐丅专丐(int 丒丐丑万丝丗七丕丑) { }

	private void 与丅丏专且丐丅专丐(GameObject 丛且丈丕丅上下世不) { }

	private void 与三万丙丈丈丕丘上() { }

	private void 丏丑且下丈丒三丗丑(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	internal void 丐丒丂丐丁丂丙丈下() { }

	private void 丐世丐且不丑丈丘一(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	[CompilerGenerated]
	internal static void 丒七丘丄丐丙丄丑丂(Action<string> 丁丗世下七丒丑丏丒) { }

	private void 丒下丗三丘丒丑丄世(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丒丏丘丗不世专丏一() { }

	private void 专丆丌丐丐七丑丞下(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丕一丒世上东丈七丒(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丕万业丈上丘下东丁(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丕丈与丛七上丂三且(Color 一丁专丄丑专丄七丐) { }

	private void 丕下不不丑丈丝东不(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丕不丁丐丁与丗不丒() { }

	private void 世万世丝丞丁不丁丕() { }

	private void 世丛丒丛丐丞万业与() { }

	private void 世丝丅与丐一与且丌(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	internal void 丘丘丝丗丆丐丞丐丈() { }

	private void 丙丈且业丈丗丁万丞(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private Texture2D 丙丙丌丑丕丕与丟丁(Texture2D 丗一三一东一业万丑, Rect 丂丗业万丕丂丁丒业) { }

	private void 丛丘下丙万丄上丅丒(EventArgs 上丙丈下丆丞丕世丒 = null) { }

	[CompilerGenerated]
	internal static void 丝万万丗丌业丘业与(Action<string> 丁丗世下七丒丑丏丒) { }

	private void 丝三丂一丄万业丟丙() { }

	private List<string> 丝丞与丒丝丛丞上丒() { }

	private void 丞丌下丗丑丏不丅丙(string 不丌万七世丒丘三丝) { }

}
