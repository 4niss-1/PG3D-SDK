//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Label")]
[ExecuteInEditMode]
public class UILabel : UIWidget
{
	internal enum 丂世丄不丈丁丛丐世 : int
	{
		Never = 0,
		OnDesktop = 1,
		Always = 2,
	}

	internal enum 与一上丙业丐丝丏丝 : int
	{
		None = 0,
		Shadow = 1,
		Outline = 2,
		Outline8 = 3,
	}

	internal enum 丟丙丁七丄丗万丆丏 : int
	{
		ShrinkContent = 0,
		ClampContent = 1,
		ResizeFreely = 2,
		ResizeHeight = 3,
	}

	private static 丆不丆丐丈世丕东丏<UILabel> 丙丌丈丛丛丑丛丏丐; //Field offset: 0x0
	private static Dictionary<Font, Int32> 丈万万丌丛丐丐七丄; //Field offset: 0x8
	private static List<UIDrawCall> 丘与丕丈丛丌世与丕; //Field offset: 0x10
	private static bool 丕丗丆业丗丞上与专; //Field offset: 0x18
	private static 丆不丆丐丈世丕东丏<Vector3> 丟丄一上一丑丆不丏; //Field offset: 0x20
	private static 丆不丆丐丈世丕东丏<Int32> 丝丕丘且丅与万丗丅; //Field offset: 0x28
	private static 丆不丆丐丈世丕东丏<Vector3> 七三一丐丄丄丆丑丝; //Field offset: 0x30
	private static 丆不丆丐丈世丕东丏<Vector2> 丒东丅万万专丕不丌; //Field offset: 0x38
	private static 丆不丆丐丈世丕东丏<Color32> 丐三下丝世丞东丁丁; //Field offset: 0x40
	public 丂世丄不丈丁丛丐世 keepCrispWhenShrunk; //Field offset: 0x180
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
	private 丑丂丑一上丛下丕丟 mAlignment; //Field offset: 0x1C0
	[HideInInspector]
	[SerializeField]
	private bool mEncoding; //Field offset: 0x1C4
	[HideInInspector]
	[SerializeField]
	private int mMaxLineCount; //Field offset: 0x1C8
	[HideInInspector]
	[SerializeField]
	private 与一上丙业丐丝丏丝 mEffectStyle; //Field offset: 0x1CC
	[HideInInspector]
	[SerializeField]
	private Color mEffectColor; //Field offset: 0x1D0
	[HideInInspector]
	[SerializeField]
	private 丄丄丒丙东丝丌东丝 mSymbols; //Field offset: 0x1E0
	[HideInInspector]
	[SerializeField]
	private Vector2 mEffectDistance; //Field offset: 0x1E4
	[HideInInspector]
	[SerializeField]
	private 丟丙丁七丄丗万丆丏 mOverflow; //Field offset: 0x1EC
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
	private Font 世下不丘丞上丄七丄; //Field offset: 0x248
	private float 丄丆上业且丌丐丅丒; //Field offset: 0x250
	private bool 丗一丒与业丆专丈与; //Field offset: 0x254
	private string 万万与丑丁丒丒丙丒; //Field offset: 0x258
	private bool 丒不丒丅世世丘丐丛; //Field offset: 0x260
	private Vector2 丐三丞不丗丐丏三丘; //Field offset: 0x264
	private float 丏丁下丞万丒丑万丞; //Field offset: 0x26C
	private int 不丝世丑丞上丑万上; //Field offset: 0x270
	private int 丝丌不丑丕东丞丏一; //Field offset: 0x274
	private int 丕丐下丑丒丗丗一丗; //Field offset: 0x278
	[SerializeField]
	private List<UILabel> copyTo; //Field offset: 0x280
	[SerializeField]
	private List<WidgetLayout> widgetLayouts; //Field offset: 0x288

	public UIFont 一专与下七丁丐丙丛
	{
		 get { } //Length: 8
		 set { } //Length: 190
	}

	public string 丁业丞万丌丄丘丕上
	{
		 get { } //Length: 8
		 set { } //Length: 288
	}

	public int 丁丛业丟丙丞世上且
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public virtual bool 丂丌丟丏丟丛丛一万
	{
		 get { } //Length: 53
	}

	public virtual Vector4 丂丛上上丘丂专万丆
	{
		 get { } //Length: 77
	}

