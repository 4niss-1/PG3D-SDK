namespace UnityEngine.UIElements;

internal class InlineStyleAccess : StyleValueCollection, IStyle
{
	internal struct InlineRule
	{
		public StyleSheet sheet; //Field offset: 0x0
		public StyleRule rule; //Field offset: 0x8

	}

	private static StylePropertyReader s_StylePropertyReader; //Field offset: 0x0
	private List<StyleValueManaged> m_ValuesManaged; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private VisualElement <ve>k__BackingField; //Field offset: 0x20
	private bool m_HasInlineCursor; //Field offset: 0x28
	private StyleCursor m_InlineCursor; //Field offset: 0x30
	private bool m_HasInlineTextShadow; //Field offset: 0x50
	private StyleTextShadow m_InlineTextShadow; //Field offset: 0x54
	private bool m_HasInlineTextAutoSize; //Field offset: 0x74
	private StyleTextAutoSize m_InlineTextAutoSize; //Field offset: 0x78
	private bool m_HasInlineTransformOrigin; //Field offset: 0x90
	private StyleTransformOrigin m_InlineTransformOrigin; //Field offset: 0x94
	private bool m_HasInlineTranslate; //Field offset: 0xAC
	private StyleTranslate m_InlineTranslateOperation; //Field offset: 0xB0
	private bool m_HasInlineRotate; //Field offset: 0xCC
	private StyleRotate m_InlineRotateOperation; //Field offset: 0xD0
	private bool m_HasInlineScale; //Field offset: 0xEC
	private StyleScale m_InlineScale; //Field offset: 0xF0
	private bool m_HasInlineBackgroundSize; //Field offset: 0x104
	public StyleBackgroundSize m_InlineBackgroundSize; //Field offset: 0x108
	private bool m_HasInlineFilter; //Field offset: 0x120
	public StyleList<FilterFunction> m_InlineFilter; //Field offset: 0x128
	private InlineRule m_InlineRule; //Field offset: 0x138

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.alignContent
	{
		 get { } //Length: 135
		 set { } //Length: 173
	}

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.alignItems
	{
		 get { } //Length: 135
		 set { } //Length: 173
	}

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.alignSelf
	{
		 get { } //Length: 135
		 set { } //Length: 173
	}

	private StyleRatio UnityEngine.UIElements.IStyle.aspectRatio
	{
		 get { } //Length: 15
		 set { } //Length: 470
	}

	private StyleColor UnityEngine.UIElements.IStyle.backgroundColor
	{
		 get { } //Length: 60
		 set { } //Length: 109
	}

	private StyleBackground UnityEngine.UIElements.IStyle.backgroundImage
	{
		 get { } //Length: 77
		 set { } //Length: 122
	}

	private StyleBackgroundPosition UnityEngine.UIElements.IStyle.backgroundPositionX
	{
		 get { } //Length: 49
		 set { } //Length: 102
	}

	private StyleBackgroundPosition UnityEngine.UIElements.IStyle.backgroundPositionY
	{
		 get { } //Length: 49
		 set { } //Length: 102
	}

	private StyleBackgroundRepeat UnityEngine.UIElements.IStyle.backgroundRepeat
	{
		 get { } //Length: 59
		 set { } //Length: 390
	}

	private StyleBackgroundSize UnityEngine.UIElements.IStyle.backgroundSize
	{
		 get { } //Length: 104
		 set { } //Length: 392
	}

	private StyleColor UnityEngine.UIElements.IStyle.borderBottomColor
	{
		 get { } //Length: 60
		 set { } //Length: 109
	}

	private StyleLength UnityEngine.UIElements.IStyle.borderBottomLeftRadius
	{
		 get { } //Length: 59
		 set { } //Length: 111
	}

	private StyleLength UnityEngine.UIElements.IStyle.borderBottomRightRadius
	{
		 get { } //Length: 59
		 set { } //Length: 111
	}

