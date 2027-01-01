namespace UnityEngine.UIElements;

internal class UITKTextHandle : TextHandle
{
	private static TextLib s_TextLib; //Field offset: 0x0
	internal static readonly float k_MinPadding; //Field offset: 0x8
	internal ATGTextEventHandler m_ATGTextEventHandler; //Field offset: 0xC8
	private List<ValueTuple<int, TagType, string>> m_Links; //Field offset: 0xD0
	internal Color atgHyperlinkColor; //Field offset: 0xD8
	private bool uvsAreGenerated; //Field offset: 0xE8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <LastPixelPerPoint>k__BackingField; //Field offset: 0xEC
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Nullable<float> <MeasuredWidth>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <RoundedWidth>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Nullable<float> <ATGMeasuredWidth>k__BackingField; //Field offset: 0xFC
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <ATGRoundedWidth>k__BackingField; //Field offset: 0x104
	internal TextEventHandler m_TextEventHandler; //Field offset: 0x108
	protected TextElement m_TextElement; //Field offset: 0x110

	internal Nullable<float> ATGMeasuredWidth
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal float ATGRoundedWidth
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public override bool IsPlaceholder
	{
		 get { } //Length: 62
	}

	internal float LastPixelPerPoint
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	private List<ValueTuple<int, TagType, string>> Links
	{
		 get { } //Length: 132
	}

	internal Nullable<float> MeasuredWidth
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal float RoundedWidth
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	protected internal TextLib textLib
	{
		 get { } //Length: 94
	}

	private static UITKTextHandle() { }

	public UITKTextHandle(TextElement te) { }

	public override void AddToPermanentCacheAndGenerateMesh() { }

	internal ValueTuple<TagType, string> ATGFindIntersectingLink(Vector2 point) { }

	public void CacheTextGenerationInfo() { }

	private void ComputeNativeTextSize(in string textToMeasure, float width, MeasureMode widthMode, float height, MeasureMode heightMode, Nullable<float> fontsize = null) { }

	public void ComputeSettingsAndUpdate() { }

	public Vector2 ComputeTextSize(in RenderedText textToMeasure, float width, float height, Nullable<float> fontsize = null) { }

	public Vector2 ComputeTextSize(string textToMeasure, float width, MeasureMode widthMode, float height, MeasureMode heightMode, Nullable<float> fontsize = null) { }

	[NullableContext(2)]
	internal bool ConvertUssToNativeTextGenerationSettings(string textToMeasure = null, Nullable<float> fontsize = null) { }

	internal virtual bool ConvertUssToTextGenerationSettings(bool populateScreenRect, Nullable<float> fontsize = null) { }

	internal void EnsureIsReadyForJobs() { }

	[CompilerGenerated]
	internal Nullable<float> get_ATGMeasuredWidth() { }

	[CompilerGenerated]
	internal float get_ATGRoundedWidth() { }

	public override bool get_IsPlaceholder() { }

	[CompilerGenerated]
	internal float get_LastPixelPerPoint() { }

	private List<ValueTuple<int, TagType, string>> get_Links() { }

	[CompilerGenerated]
	internal Nullable<float> get_MeasuredWidth() { }

	[CompilerGenerated]
	internal float get_RoundedWidth() { }

	protected internal TextLib get_textLib() { }

	private TextAsset GetICUAsset() { }

	internal static TextAsset GetICUAssetStaticFalback() { }

	protected override float GetPixelsPerPoint() { }

	private TextOverflowMode GetTextOverflowMode() { }

	internal float GetVertexPadding(FontAsset fontAsset) { }

	public void HandleATag() { }

	public void HandleLinkAndATagCallbacks() { }

	public void HandleLinkTag() { }

	private ValueTuple<bool, bool> hasLinkAndHyperlink() { }

	public bool HasMissingGlyphs(NativeTextInfo textInfo, ref Dictionary<int, HashSet<uint>> missingGlyphsPerFontAsset) { }

	protected internal void InitTextLib() { }

	internal override bool IsAdvancedTextEnabledForElement() { }

	public bool IsElided() { }

	public void ProcessMeshInfos(NativeTextInfo textInfo, ref List<List<List<int>>> textElementIndicesByMesh, ref List<bool> hasMultipleColorsByMesh) { }

	internal void ReleaseResourcesIfPossible() { }

	public override void RemoveFromPermanentCacheATG() { }

	[CompilerGenerated]
	internal void set_ATGMeasuredWidth(Nullable<float> value) { }

	[CompilerGenerated]
	internal void set_ATGRoundedWidth(float value) { }

	[CompilerGenerated]
	internal void set_LastPixelPerPoint(float value) { }

	[CompilerGenerated]
	internal void set_MeasuredWidth(Nullable<float> value) { }

	[CompilerGenerated]
	internal void set_RoundedWidth(float value) { }

	public override void SetDirty() { }

	public void ShapeText() { }

	internal bool TextLibraryCanElide() { }

	internal void UpdateATGTextEventHandler() { }

	public void UpdateMesh() { }

	public ValueTuple<NativeTextInfo, bool> UpdateNative(bool generateNativeSettings = true) { }

}
