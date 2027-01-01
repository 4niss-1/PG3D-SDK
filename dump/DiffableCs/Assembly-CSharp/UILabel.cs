//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Label")]
[ExecuteInEditMode]
public class UILabel : UIWidget
{
	public enum 丏丕下丘丕丆与丄世
	{
		None = 0,
		Shadow = 1,
		Outline = 2,
		Outline8 = 3,
	}

	public enum 丑业丈专东且万世丞
	{
		Never = 0,
		OnDesktop = 1,
		Always = 2,
	}

	public enum 世丑丟丏业丄丗丄万
	{
		ShrinkContent = 0,
		ClampContent = 1,
		ResizeFreely = 2,
		ResizeHeight = 3,
	}

	private static 与丂一丂丄且下丂一<UILabel> 丟东丘上与与世业世; //Field offset: 0x0
	private static Dictionary<Font, int> 丒不丝且丏丛与且丗; //Field offset: 0x8
	private static List<UIDrawCall> 丗下业业七丌丅丕丏; //Field offset: 0x10
	private static bool 丅丕不不丄丄丙不丗; //Field offset: 0x18
	private static 与丂一丂丄且下丂一<Vector3> 丑万且万丄丏丂业丏; //Field offset: 0x20
	private static 与丂一丂丄且下丂一<int> 丘业丄七东丙丟丂丆; //Field offset: 0x28
	private static 与丂一丂丄且下丂一<Vector3> 丂一不一上业丝且上; //Field offset: 0x30
	private static 与丂一丂丄且下丂一<Vector2> 东丂丑专丁丆丟上丕; //Field offset: 0x38
	private static 与丂一丂丄且下丂一<Color32> 与丟丗丙丘丆东丏与; //Field offset: 0x40
	public 丑业丈专东且万世丞 keepCrispWhenShrunk; //Field offset: 0x180
	[HideInInspector]
	[SerializeField]
	private Font mTrueTypeFont; //Field offset: 0x188
	[HideInInspector]
	[SerializeField]
	public bool nickNameValidator; //Field offset: 0x190
	[HideInInspector]
	[SerializeField]
	private UIFont mFont; //Field offset: 0x198
	[HideInInspector]
	[Multiline(6)]
	[SerializeField]
	private string mText; //Field offset: 0x1A0
	[HideInInspector]
	[SerializeField]
	private string mTextTerm; //Field offset: 0x1A8
	[HideInInspector]
	[SerializeField]
	private string mFontTerm; //Field offset: 0x1B0
	[HideInInspector]
	[SerializeField]
	private int mFontSize; //Field offset: 0x1B8
	[HideInInspector]
	[SerializeField]
	private FontStyle mFontStyle; //Field offset: 0x1BC
	[HideInInspector]
	[SerializeField]
	private 丄万丘专丕世三丙东 mAlignment; //Field offset: 0x1C0
	[HideInInspector]
	[SerializeField]
	private bool mEncoding; //Field offset: 0x1C4
	[HideInInspector]
	[SerializeField]
	private int mMaxLineCount; //Field offset: 0x1C8
	[HideInInspector]
	[SerializeField]
	private 丏丕下丘丕丆与丄世 mEffectStyle; //Field offset: 0x1CC
	[HideInInspector]
	[SerializeField]
	private Color mEffectColor; //Field offset: 0x1D0
	[HideInInspector]
	[SerializeField]
	private 且世专且丑且丁丛七 mSymbols; //Field offset: 0x1E0
	[HideInInspector]
	[SerializeField]
	private Vector2 mEffectDistance; //Field offset: 0x1E4
	[HideInInspector]
	[SerializeField]
	private 世丑丟丏业丄丗丄万 mOverflow; //Field offset: 0x1EC
	[HideInInspector]
	[SerializeField]
	private Material mMaterial; //Field offset: 0x1F0
	[HideInInspector]
	[SerializeField]
	private bool mApplyGradient; //Field offset: 0x1F8
	[HideInInspector]
	[SerializeField]
	private Color mGradientTop; //Field offset: 0x1FC
	[HideInInspector]
	[SerializeField]
	private Color mGradientBottom; //Field offset: 0x20C
	[HideInInspector]
	[SerializeField]
	private int mSpacingX; //Field offset: 0x21C
	[HideInInspector]
	[SerializeField]
	private int mSpacingY; //Field offset: 0x220
	[HideInInspector]
	[SerializeField]
	private bool mUseFloatSpacing; //Field offset: 0x224
	[HideInInspector]
	[SerializeField]
	private float mFloatSpacingX; //Field offset: 0x228
	[HideInInspector]
	[SerializeField]
	private float mFloatSpacingY; //Field offset: 0x22C
	[HideInInspector]
	[SerializeField]
	private bool mOverflowEllipsis; //Field offset: 0x230
	[HideInInspector]
	[SerializeField]
	private bool neverActLikeOutline8; //Field offset: 0x231
	[HideInInspector]
	[SerializeField]
	private bool mShrinkToFit; //Field offset: 0x232
	[HideInInspector]
	[SerializeField]
	private int mMaxLineWidth; //Field offset: 0x234
	[HideInInspector]
	[SerializeField]
	private int mMaxLineHeight; //Field offset: 0x238
	[HideInInspector]
	[SerializeField]
	private float mLineWidth; //Field offset: 0x23C
	[HideInInspector]
	[SerializeField]
	private bool mMultiline; //Field offset: 0x240
	private Font 专丗丗专丝且丘丙东; //Field offset: 0x248
	private float 丆世世丙丆丐丅丏丂; //Field offset: 0x250
	private bool 丑丗业丅且丕丄丗丌; //Field offset: 0x254
	private string 世丌丞一丞下且丞丑; //Field offset: 0x258
	private bool 丙丘丟丆丒丕不丟下; //Field offset: 0x260
	private Vector2 丗下丗丅丐丘丟下七; //Field offset: 0x264
	private float 三丑丞与七丕丘丄丕; //Field offset: 0x26C
	private int 丁丄丛丟丟丟丁丒不; //Field offset: 0x270
	private int 七世世丑丅专丙世丒; //Field offset: 0x274
	private int 丙丄丐不丗万丈丗丆; //Field offset: 0x278
	[SerializeField]
	private List<UILabel> copyTo; //Field offset: 0x280
	[SerializeField]
	private List<WidgetLayout> widgetLayouts; //Field offset: 0x288