	private StyleFloat UnityEngine.UIElements.IStyle.borderBottomWidth
	{
		 get { } //Length: 15
		 set { } //Length: 137
	}

	private StyleColor UnityEngine.UIElements.IStyle.borderLeftColor
	{
		 get { } //Length: 60
		 set { } //Length: 109
	}

	private StyleFloat UnityEngine.UIElements.IStyle.borderLeftWidth
	{
		 get { } //Length: 15
		 set { } //Length: 137
	}

	private StyleColor UnityEngine.UIElements.IStyle.borderRightColor
	{
		 get { } //Length: 60
		 set { } //Length: 109
	}

	private StyleFloat UnityEngine.UIElements.IStyle.borderRightWidth
	{
		 get { } //Length: 15
		 set { } //Length: 137
	}

	private StyleColor UnityEngine.UIElements.IStyle.borderTopColor
	{
		 get { } //Length: 60
		 set { } //Length: 109
	}

	private StyleLength UnityEngine.UIElements.IStyle.borderTopLeftRadius
	{
		 get { } //Length: 59
		 set { } //Length: 111
	}

	private StyleLength UnityEngine.UIElements.IStyle.borderTopRightRadius
	{
		 get { } //Length: 59
		 set { } //Length: 111
	}

	private StyleFloat UnityEngine.UIElements.IStyle.borderTopWidth
	{
		 get { } //Length: 15
		 set { } //Length: 137
	}

	private StyleLength UnityEngine.UIElements.IStyle.bottom
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleColor UnityEngine.UIElements.IStyle.color
	{
		 get { } //Length: 60
		 set { } //Length: 109
	}

	private StyleCursor UnityEngine.UIElements.IStyle.cursor
	{
		 get { } //Length: 132
		 set { } //Length: 495
	}

	private StyleEnum<DisplayStyle> UnityEngine.UIElements.IStyle.display
	{
		 get { } //Length: 135
		 set { } //Length: 173
	}

	private StyleList<FilterFunction> UnityEngine.UIElements.IStyle.filter
	{
		 get { } //Length: 154
		 set { } //Length: 384
	}

	private StyleLength UnityEngine.UIElements.IStyle.flexBasis
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleEnum<FlexDirection> UnityEngine.UIElements.IStyle.flexDirection
	{
		 get { } //Length: 135
		 set { } //Length: 173
	}

	private StyleFloat UnityEngine.UIElements.IStyle.flexGrow
	{
		 get { } //Length: 15
		 set { } //Length: 137
	}

	private StyleFloat UnityEngine.UIElements.IStyle.flexShrink
	{
		 get { } //Length: 15
		 set { } //Length: 137
	}

	private StyleEnum<Wrap> UnityEngine.UIElements.IStyle.flexWrap
	{
		 get { } //Length: 135
		 set { } //Length: 173
	}

	private StyleLength UnityEngine.UIElements.IStyle.fontSize
	{
		 get { } //Length: 59
		 set { } //Length: 111
	}

	private StyleLength UnityEngine.UIElements.IStyle.height
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleEnum<Justify> UnityEngine.UIElements.IStyle.justifyContent
	{
		 get { } //Length: 135
		 set { } //Length: 173
	}

	private StyleLength UnityEngine.UIElements.IStyle.left
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.letterSpacing
	{
		 get { } //Length: 59
		 set { } //Length: 111
	}

	private StyleLength UnityEngine.UIElements.IStyle.marginBottom
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.marginLeft
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.marginRight
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.marginTop
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.maxHeight
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.maxWidth
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.minHeight
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.minWidth
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleFloat UnityEngine.UIElements.IStyle.opacity
	{
		 get { } //Length: 15
		 set { } //Length: 92
	}

	private StyleEnum<Overflow> UnityEngine.UIElements.IStyle.overflow
	{
		 get { } //Length: 135
		 set { } //Length: 280
	}

