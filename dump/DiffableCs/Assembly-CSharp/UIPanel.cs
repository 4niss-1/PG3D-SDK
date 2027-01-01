//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Panel")]
[ExecuteInEditMode]
public class UIPanel : UIRect
{
	public enum 丏丆七丞丈且不丛专
	{
		Automatic = 0,
		StartAt = 1,
		Explicit = 2,
	}

	public delegate 丘丞丞业丌丝丁丄丒
	{

		public 丘丞丞业丌丝丁丄丒(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(UIPanel 丘业丟丏丕丕丟丙与, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(UIPanel 丘业丟丏丕丕丟丙与) { }

	}

	public delegate 丙丒与丛三丗丏不丙
	{

		public 丙丒与丛三丗丏不丙(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public delegate 东东丁丘丈丝丒丙丗
	{

		public 东东丁丘丈丝丒丙丗(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public static List<UIPanel> list; //Field offset: 0x0
	private static float[] 与世一三上且下三丛; //Field offset: 0x8
	private static Vector3[] 世丌丆丌丆丑业丕专; //Field offset: 0x10
	private static int 丄丗丛丄丁东且丌且; //Field offset: 0x18
	public 丙丒与丛三丗丏不丙 onGeometryUpdated; //Field offset: 0x98
	public 东东丁丘丈丝丒丙丗 onRenderQueueUpdated; //Field offset: 0xA0
	public bool showInPanelTool; //Field offset: 0xA8
	public bool generateNormals; //Field offset: 0xA9
	public bool widgetsAreStatic; //Field offset: 0xAA
	public bool cullWhileDragging; //Field offset: 0xAB
	public bool alwaysOnScreen; //Field offset: 0xAC
	public bool anchorOffset; //Field offset: 0xAD
	public bool softBorderPadding; //Field offset: 0xAE
	public 丏丆七丞丈且不丛专 renderQueue; //Field offset: 0xB0
	public int startingRenderQueue; //Field offset: 0xB4
	public List<UIWidget> widgets; //Field offset: 0xB8
	public List<UIDrawCall> drawCalls; //Field offset: 0xC0
	public Matrix4x4 worldToLocal; //Field offset: 0xC8
	public Vector4 drawCallClipRange; //Field offset: 0x108
	public 丘丞丞业丌丝丁丄丒 onClipMove; //Field offset: 0x118
	[HideInInspector]
	[SerializeField]
	private Texture2D mClipTexture; //Field offset: 0x120
	[HideInInspector]
	[SerializeField]
	private float mAlpha; //Field offset: 0x128
	[HideInInspector]
	[SerializeField]
	private 丏下丈丒下丌丘丄丞 mClipping; //Field offset: 0x12C
	[HideInInspector]
	[SerializeField]
	private Vector4 mClipRange; //Field offset: 0x130
	[HideInInspector]
	[SerializeField]
	private Vector2 mClipSoftness; //Field offset: 0x140
	[HideInInspector]
	[SerializeField]
	private int mDepth; //Field offset: 0x148
	[HideInInspector]
	[SerializeField]
	private int mSortingOrder; //Field offset: 0x14C
	private bool 上丗丈业丘丅丘三丄; //Field offset: 0x150
	private bool 专东丗丌丗丄丟丕三; //Field offset: 0x151
	[SerializeField]
	private Vector2 mClipOffset; //Field offset: 0x154
	private int 世丆丂丈三七丐丄丕; //Field offset: 0x15C
	private int 丁业丅丛丛东丘世丏; //Field offset: 0x160
	private int 上丐丕三丗一上丐上; //Field offset: 0x164
	private Vector2 与丒丑七丝与七业丅; //Field offset: 0x168
	private Vector2 与丅丘丐东业东丆丄; //Field offset: 0x170
	private bool 一不丗丅丄一丂七世; //Field offset: 0x178
	private bool 且丈丅三丅一专丘丘; //Field offset: 0x179
	private bool 丙丁世丑丗丑丘且丄; //Field offset: 0x17A
	private UIPanel 丙丈丌世丄七七丟丏; //Field offset: 0x180
	internal Vector2 丏丞与丆东万东上业; //Field offset: 0x188
	private UIScrollView 上丙万丑丟业且丈丆; //Field offset: 0x190
	private 丝丌不丛丂丟丕上丙 业上万丈丗与丏万丌; //Field offset: 0x198
	private bool 丟业下东上下下上丈; //Field offset: 0x1A0

	public override float 丁上丈丛丌丄专丏丆
	{
		 get { } //Length: 9
		 set { } //Length: 249
	}

	public float 丁丞丆丐丑不下丑世
	{
		 get { } //Length: 103
	}

	[Obsolete("Use 'hasClipping' or 'hasCumulativeClipping' instead")]
	public bool 七丑不丟丑丌世丑业
	{
		 get { } //Length: 7
	}

	public bool 丅丏丞丝丘丟丌东下
	{
		 get { } //Length: 141
	}

	public bool 丅丙且专丏且丕与丁
	{
		 get { } //Length: 8
	}

	public UIPanel 丅丙丛业丛丗丏业下
	{
		 get { } //Length: 8
	}

	public Vector4 丈丏世丑下丟东一丒
	{
		 get { } //Length: 14
		 set { } //Length: 307
	}

	public int 三世且上世丌丂丏万
	{
		 get { } //Length: 7
		 set { } //Length: 208
	}

	public int 下下一世丑一专与丗
	{
		 get { } //Length: 7
		 set { } //Length: 22
	}

	public Vector4 下丒丁丒七丂东下丝
	{
		 get { } //Length: 212
	}

	public override Vector3[] 丌一与丘一丛专丕丐
	{
		 get { } //Length: 693
	}

	[Obsolete("Use 'finalClipRegion' or 'baseClipRegion' instead")]
	public Vector4 与丞世东丞丕丒丏下
	{
		 get { } //Length: 14
		 set { } //Length: 30
	}

	public Vector2 丏丁下丌丗一丐上一
	{
		 get { } //Length: 25
		 set { } //Length: 77
	}

	public override Vector3[] 丏与三丘不丑丈东东
	{
		 get { } //Length: 1501
	}

	public int 专业丌丑且丆一丛丟
	{
		 get { } //Length: 138
	}

	public override bool 且丐丄丁丗且三三且
	{
		 get { } //Length: 11
	}

	public static int 丕丈丄丞上丕万丈下
	{
		 get { } //Length: 252
	}

	public Texture2D 世万三丈丅三且丞下
	{
		 get { } //Length: 8
		 set { } //Length: 133
	}

	public Vector2 业与丐丆丟东七业三
	{
		 get { } //Length: 25
		 set { } //Length: 183
	}

	public 丏下丈丒下丌丘丄丞 业丙丆丗丏丟丄丁丗
	{
		 get { } //Length: 7
		 set { } //Length: 32
	}

	public Vector3 丝丛万下一与丐东七
	{
		 get { } //Length: 725
	}

	public bool 丟下七丆丝丄丕丑丆
	{
		 get { } //Length: 23
	}

	public float 丟专七且丂丛丞专丌
	{
		 get { } //Length: 99
	}

	public bool 丟丟不丒丏丁且丘丑
	{
		 get { } //Length: 137
	}

	private static UIPanel() { }

	public UIPanel() { }

	public void AddWidget(UIWidget 丌丈丟丗东专不丏丄) { }

	public bool Affects(UIWidget 丌丈丟丗东专不丏丄) { }

	protected override void Awake() { }

	public virtual Vector3 CalculateConstrainOffset(Vector2 丙丒一一丅丁丟丒丘, Vector2 丞世丕丄丁世丌不丄) { }

	public override float CalculateFinalAlpha(int 一丆三丈丙丁三不丐) { }

	public static int CompareFunc(UIPanel 东丞丗下不丒丘丏不, UIPanel 一万丏东丆丁七丂丑) { }

	public bool ConstrainTargetToBounds(Transform 世丐不世不东万丘丈, bool 专丝万丏丏上上丑世) { }

	public bool ConstrainTargetToBounds(Transform 世丐不世不东万丘丈, ref Bounds 丘世七丆不丌丘三丒, bool 专丝万丏丏上上丑世) { }

	public bool FillDrawCall(UIDrawCall 丑丝业且丙丗丞丏七) { }

	public static UIPanel Find(Transform 丞世丂丛不下世丄丂, bool 东丒下不丝丌丑丙丁, int 业丘丁且丝不丂上丟) { }

	public static UIPanel Find(Transform 丞世丂丛不下世丄丂, bool 东丒下不丝丌丑丙丁) { }

	public static UIPanel Find(Transform 丞世丂丛不下世丄丂) { }

	public UIDrawCall FindDrawCall(UIWidget 丌丈丟丗东专不丏丄) { }

	public override float get_alpha() { }

	public Vector4 get_baseClipRegion() { }

	public override bool get_canBeAnchored() { }

	public int get_clipCount() { }

	public Vector2 get_clipOffset() { }

	public 丏下丈丒下丌丘丄丞 get_clipping() { }

	public Vector4 get_clipRange() { }

	public bool get_clipsChildren() { }

	public Vector2 get_clipSoftness() { }

	public Texture2D get_clipTexture() { }

	public int get_depth() { }

	public Vector3 get_drawCallOffset() { }

	public Vector4 get_finalClipRegion() { }

	public bool get_halfPixelOffset() { }

	public bool get_hasClipping() { }

	public bool get_hasCumulativeClipping() { }

	public float get_height() { }

	public override Vector3[] get_localCorners() { }

	public static int get_nextUnusedDepth() { }

	public UIPanel get_parentPanel() { }

	public int get_sortingOrder() { }

	public bool get_usedForUI() { }

	public float get_width() { }

	public override Vector3[] get_worldCorners() { }

	public override Vector3[] GetSides(Transform 万丅丑且世丙业丗丏) { }

	public Vector2 GetViewSize() { }

	public Vector2 GetWindowSize() { }

	public override void Invalidate(bool 丙下丗三七丏万丐丙) { }

	public bool IsVisible(Vector3 东丞丗下不丒丘丏不, Vector3 一万丏东丆丁七丂丑, Vector3 丌丛丘业丁丅丑丂丈, Vector3 专丝丂下上丛上丝丁) { }

	public bool IsVisible(Vector3 丕丟丌丑一丄丕东丙) { }

	public bool IsVisible(UIWidget 丌丈丟丗东专不丏丄) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void ParentHasChanged() { }

	[ContextMenu("Force Refresh")]
	public void RebuildAllDrawCalls() { }

	[ContextMenu("Refresh")]
	public void Refresh() { }

	public static void RefreshAllPanels() { }

	public void RemoveWidget(UIWidget 丌丈丟丗东专不丏丄) { }

	public override void set_alpha(float 丁丗世下七丒丑丏丒) { }

	public void set_baseClipRegion(Vector4 丁丗世下七丒丑丏丒) { }

	public void set_clipOffset(Vector2 丁丗世下七丒丑丏丒) { }

	public void set_clipping(丏下丈丒下丌丘丄丞 丁丗世下七丒丑丏丒) { }

	public void set_clipRange(Vector4 丁丗世下七丒丑丏丒) { }

	public void set_clipSoftness(Vector2 丁丗世下七丒丑丏丒) { }

	public void set_clipTexture(Texture2D 丁丗世下七丒丑丏丒) { }

	public void set_depth(int 丁丗世下七丒丑丏丒) { }

	public void set_sortingOrder(int 丁丗世下七丒丑丏丒) { }

	[ContextMenu("Set Dirty")]
	public void SetDirty() { }

	public override void SetRect(float 丈丘专丁丒万丄丒丝, float 专丝丌不丞丁丕上丂, float 丟专七且丂丛丞专丌, float 丁丞丆丐丑不下丑世) { }

	public void SortWidgets() { }

	private void 七丘世丌丟上东与丆() { }

	private void 丆东丑丄丅丟且丘丁() { }

	private void 万不丗丅丞丙业七丐() { }

	protected override void 丈下不丁丘丅丁丏丟() { }

	private void 三丏业丁丏丆丗下三() { }

	protected override void 上丐丁与丗七与与且() { }

	private void 丒丁一业三与丞世丗() { }

	private void 且专上丐丈一丙丂丂() { }

	private void 世丑下丄丑丒且丟丟() { }

	protected override void 丘丞丂上丒业丅一上() { }

	private void 东万与与丂丕丌丛世() { }

}