	public Color 一专丛丑丝上丞专不
	{
		 get { } //Length: 14
		 set { } //Length: 143
	}

	[Obsolete("Use 'height' instead")]
	public int 丁丂且专丄丐专丄丕
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public bool 丁丟丐丈丄丝丐东与
	{
		 get { } //Length: 8
		 set { } //Length: 35
	}

	public 世丑丟丏业丄丗丄万 七七丟丆丆丅丑丌一
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	public int 七丗丝丆丌丐丌七丌
	{
		 get { } //Length: 125
	}

	public float 七丝不与且丝业丛三
	{
		 get { } //Length: 30
	}

	private bool 丄丁丛丐不丑丛一专
	{
		 get { } //Length: 150
	}

	public string 丄七丏丝万万丈三且
	{
		 get { } //Length: 8
		 set { } //Length: 288
	}

	[Obsolete("Use 'overflowMethod == UILabel.Overflow.ShrinkContent' instead")]
	public bool 丅丂丅丈丐丌丆丞丏
	{
		 get { } //Length: 11
		 set { } //Length: 35
	}

	private bool 丅万丏专七丆丞丒丙
	{
		 get { } //Length: 8
		 set { } //Length: 23
	}

	public 丏丕下丘丕丆与丄世 丅丘业丄丗丞丞业不
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	public int 丅业丒丕七丌专且丝
	{
		 get { } //Length: 204
	}

	public 且世专且丑且丁丛七 丆丂丝丗丆三与丛万
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	public float 丆与丑丒与一专下不
	{
		 get { } //Length: 30
	}