	private StyleLength UnityEngine.UIElements.IStyle.paddingBottom
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.paddingLeft
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.paddingRight
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.paddingTop
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleEnum<Position> UnityEngine.UIElements.IStyle.position
	{
		 get { } //Length: 135
		 set { } //Length: 173
	}

	private StyleLength UnityEngine.UIElements.IStyle.right
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleRotate UnityEngine.UIElements.IStyle.rotate
	{
		 get { } //Length: 122
		 set { } //Length: 447
	}

	private StyleScale UnityEngine.UIElements.IStyle.scale
	{
		 get { } //Length: 95
		 set { } //Length: 384
	}

	private StyleEnum<TextOverflow> UnityEngine.UIElements.IStyle.textOverflow
	{
		 get { } //Length: 135
		 set { } //Length: 133
	}

	private StyleTextShadow UnityEngine.UIElements.IStyle.textShadow
	{
		 get { } //Length: 90
		 set { } //Length: 473
	}

	private StyleLength UnityEngine.UIElements.IStyle.top
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleTransformOrigin UnityEngine.UIElements.IStyle.transformOrigin
	{
		 get { } //Length: 104
		 set { } //Length: 392
	}

	private StyleList<TimeValue> UnityEngine.UIElements.IStyle.transitionDelay
	{
		 get { } //Length: 98
		 set { } //Length: 143
	}

	private StyleList<TimeValue> UnityEngine.UIElements.IStyle.transitionDuration
	{
		 get { } //Length: 98
		 set { } //Length: 143
	}

	private StyleList<StylePropertyName> UnityEngine.UIElements.IStyle.transitionProperty
	{
		 get { } //Length: 98
		 set { } //Length: 143
	}

	private StyleList<EasingFunction> UnityEngine.UIElements.IStyle.transitionTimingFunction
	{
		 get { } //Length: 98
		 set { } //Length: 143
	}

	private StyleTranslate UnityEngine.UIElements.IStyle.translate
	{
		 get { } //Length: 122
		 set { } //Length: 447
	}

	private StyleColor UnityEngine.UIElements.IStyle.unityBackgroundImageTintColor
	{
		 get { } //Length: 60
		 set { } //Length: 109
	}

	private StyleEnum<EditorTextRenderingMode> UnityEngine.UIElements.IStyle.unityEditorTextRenderingMode
	{
		 get { } //Length: 135
		 set { } //Length: 133
	}

	private StyleFont UnityEngine.UIElements.IStyle.unityFont
	{
		 get { } //Length: 49
		 set { } //Length: 102
	}

	private StyleFontDefinition UnityEngine.UIElements.IStyle.unityFontDefinition
	{
		 get { } //Length: 65
		 set { } //Length: 113
	}

	private StyleEnum<FontStyle> UnityEngine.UIElements.IStyle.unityFontStyleAndWeight
	{
		 get { } //Length: 135
		 set { } //Length: 133
	}

	private StyleMaterialDefinition UnityEngine.UIElements.IStyle.unityMaterial
	{
		 get { } //Length: 65
		 set { } //Length: 113
	}

	private StyleEnum<OverflowClipBox> UnityEngine.UIElements.IStyle.unityOverflowClipBox
	{
		 get { } //Length: 135
		 set { } //Length: 133
	}

	private StyleLength UnityEngine.UIElements.IStyle.unityParagraphSpacing
	{
		 get { } //Length: 59
		 set { } //Length: 111
	}

	private StyleInt UnityEngine.UIElements.IStyle.unitySliceBottom
	{
		 get { } //Length: 15
		 set { } //Length: 92
	}

	private StyleInt UnityEngine.UIElements.IStyle.unitySliceLeft
	{
		 get { } //Length: 15
		 set { } //Length: 92
	}

	private StyleInt UnityEngine.UIElements.IStyle.unitySliceRight
	{
		 get { } //Length: 15
		 set { } //Length: 92
	}

	private StyleFloat UnityEngine.UIElements.IStyle.unitySliceScale
	{
		 get { } //Length: 15
		 set { } //Length: 92
	}