	public virtual Vector2 丄丂七且丒七丒三七
	{
		 get { } //Length: 46
	}

	public string 丄丂丙丒一丑七丄丙
	{
		 get { } //Length: 8
	}

	public float 丅丟丂丐丞上丏世丙
	{
		 get { } //Length: 9
		 set { } //Length: 78
	}

	private bool 丆下丐丛丆丁与专丕
	{
		private get { } //Length: 8
		private set { } //Length: 23
	}

	public Vector2 丆丏丂世丐丁丑丒丞
	{
		 get { } //Length: 25
		 set { } //Length: 88
	}

	public Vector2 丆丘丌丆丐丙上丄丗
	{
		 get { } //Length: 70
	}

	public float 万丏不世丐丌下三世
	{
		 get { } //Length: 30
	}

	public virtual Vector3[] 万专丆丗且丙丒丙专
	{
		 get { } //Length: 46
	}

	private bool 万丗七一丞与丙东丝
	{
		private get { } //Length: 126
	}

	public bool 万丕丈七业不丛一丙
	{
		 get { } //Length: 11
		 set { } //Length: 46
	}

	public float 上丏丅丟丗下丞东东
	{
		 get { } //Length: 9
		 set { } //Length: 78
	}

	[Obsolete("Use 'height' instead")]
	public int 上且万下丐丌三丕业
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public Color 下丆丏丏丘业与丆丕
	{
		 get { } //Length: 14
		 set { } //Length: 152
	}

	public Color 丌丁丗丞丞三丈丕丘
	{
		 get { } //Length: 14
		 set { } //Length: 143
	}

	public float 丌下一三不丙丏三丟
	{
		 get { } //Length: 30
	}

	public 丟丙丁七丄丗万丆丏 与七丘丙丘七丒专且
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	public int 与下一东丟丕业丞丑
	{
		 get { } //Length: 7
		 set { } //Length: 54
	}

	public 与一上丙业丐丝丏丝 丏不丒丐丒世丗丑丑
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	public virtual Material 丏与丆丁世一丅丂丌
	{
		 get { } //Length: 274
		 set { } //Length: 165
	}

	public int 丐丁且丟丅丙丁丑专
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public virtual bool 丐丆丑丝丛丕丄丏丏
	{
		 get { } //Length: 44
	}

	[Obsolete("Use 'overflowMethod == UILabel.Overflow.ShrinkContent' instead")]
	public bool 丑专万东丙且业丐不
	{
		 get { } //Length: 11
		 set { } //Length: 35
	}

	public virtual Vector3[] 丒与丝丐丒丛丄丙丌
	{
		 get { } //Length: 46
	}

	public bool 丗丗且丅丟万业丑丞
	{
		 get { } //Length: 8
		 set { } //Length: 26
	}

	public Color 且丂丄丅丗下丟丌业
	{
		 get { } //Length: 14
		 set { } //Length: 152
	}

	[Obsolete("Use UILabel.bitmapFont instead")]
	public UIFont 且丈丄丆三丕丌且丁
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int 且丏上丛丞丂与上丛
	{
		 get { } //Length: 125
	}

	public Font 且丛专一丕丙丝丏丒
	{
		 get { } //Length: 196
		 set { } //Length: 436
	}

	public bool 丕丌三世下丘东丒丝
	{
		 get { } //Length: 8
		 set { } //Length: 35
	}

	public bool 世业丒丗丞丌丗丞丛
	{
		 get { } //Length: 8
		 set { } //Length: 26
	}

	public FontStyle 丘下世与丆不丆与丘
	{
		 get { } //Length: 7
		 set { } //Length: 33
	}

	public 丑丂丑一上丛下丕丟 丘不七丒业丘七东丌
	{
		 get { } //Length: 7
		 set { } //Length: 33
	}

	public string 丙丈一丝丒且丝丒丅
	{
		 get { } //Length: 116
	}

	public bool 丙丒与不专丅丝丛丞
	{
		 get { } //Length: 8
		 set { } //Length: 35
	}

	private bool 业丝丝丟丏丄三丒丞
	{
		private get { } //Length: 150
	}

	public int 丛丞东丞丛丌丒丁七
	{
		 get { } //Length: 7
		 set { } //Length: 61
	}

	public object 东丏丙丟丌万丌丄业
	{
		 get { } //Length: 20
		 set { } //Length: 649
	}