	public float 三丌丛七业世丏万丗
	{
		 get { } //Length: 9
		 set { } //Length: 78
	}

	public Font 上丆与丕万三与不丆
	{
		 get { } //Length: 196
		 set { } //Length: 436
	}

	public float 上丟上万丙丟东丝且
	{
		 get { } //Length: 9
		 set { } //Length: 78
	}

	public Object 下与上业丐不七丘丈
	{
		 get { } //Length: 20
		 set { } //Length: 649
	}

	public int 下且下丐丕丟丒三丕
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public Color 下丕专丆丑丝丗丛业
	{
		 get { } //Length: 14
		 set { } //Length: 152
	}

	public override Vector3[] 丌一与丘一丛专丕丐
	{
		 get { } //Length: 46
	}

	public int 不丑丄一世丌丙东丄
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	[Obsolete("Use 'width' instead")]
	public int 与东七一业丟专与且
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public override Vector3[] 丏与三丘不丑丈东东
	{
		 get { } //Length: 46
	}

	public bool 丐丕丙丆专丙丈七丆
	{
		 get { } //Length: 8
		 set { } //Length: 26
	}

	public override Vector4 丐东下丄丏丑丞丌专
	{
		 get { } //Length: 77
	}

	public Color 丑一一东丁且丟丑丞
	{
		 get { } //Length: 14
		 set { } //Length: 152
	}

	public Vector2 丒丂丁丞丁下下一丟
	{
		 get { } //Length: 70
	}

	public override bool 丒丄丞丄丛专丁丆丘
	{
		 get { } //Length: 44
	}

	public Vector2 专丄丌下丆丗丒世世
	{
		 get { } //Length: 25
		 set { } //Length: 88
	}

	public override Material 丗一丗世丟三丟丘业
	{
		 get { } //Length: 274
		 set { } //Length: 165
	}

	private bool 且丙业丑专丁丅丏丛
	{
		 get { } //Length: 126
	}

	public 丄万丘专丕世三丙东 丕丁丙丒丟东专丝丞
	{
		 get { } //Length: 7
		 set { } //Length: 33
	}

	public bool 丕万丑丆且丄丅世丆
	{
		 get { } //Length: 8
		 set { } //Length: 35
	}

	public UIFont 丙上三丈万丝丞世东
	{
		 get { } //Length: 8
		 set { } //Length: 190
	}

	public int 业丂丅丐丐丛丛东且
	{
		 get { } //Length: 7
		 set { } //Length: 54
	}

	public override Vector2 丛一不丑丂丅一丁丄
	{
		 get { } //Length: 46
	}

	public bool 丛丑三不且丄丄与丙
	{
		 get { } //Length: 8
		 set { } //Length: 26
	}

	[Obsolete("Use UILabel.bitmapFont instead")]
	public UIFont 丛专世上一丈下专丘
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string 丛专丙丄专丒东业丆
	{
		 get { } //Length: 8
	}

	public string 丛丕万丛七不专专丆
	{
		 get { } //Length: 116
	}

	public bool 丛丝世世丌业世丛东
	{
		 get { } //Length: 11
		 set { } //Length: 46
	}

	public override bool 丝丗丑丙万与业上三
	{
		 get { } //Length: 53
	}

	public int 丞丙万三丒专丏东丐
	{
		 get { } //Length: 7
		 set { } //Length: 61
	}

	public string 丞丟丟丙三丗丈丘丙
	{
		 get { } //Length: 8
	}

	public FontStyle 丟丅三丈丆丆丄与一
	{
		 get { } //Length: 7
		 set { } //Length: 33
	}

	private static UILabel() { }

	public UILabel() { }

	public Vector2 ApplyOffset(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, int 世丛丕丕万且丛丂下) { }

	public void ApplyShadow(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东, int 世丛丕丕万且丛丂下, int 丝世丝丝万丂丘业专, float 丈丘专丁丒万丄丒丝, float 专丝丌不丞丁丕上丂) { }