	private StyleInt UnityEngine.UIElements.IStyle.unitySliceTop
	{
		 get { } //Length: 15
		 set { } //Length: 92
	}

	private StyleEnum<SliceType> UnityEngine.UIElements.IStyle.unitySliceType
	{
		 get { } //Length: 135
		 set { } //Length: 133
	}

	private StyleEnum<TextAnchor> UnityEngine.UIElements.IStyle.unityTextAlign
	{
		 get { } //Length: 135
		 set { } //Length: 133
	}

	private StyleTextAutoSize UnityEngine.UIElements.IStyle.unityTextAutoSize
	{
		 get { } //Length: 98
		 set { } //Length: 505
	}

	private StyleEnum<TextGeneratorType> UnityEngine.UIElements.IStyle.unityTextGenerator
	{
		 get { } //Length: 135
		 set { } //Length: 133
	}

	private StyleColor UnityEngine.UIElements.IStyle.unityTextOutlineColor
	{
		 get { } //Length: 60
		 set { } //Length: 109
	}

	private StyleFloat UnityEngine.UIElements.IStyle.unityTextOutlineWidth
	{
		 get { } //Length: 15
		 set { } //Length: 92
	}

	private StyleEnum<TextOverflowPosition> UnityEngine.UIElements.IStyle.unityTextOverflowPosition
	{
		 get { } //Length: 135
		 set { } //Length: 133
	}

	private StyleEnum<Visibility> UnityEngine.UIElements.IStyle.visibility
	{
		 get { } //Length: 135
		 set { } //Length: 133
	}

	private StyleEnum<WhiteSpace> UnityEngine.UIElements.IStyle.whiteSpace
	{
		 get { } //Length: 135
		 set { } //Length: 133
	}

	private StyleLength UnityEngine.UIElements.IStyle.width
	{
		 get { } //Length: 59
		 set { } //Length: 166
	}

	private StyleLength UnityEngine.UIElements.IStyle.wordSpacing
	{
		 get { } //Length: 59
		 set { } //Length: 111
	}

	private VisualElement ve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private static InlineStyleAccess() { }

	public InlineStyleAccess(VisualElement ve) { }

	private void ApplyFromComputedStyle(StylePropertyId id, ref ComputedStyle newStyle) { }

	public void ApplyInlineStyles(ref ComputedStyle computedStyle) { }

	private void ApplyStyleBackgroundSize(StyleBackgroundSize backgroundSize) { }

	private void ApplyStyleCursor(StyleCursor cursor) { }

	private void ApplyStyleFilter(StyleList<FilterFunction> filter) { }

	private void ApplyStyleRotate(StyleRotate rotate) { }

	private void ApplyStyleScale(StyleScale scale) { }

	private void ApplyStyleTextAutoSize(StyleTextAutoSize textAutoSize) { }

	private void ApplyStyleTextShadow(StyleTextShadow textShadow) { }

	private void ApplyStyleTransformOrigin(StyleTransformOrigin transformOrigin) { }

	private void ApplyStyleTranslate(StyleTranslate translate) { }

	private void ApplyStyleValue(StyleValueManaged value) { }

	private void ApplyStyleValue(StyleValue value) { }

	protected override void Finalize() { }

	[CompilerGenerated]
	private VisualElement get_ve() { }

	private StyleList<T> GetStyleList(StylePropertyId id) { }

	public bool IsValueSet(StylePropertyId id) { }

	private bool RemoveInlineStyle(StylePropertyId id) { }

	[CompilerGenerated]
	private void set_ve(VisualElement value) { }

	private bool SetInlineBackgroundSize(StyleBackgroundSize inlineValue) { }

	private bool SetInlineCursor(StyleCursor inlineValue) { }

	private bool SetInlineFilter(StyleList<FilterFunction> inlineValue) { }

	private bool SetInlineRotate(StyleRotate inlineValue) { }