	public int 丝丙万且专丑一上丙
	{
		 get { } //Length: 204
	}

	public string 丞与丗丐丁且丙一世
	{
		 get { } //Length: 8
	}

	[Obsolete("Use 'width' instead")]
	public int 丟丒与下一丝丘丌丂
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public 丄丄丒丙东丝丌东丝 丟东下业东丞上丒万
	{
		 get { } //Length: 7
		 set { } //Length: 26
	}

	private static UILabel() { }

	public UILabel() { }

	public Vector2 ApplyOffset(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, int 丆丕且与丂丈丂丌上) { }

	public void ApplyShadow(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一, int 丆丕且与丂丈丂丌上, int 三丙丟丝且万丌下世, float 且三业与丅一丐丒丝, float 丞丘丞丒丅三三丞丅) { }

	public void AssumeNaturalSize() { }

	public int CalculateOffsetToFit(string 丁业丞万丌丄丘丕上) { }

	public 丑丂丑一上丛下丕丟 get_alignment() { }

	public object get_ambigiousFont() { }

	public bool get_applyGradient() { }

	public UIFont get_bitmapFont() { }

	public int get_defaultFontSize() { }

	public virtual Vector4 get_drawingDimensions() { }

	public Color get_effectColor() { }

	public Vector2 get_effectDistance() { }

	public float get_effectiveSpacingX() { }

	public float get_effectiveSpacingY() { }

	public 与一上丙业丐丝丏丝 get_effectStyle() { }

	public int get_finalFontSize() { }

	public float get_floatSpacingX() { }

	public float get_floatSpacingY() { }

	public UIFont get_font() { }

	public int get_fontSize() { }

	public FontStyle get_fontStyle() { }

	public string get_FontTerm() { }

	public Color get_gradientBottom() { }

	public Color get_gradientTop() { }

	public virtual bool get_isAnchoredHorizontally() { }

	public virtual bool get_isAnchoredVertically() { }

	public int get_lineHeight() { }

	public int get_lineWidth() { }

	public virtual Vector3[] get_localCorners() { }

	public virtual Vector2 get_localSize() { }

	public virtual Material get_material() { }

	public int get_maxLineCount() { }

	public bool get_multiLine() { }

	public bool get_overflowEllipsis() { }

	public 丟丙丁七丄丗万丆丏 get_overflowMethod() { }

	public Vector2 get_printedSize() { }

	public string get_processedText() { }

	public bool get_shrinkToFit() { }

	public int get_spacingX() { }

	public int get_spacingY() { }

	public bool get_supportEncoding() { }

	public 丄丄丒丙东丝丌东丝 get_symbolStyle() { }

	public string get_text() { }

	public string get_TextTerm() { }

	public Font get_trueTypeFont() { }

	public bool get_useFloatSpacing() { }