	public void AssumeNaturalSize() { }

	public int CalculateOffsetToFit(string 丄七丏丝万万丈三且) { }

	public 丄万丘专丕世三丙东 get_alignment() { }

	public Object get_ambigiousFont() { }

	public bool get_applyGradient() { }

	public UIFont get_bitmapFont() { }

	public int get_defaultFontSize() { }

	public override Vector4 get_drawingDimensions() { }

	public Color get_effectColor() { }

	public Vector2 get_effectDistance() { }

	public float get_effectiveSpacingX() { }

	public float get_effectiveSpacingY() { }

	public 丏丕下丘丕丆与丄世 get_effectStyle() { }

	public int get_finalFontSize() { }

	public float get_floatSpacingX() { }

	public float get_floatSpacingY() { }

	public UIFont get_font() { }

	public int get_fontSize() { }

	public FontStyle get_fontStyle() { }

	public string get_FontTerm() { }

	public Color get_gradientBottom() { }

	public Color get_gradientTop() { }

	public override bool get_isAnchoredHorizontally() { }

	public override bool get_isAnchoredVertically() { }

	public int get_lineHeight() { }

	public int get_lineWidth() { }

	public override Vector3[] get_localCorners() { }

	public override Vector2 get_localSize() { }

	public override Material get_material() { }

	public int get_maxLineCount() { }

	public bool get_multiLine() { }

	public bool get_overflowEllipsis() { }

	public 世丑丟丏业丄丗丄万 get_overflowMethod() { }

	public Vector2 get_printedSize() { }

	public string get_processedText() { }

	public bool get_shrinkToFit() { }

	public int get_spacingX() { }

	public int get_spacingY() { }

	public bool get_supportEncoding() { }

	public 且世专且丑且丁丛七 get_symbolStyle() { }

	public string get_text() { }

	public string get_TextTerm() { }

	public Font get_trueTypeFont() { }

	public bool get_useFloatSpacing() { }