	public void SetInlineRule(StyleSheet sheet, StyleRule rule) { }

	private bool SetInlineScale(StyleScale inlineValue) { }

	private bool SetInlineTextAutoSize(StyleTextAutoSize inlineValue) { }

	private bool SetInlineTextShadow(StyleTextShadow inlineValue) { }

	private bool SetInlineTransformOrigin(StyleTransformOrigin inlineValue) { }

	private bool SetInlineTranslate(StyleTranslate inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleBackgroundPosition inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleBackgroundRepeat inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleLength inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleFloat inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleInt inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleColor inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleList<T> inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleBackground inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleFontDefinition inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleFont inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleMaterialDefinition inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleRatio inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleEnum<T> inlineValue) { }

	private void SetStyleValueManaged(StyleValueManaged value) { }

	public bool TryGetInlineBackgroundSize(ref StyleBackgroundSize value) { }

	public bool TryGetInlineCursor(ref StyleCursor value) { }

	public bool TryGetInlineFilter(ref StyleList<FilterFunction> value) { }

	public bool TryGetInlineRotate(ref StyleRotate value) { }

	public bool TryGetInlineScale(ref StyleScale value) { }

	public bool TryGetInlineTextAutoSize(ref StyleTextAutoSize value) { }

	public bool TryGetInlineTextShadow(ref StyleTextShadow value) { }

	public bool TryGetInlineTransformOrigin(ref StyleTransformOrigin value) { }

	public bool TryGetInlineTranslate(ref StyleTranslate value) { }

	private bool TryGetStyleValueManaged(StylePropertyId id, ref StyleValueManaged value) { }

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.get_alignContent() { }

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.get_alignItems() { }

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.get_alignSelf() { }

	private StyleRatio UnityEngine.UIElements.IStyle.get_aspectRatio() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_backgroundColor() { }

	private StyleBackground UnityEngine.UIElements.IStyle.get_backgroundImage() { }

	private StyleBackgroundPosition UnityEngine.UIElements.IStyle.get_backgroundPositionX() { }

	private StyleBackgroundPosition UnityEngine.UIElements.IStyle.get_backgroundPositionY() { }

	private StyleBackgroundRepeat UnityEngine.UIElements.IStyle.get_backgroundRepeat() { }

	private StyleBackgroundSize UnityEngine.UIElements.IStyle.get_backgroundSize() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_borderBottomColor() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_borderBottomLeftRadius() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_borderBottomRightRadius() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_borderBottomWidth() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_borderLeftColor() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_borderLeftWidth() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_borderRightColor() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_borderRightWidth() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_borderTopColor() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_borderTopLeftRadius() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_borderTopRightRadius() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_borderTopWidth() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_bottom() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_color() { }

	private StyleCursor UnityEngine.UIElements.IStyle.get_cursor() { }

	private StyleEnum<DisplayStyle> UnityEngine.UIElements.IStyle.get_display() { }

	private StyleList<FilterFunction> UnityEngine.UIElements.IStyle.get_filter() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_flexBasis() { }

	private StyleEnum<FlexDirection> UnityEngine.UIElements.IStyle.get_flexDirection() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_flexGrow() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_flexShrink() { }

	private StyleEnum<Wrap> UnityEngine.UIElements.IStyle.get_flexWrap() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_fontSize() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_height() { }

	private StyleEnum<Justify> UnityEngine.UIElements.IStyle.get_justifyContent() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_left() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_letterSpacing() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_marginBottom() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_marginLeft() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_marginRight() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_marginTop() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_maxHeight() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_maxWidth() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_minHeight() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_minWidth() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_opacity() { }

	private StyleEnum<Overflow> UnityEngine.UIElements.IStyle.get_overflow() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_paddingBottom() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_paddingLeft() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_paddingRight() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_paddingTop() { }

	private StyleEnum<Position> UnityEngine.UIElements.IStyle.get_position() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_right() { }

