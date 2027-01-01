namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Legacy/Text", 100)]
[RequireComponent(typeof(CanvasRenderer))]
public class Text : MaskableGraphic, ILayoutElement
{
	protected static Material s_DefaultText; //Field offset: 0x0
	[SerializeField]
	private FontData m_FontData; //Field offset: 0xE0
	[SerializeField]
	[TextArea(3, 10)]
	protected string m_Text; //Field offset: 0xE8
	private TextGenerator m_TextCache; //Field offset: 0xF0
	private TextGenerator m_TextCacheForLayout; //Field offset: 0xF8
	protected bool m_DisableFontTextureRebuiltCallback; //Field offset: 0x100
	private readonly UIVertex[] m_TempVerts; //Field offset: 0x108

	public bool alignByGeometry
	{
		 get { } //Length: 30
		 set { } //Length: 58
	}

	public TextAnchor alignment
	{
		 get { } //Length: 29
		 set { } //Length: 87
	}

	public TextGenerator cachedTextGenerator
	{
		 get { } //Length: 172
	}

	public TextGenerator cachedTextGeneratorForLayout
	{
		 get { } //Length: 115
	}

	public virtual float flexibleHeight
	{
		 get { } //Length: 9
	}

	public virtual float flexibleWidth
	{
		 get { } //Length: 9
	}

	public Font font
	{
		 get { } //Length: 30
		 set { } //Length: 285
	}

	public int fontSize
	{
		 get { } //Length: 29
		 set { } //Length: 87
	}

	public FontStyle fontStyle
	{
		 get { } //Length: 29
		 set { } //Length: 87
	}

	public HorizontalWrapMode horizontalOverflow
	{
		 get { } //Length: 29
		 set { } //Length: 87
	}

	public virtual int layoutPriority
	{
		 get { } //Length: 3
	}

	public float lineSpacing
	{
		 get { } //Length: 31
		 set { } //Length: 96
	}

	public override Texture mainTexture
	{
		 get { } //Length: 499
	}

	public virtual float minHeight
	{
		 get { } //Length: 4
	}

	public virtual float minWidth
	{
		 get { } //Length: 4
	}

	public float pixelsPerUnit
	{
		 get { } //Length: 363
	}

	public virtual float preferredHeight
	{
		 get { } //Length: 311
	}

	public virtual float preferredWidth
	{
		 get { } //Length: 284
	}

	public bool resizeTextForBestFit
	{
		 get { } //Length: 30
		 set { } //Length: 87
	}

	public int resizeTextMaxSize
	{
		 get { } //Length: 29
		 set { } //Length: 87
	}

	public int resizeTextMinSize
	{
		 get { } //Length: 29
		 set { } //Length: 87
	}

	public bool supportRichText
	{
		 get { } //Length: 30
		 set { } //Length: 87
	}

	public virtual string text
	{
		 get { } //Length: 8
		 set { } //Length: 238
	}

	public VerticalWrapMode verticalOverflow
	{
		 get { } //Length: 29
		 set { } //Length: 87
	}

	protected Text() { }

	internal void AssignDefaultFont() { }

	internal void AssignDefaultFontIfNecessary() { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public virtual void CalculateLayoutInputVertical() { }

	public void FontTextureChanged() { }

	public bool get_alignByGeometry() { }

	public TextAnchor get_alignment() { }

	public TextGenerator get_cachedTextGenerator() { }

	public TextGenerator get_cachedTextGeneratorForLayout() { }

	public virtual float get_flexibleHeight() { }

	public virtual float get_flexibleWidth() { }

	public Font get_font() { }

	public int get_fontSize() { }

	public FontStyle get_fontStyle() { }

	public HorizontalWrapMode get_horizontalOverflow() { }

	public virtual int get_layoutPriority() { }

	public float get_lineSpacing() { }

	public override Texture get_mainTexture() { }

	public virtual float get_minHeight() { }

	public virtual float get_minWidth() { }

	public float get_pixelsPerUnit() { }

	public virtual float get_preferredHeight() { }

	public virtual float get_preferredWidth() { }

	public bool get_resizeTextForBestFit() { }

	public int get_resizeTextMaxSize() { }

	public int get_resizeTextMinSize() { }

	public bool get_supportRichText() { }

	public virtual string get_text() { }

	public VerticalWrapMode get_verticalOverflow() { }

	public TextGenerationSettings GetGenerationSettings(Vector2 extents) { }

	public static Vector2 GetTextAnchorPivot(TextAnchor anchor) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnPopulateMesh(VertexHelper toFill) { }

	public void set_alignByGeometry(bool value) { }

	public void set_alignment(TextAnchor value) { }

	public void set_font(Font value) { }

	public void set_fontSize(int value) { }

	public void set_fontStyle(FontStyle value) { }

	public void set_horizontalOverflow(HorizontalWrapMode value) { }

	public void set_lineSpacing(float value) { }

	public void set_resizeTextForBestFit(bool value) { }

	public void set_resizeTextMaxSize(int value) { }

	public void set_resizeTextMinSize(int value) { }

	public void set_supportRichText(bool value) { }

	public virtual void set_text(string value) { }

	public void set_verticalOverflow(VerticalWrapMode value) { }

	protected override void UpdateGeometry() { }

}