	public override Vector3[] get_worldCorners() { }

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector2 丟丄丈丑丐丈东丒世) { }

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector3 丕丟丌丑一丄丕东丙) { }

	public int GetCharacterIndex(int 上不丁上万丁专丗丛, KeyCode 丈丟丐与三丕丈万七) { }

	public int GetCharacterIndexAtPosition(Vector2 丟丄丈丑丐丈东丒世, bool 丈七丐丞丙世丑三丈) { }

	public int GetCharacterIndexAtPosition(Vector3 丕丟丌丑一丄丕东丙, bool 丈七丐丞丙世丑三丈) { }

	public override Vector3[] GetSides(Transform 万丅丑且世丙业丗丏) { }

	public string GetUrlAtCharacterIndex(int 与丌丁丆丛下丗丈丞) { }

	public string GetUrlAtPosition(Vector2 丟丄丈丑丐丈东丒世) { }

	public string GetUrlAtPosition(Vector3 丕丟丌丑一丄丕东丙) { }

	public string GetWordAtCharacterIndex(int 与丌丁丆丛下丗丈丞) { }

	public string GetWordAtPosition(Vector2 丟丄丈丑丐丈东丒世) { }

	public string GetWordAtPosition(Vector3 丕丟丌丑一丄丕东丙) { }

	public override void MakePixelPerfect() { }

	public override void MarkAsChanged() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void OnFill(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东) { }

	public void OnLocalize() { }

	public void PrintOverlay(int 世丛丕丕万且丛丂下, int 丝世丝丝万丂丘业专, 丏三丄丕丗丁丆专下 世一丟丅丄且丈丘丛, 丏三丄丕丗丁丆专下 丂下丛丙丘丝业上丅, Color 丒专丙不丅丞丙三万, Color 丑丒不七丑丘丙业丘) { }

	public void ProcessText() { }

	public void set_alignment(丄万丘专丕世三丙东 丁丗世下七丒丑丏丒) { }

	public void set_ambigiousFont(Object 丁丗世下七丒丑丏丒) { }

	public void set_applyGradient(bool 丁丗世下七丒丑丏丒) { }

	public void set_bitmapFont(UIFont 丁丗世下七丒丑丏丒) { }

	public void set_effectColor(Color 丁丗世下七丒丑丏丒) { }

	public void set_effectDistance(Vector2 丁丗世下七丒丑丏丒) { }

	public void set_effectStyle(丏丕下丘丕丆与丄世 丁丗世下七丒丑丏丒) { }

	public void set_floatSpacingX(float 丁丗世下七丒丑丏丒) { }

	public void set_floatSpacingY(float 丁丗世下七丒丑丏丒) { }

	public void set_font(UIFont 丁丗世下七丒丑丏丒) { }

	public void set_fontSize(int 丁丗世下七丒丑丏丒) { }

	public void set_fontStyle(FontStyle 丁丗世下七丒丑丏丒) { }

	public void set_gradientBottom(Color 丁丗世下七丒丑丏丒) { }

	public void set_gradientTop(Color 丁丗世下七丒丑丏丒) { }

	public void set_lineHeight(int 丁丗世下七丒丑丏丒) { }

	public void set_lineWidth(int 丁丗世下七丒丑丏丒) { }

	public override void set_material(Material 丁丗世下七丒丑丏丒) { }

	public void set_maxLineCount(int 丁丗世下七丒丑丏丒) { }

	public void set_multiLine(bool 丁丗世下七丒丑丏丒) { }

	public void set_overflowEllipsis(bool 丁丗世下七丒丑丏丒) { }

	public void set_overflowMethod(世丑丟丏业丄丗丄万 丁丗世下七丒丑丏丒) { }

	public void set_shrinkToFit(bool 丁丗世下七丒丑丏丒) { }

	public void set_spacingX(int 丁丗世下七丒丑丏丒) { }

	public void set_spacingY(int 丁丗世下七丒丑丏丒) { }

	public void set_supportEncoding(bool 丁丗世下七丒丑丏丒) { }

	public void set_symbolStyle(且世专且丑且丁丛七 丁丗世下七丒丑丏丒) { }

	public void set_text(string 丁丗世下七丒丑丏丒) { }

	public void set_trueTypeFont(Font 丁丗世下七丒丑丏丒) { }

	public void set_useFloatSpacing(bool 丁丗世下七丒丑丏丒) { }

	public void SetCurrentPercent() { }

	public void SetCurrentProgress() { }

	public void SetCurrentSelection() { }

	public void SetFontTerm(string 丄东业业业上丝丘丝) { }

	public void SetTextTerm(string 丗与丟丌上丝上丕专) { }

	public void UpdateNGUIText() { }

	public bool Wrap(string 丄七丏丝万万丈三且, out string 丂丛东丂下专丒与丁, int 丁丞丆丐丑不下丑世) { }

	public bool Wrap(string 丄七丏丝万万丈三且, out string 丂丛东丂下专丒与丁) { }

	private void 丁丗上世丅丐丂七东() { }

	private bool 丂一丈业丙丄东且丝() { }

	protected override void 丈下不丁丘丅丁丏丟() { }

	protected override void 上丐丁与丗七与与且() { }

	private bool 下丆丗与丆丂丝丝丅() { }

	private bool 下丝丗丒业且一丝下() { }

	private void 不丏丌丗丁一丟丒丄(bool 丁丗世下七丒丑丏丒) { }

	protected override void 丗上上丁与丒丞下丑() { }

	private static void 丗下东丛丈一专丘丟(Font 丛专世上一丈下专丘) { }

	protected void 世丛丌丁丘丙丝丒丑(Font 丆丂下丞七万业且丞) { }

	private void 丘与丞丈丁上丈丙与(bool 专业且与东丌丑丈丕, bool 不专世丁不丄上丆丌) { }

	protected override void 丘丞丂上丒业丅一上() { }

	private void 丛丛下丕丏丅丈三与(bool 上丙丁三丄丈丘丞丞) { }

}