	private StyleRotate UnityEngine.UIElements.IStyle.get_rotate() { }

	private StyleScale UnityEngine.UIElements.IStyle.get_scale() { }

	private StyleEnum<TextOverflow> UnityEngine.UIElements.IStyle.get_textOverflow() { }

	private StyleTextShadow UnityEngine.UIElements.IStyle.get_textShadow() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_top() { }

	private StyleTransformOrigin UnityEngine.UIElements.IStyle.get_transformOrigin() { }

	private StyleList<TimeValue> UnityEngine.UIElements.IStyle.get_transitionDelay() { }

	private StyleList<TimeValue> UnityEngine.UIElements.IStyle.get_transitionDuration() { }

	private StyleList<StylePropertyName> UnityEngine.UIElements.IStyle.get_transitionProperty() { }

	private StyleList<EasingFunction> UnityEngine.UIElements.IStyle.get_transitionTimingFunction() { }

	private StyleTranslate UnityEngine.UIElements.IStyle.get_translate() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_unityBackgroundImageTintColor() { }

	private StyleEnum<EditorTextRenderingMode> UnityEngine.UIElements.IStyle.get_unityEditorTextRenderingMode() { }

	private StyleFont UnityEngine.UIElements.IStyle.get_unityFont() { }

	private StyleFontDefinition UnityEngine.UIElements.IStyle.get_unityFontDefinition() { }

	private StyleEnum<FontStyle> UnityEngine.UIElements.IStyle.get_unityFontStyleAndWeight() { }

	private StyleMaterialDefinition UnityEngine.UIElements.IStyle.get_unityMaterial() { }

	private StyleEnum<OverflowClipBox> UnityEngine.UIElements.IStyle.get_unityOverflowClipBox() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_unityParagraphSpacing() { }

	private StyleInt UnityEngine.UIElements.IStyle.get_unitySliceBottom() { }

	private StyleInt UnityEngine.UIElements.IStyle.get_unitySliceLeft() { }

	private StyleInt UnityEngine.UIElements.IStyle.get_unitySliceRight() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_unitySliceScale() { }

	private StyleInt UnityEngine.UIElements.IStyle.get_unitySliceTop() { }

	private StyleEnum<SliceType> UnityEngine.UIElements.IStyle.get_unitySliceType() { }

	private StyleEnum<TextAnchor> UnityEngine.UIElements.IStyle.get_unityTextAlign() { }

	private StyleTextAutoSize UnityEngine.UIElements.IStyle.get_unityTextAutoSize() { }

	private StyleEnum<TextGeneratorType> UnityEngine.UIElements.IStyle.get_unityTextGenerator() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_unityTextOutlineColor() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_unityTextOutlineWidth() { }

	private StyleEnum<TextOverflowPosition> UnityEngine.UIElements.IStyle.get_unityTextOverflowPosition() { }

	private StyleEnum<Visibility> UnityEngine.UIElements.IStyle.get_visibility() { }

	private StyleEnum<WhiteSpace> UnityEngine.UIElements.IStyle.get_whiteSpace() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_width() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_wordSpacing() { }

	private void UnityEngine.UIElements.IStyle.set_alignContent(StyleEnum<Align> value) { }

	private void UnityEngine.UIElements.IStyle.set_alignItems(StyleEnum<Align> value) { }

	private void UnityEngine.UIElements.IStyle.set_alignSelf(StyleEnum<Align> value) { }