	public virtual Vector3[] get_worldCorners() { }

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector2 丞丟一丞丘与丒丐丙) { }

	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector3 丘丈下万丕丌丌丌丘) { }

	public int GetCharacterIndex(int 丁丂丏丙且丘丘业丑, KeyCode 一且丂业丕万且丆与) { }

	public int GetCharacterIndexAtPosition(Vector2 丞丟一丞丘与丒丐丙, bool 丙与丙丆上丞丘丈上) { }

	public int GetCharacterIndexAtPosition(Vector3 丘丈下万丕丌丌丌丘, bool 丙与丙丆上丞丘丈上) { }

	public virtual Vector3[] GetSides(Transform 且丂丙丑七丁丟丏下) { }

	public string GetUrlAtCharacterIndex(int 丌三三丌丁丙东丝丅) { }

	public string GetUrlAtPosition(Vector2 丞丟一丞丘与丒丐丙) { }

	public string GetUrlAtPosition(Vector3 丘丈下万丕丌丌丌丘) { }

	public string GetWordAtCharacterIndex(int 丌三三丌丁丙东丝丅) { }

	public string GetWordAtPosition(Vector2 丞丟一丞丘与丒丐丙) { }

	public string GetWordAtPosition(Vector3 丘丈下万丕丌丌丌丘) { }

	public virtual void MakePixelPerfect() { }

	public virtual void MarkAsChanged() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void OnFill(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一) { }

	public void OnLocalize() { }

	public void PrintOverlay(int 丆丕且与丂丈丂丌上, int 三丙丟丝且万丌下世, 东丝丛丛丛丝丒丄丌 专丙丑丈丕丞丈三丞, 东丝丛丛丛丝丒丄丌 丏丙丄与下且丐丁丂, Color 丐丅上丌与且丞丟东, Color 上丞业丆与丞丐丐丕) { }

	public void ProcessText() { }

	public void set_alignment(丑丂丑一上丛下丕丟 丒丂丐丘丂三丅丐丕) { }

	public void set_ambigiousFont(object 丒丂丐丘丂三丅丐丕) { }

	public void set_applyGradient(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_bitmapFont(UIFont 丒丂丐丘丂三丅丐丕) { }

	public void set_effectColor(Color 丒丂丐丘丂三丅丐丕) { }

	public void set_effectDistance(Vector2 丒丂丐丘丂三丅丐丕) { }

	public void set_effectStyle(与一上丙业丐丝丏丝 丒丂丐丘丂三丅丐丕) { }

	public void set_floatSpacingX(float 丒丂丐丘丂三丅丐丕) { }

	public void set_floatSpacingY(float 丒丂丐丘丂三丅丐丕) { }

	public void set_font(UIFont 丒丂丐丘丂三丅丐丕) { }

	public void set_fontSize(int 丒丂丐丘丂三丅丐丕) { }

	public void set_fontStyle(FontStyle 丒丂丐丘丂三丅丐丕) { }

	public void set_gradientBottom(Color 丒丂丐丘丂三丅丐丕) { }

	public void set_gradientTop(Color 丒丂丐丘丂三丅丐丕) { }

	public void set_lineHeight(int 丒丂丐丘丂三丅丐丕) { }

	public void set_lineWidth(int 丒丂丐丘丂三丅丐丕) { }

	public virtual void set_material(Material 丒丂丐丘丂三丅丐丕) { }

	public void set_maxLineCount(int 丒丂丐丘丂三丅丐丕) { }

	public void set_multiLine(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_overflowEllipsis(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_overflowMethod(丟丙丁七丄丗万丆丏 丒丂丐丘丂三丅丐丕) { }

	public void set_shrinkToFit(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_spacingX(int 丒丂丐丘丂三丅丐丕) { }

	public void set_spacingY(int 丒丂丐丘丂三丅丐丕) { }

	public void set_supportEncoding(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_symbolStyle(丄丄丒丙东丝丌东丝 丒丂丐丘丂三丅丐丕) { }

	public void set_text(string 丒丂丐丘丂三丅丐丕) { }

	public void set_trueTypeFont(Font 丒丂丐丘丂三丅丐丕) { }

	public void set_useFloatSpacing(bool 丒丂丐丘丂三丅丐丕) { }

	public void SetCurrentPercent() { }

	public void SetCurrentProgress() { }

	public void SetCurrentSelection() { }

	public void SetFontTerm(string 且下业专丙业丌丘丅) { }

	public void SetTextTerm(string 丕且一不丂丄万丌丑) { }

	public void UpdateNGUIText() { }

	public bool Wrap(string 丁业丞万丌丄丘丕上, out string 丑一七世丙丅三丞且, int 丗丕丒丏业丐三丗丟) { }

	public bool Wrap(string 丁业丞万丌丄丘丕上, out string 丑一七世丙丅三丞且) { }

	private bool 丆丂三丟与丏不丝世() { }

	private void 丈丘丈丌丏丁一丕世(bool 丟上丁七上丐七丅丐) { }

	protected void 丌且丛三世丞丑一丞(Font 七丅丆丂下不丂丕丙) { }

	private bool 不丌丐丝丒丄丙丘丆() { }

	private static void 丒与丐丗丒一丐三丌(Font 且丈丄丆三丕丌且丁) { }

	private void 丒丟业丒一业一不丁(bool 丟丏丒七丅世丟丏世, bool 丟万丂丐丑丂东丑丌) { }

	protected virtual void 丘专东专东丁丞丐丞() { }

	private void 丘东丟丑丛上世丒丘(bool 丒丂丐丘丂三丅丐丕) { }

	protected virtual void 丛与上丂丟七三丛丟() { }

	protected virtual void 东丗一丑丒丘丟丞丌() { }

	protected virtual void 东丙专丕业丆丟丑万() { }

	private bool 丝丁世丑上丟三丏丆() { }

	private void 丟丘丈丄丁丆专东且() { }

}