	private void UnityEngine.UIElements.IStyle.set_aspectRatio(StyleRatio value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundImage(StyleBackground value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundPositionX(StyleBackgroundPosition value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundPositionY(StyleBackgroundPosition value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundRepeat(StyleBackgroundRepeat value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundSize(StyleBackgroundSize value) { }

	private void UnityEngine.UIElements.IStyle.set_borderBottomColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_borderBottomLeftRadius(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_borderBottomRightRadius(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_borderBottomWidth(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_borderLeftColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_borderLeftWidth(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_borderRightColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_borderRightWidth(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_borderTopColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_borderTopLeftRadius(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_borderTopRightRadius(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_borderTopWidth(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_bottom(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_color(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_cursor(StyleCursor value) { }

	private void UnityEngine.UIElements.IStyle.set_display(StyleEnum<DisplayStyle> value) { }

	private void UnityEngine.UIElements.IStyle.set_filter(StyleList<FilterFunction> value) { }

	private void UnityEngine.UIElements.IStyle.set_flexBasis(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_flexDirection(StyleEnum<FlexDirection> value) { }

	private void UnityEngine.UIElements.IStyle.set_flexGrow(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_flexShrink(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_flexWrap(StyleEnum<Wrap> value) { }

	private void UnityEngine.UIElements.IStyle.set_fontSize(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_height(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_justifyContent(StyleEnum<Justify> value) { }

	private void UnityEngine.UIElements.IStyle.set_left(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_letterSpacing(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_marginBottom(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_marginLeft(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_marginRight(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_marginTop(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_maxHeight(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_maxWidth(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_minHeight(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_minWidth(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_opacity(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_overflow(StyleEnum<Overflow> value) { }

	private void UnityEngine.UIElements.IStyle.set_paddingBottom(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_paddingLeft(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_paddingRight(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_paddingTop(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_position(StyleEnum<Position> value) { }

	private void UnityEngine.UIElements.IStyle.set_right(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_rotate(StyleRotate value) { }

	private void UnityEngine.UIElements.IStyle.set_scale(StyleScale value) { }

	private void UnityEngine.UIElements.IStyle.set_textOverflow(StyleEnum<TextOverflow> value) { }

	private void UnityEngine.UIElements.IStyle.set_textShadow(StyleTextShadow value) { }

	private void UnityEngine.UIElements.IStyle.set_top(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_transformOrigin(StyleTransformOrigin value) { }

	private void UnityEngine.UIElements.IStyle.set_transitionDelay(StyleList<TimeValue> value) { }

	private void UnityEngine.UIElements.IStyle.set_transitionDuration(StyleList<TimeValue> value) { }

	private void UnityEngine.UIElements.IStyle.set_transitionProperty(StyleList<StylePropertyName> value) { }

	private void UnityEngine.UIElements.IStyle.set_transitionTimingFunction(StyleList<EasingFunction> value) { }

	private void UnityEngine.UIElements.IStyle.set_translate(StyleTranslate value) { }

	private void UnityEngine.UIElements.IStyle.set_unityBackgroundImageTintColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_unityEditorTextRenderingMode(StyleEnum<EditorTextRenderingMode> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityFont(StyleFont value) { }

	private void UnityEngine.UIElements.IStyle.set_unityFontDefinition(StyleFontDefinition value) { }

	private void UnityEngine.UIElements.IStyle.set_unityFontStyleAndWeight(StyleEnum<FontStyle> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityMaterial(StyleMaterialDefinition value) { }

	private void UnityEngine.UIElements.IStyle.set_unityOverflowClipBox(StyleEnum<OverflowClipBox> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityParagraphSpacing(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceBottom(StyleInt value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceLeft(StyleInt value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceRight(StyleInt value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceScale(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceTop(StyleInt value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceType(StyleEnum<SliceType> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextAlign(StyleEnum<TextAnchor> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextAutoSize(StyleTextAutoSize value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextGenerator(StyleEnum<TextGeneratorType> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextOutlineColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextOutlineWidth(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextOverflowPosition(StyleEnum<TextOverflowPosition> value) { }

	private void UnityEngine.UIElements.IStyle.set_visibility(StyleEnum<Visibility> value) { }

	private void UnityEngine.UIElements.IStyle.set_whiteSpace(StyleEnum<WhiteSpace> value) { }

	private void UnityEngine.UIElements.IStyle.set_width(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_wordSpacing(StyleLength value) { }

}
