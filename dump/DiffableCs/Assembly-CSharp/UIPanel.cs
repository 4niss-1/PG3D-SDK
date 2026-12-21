//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Panel")]
[ExecuteInEditMode]
public class UIPanel : UIRect
{
	internal sealed class 丌业与下不丈万丐世 : MulticastDelegate
	{

		public 丌业与下不丈万丐世(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	internal enum 不丂丝丞上丄东丟丛 : int
	{
		Automatic = 0,
		StartAt = 1,
		Explicit = 2,
	}

	internal sealed class 丐丆丏丆丒丟丆下业 : MulticastDelegate
	{

		public 丐丆丏丆丒丟丆下业(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(UIPanel 丂丟上下丏不丝丒一, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(UIPanel 丂丟上下丏不丝丒一) { }

	}

	internal sealed class 丘丒丕丂丟专与丁丑 : MulticastDelegate
	{

		public 丘丒丕丂丟专与丁丑(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	public static List<UIPanel> list; //Field offset: 0x0
	private static Single[] 下丘一丕下与专业专; //Field offset: 0x8
	private static Vector3[] 东且丄丝七丁且丐丂; //Field offset: 0x10
	private static int 下丙业丞上丄下一丗; //Field offset: 0x18
	public 丌业与下不丈万丐世 onGeometryUpdated; //Field offset: 0x98
	public 丘丒丕丂丟专与丁丑 onRenderQueueUpdated; //Field offset: 0xA0
	public bool showInPanelTool; //Field offset: 0xA8
	public bool generateNormals; //Field offset: 0xA9
	public bool widgetsAreStatic; //Field offset: 0xAA
	public bool cullWhileDragging; //Field offset: 0xAB
	public bool alwaysOnScreen; //Field offset: 0xAC
	public bool anchorOffset; //Field offset: 0xAD
	public bool softBorderPadding; //Field offset: 0xAE
	public 不丂丝丞上丄东丟丛 renderQueue; //Field offset: 0xB0
	public int startingRenderQueue; //Field offset: 0xB4
	public List<UIWidget> widgets; //Field offset: 0xB8
	public List<UIDrawCall> drawCalls; //Field offset: 0xC0
	public Matrix4x4 worldToLocal; //Field offset: 0xC8
	public Vector4 drawCallClipRange; //Field offset: 0x108
	public 丐丆丏丆丒丟丆下业 onClipMove; //Field offset: 0x118
	[HideInInspector]
	[SerializeField]
	private Texture2D mClipTexture; //Field offset: 0x120
	[HideInInspector]
	[SerializeField]
	private float mAlpha; //Field offset: 0x128
	[HideInInspector]
	[SerializeField]
	private 丗丁丑七下丟丘与与 mClipping; //Field offset: 0x12C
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
	private bool 丝丏丙丒丏丒丈丘专; //Field offset: 0x150
	private bool 丑下且丈丌三不丐丏; //Field offset: 0x151
	[SerializeField]
	private Vector2 mClipOffset; //Field offset: 0x154
	private int 东丄丈丌七丂丘不七; //Field offset: 0x15C
	private int 丕与丅一业万丗丌丐; //Field offset: 0x160
	private int 丏万与丂一与丂丞三; //Field offset: 0x164
	private Vector2 丙丆丌七七丆业丂不; //Field offset: 0x168
	private Vector2 丗东丐万七丕丛一与; //Field offset: 0x170
	private bool 三丝丅丘丂丏丒丘下; //Field offset: 0x178
	private bool 丞丄丝丈丑丈丄丐丄; //Field offset: 0x179
	private bool 丝业三一丙丗三丄业; //Field offset: 0x17A
	private UIPanel 丗业七丛丘丙丘丂下; //Field offset: 0x180
	internal Vector2 丐丛且上丘丛丞丐业; //Field offset: 0x188
	private UIScrollView 丆不丕丆下丝丒世丑; //Field offset: 0x190
	private 与丟万丄丅且丟丌丑 与业丆丞丕丗东丕丞; //Field offset: 0x198
	private bool 世不专丁丅丑万丑丄; //Field offset: 0x1A0

	public int 一丗与丕丌丙业三丒
	{
		 get { } //Length: 7
		 set { } //Length: 208
	}

	[Obsolete("Use 'finalClipRegion' or 'baseClipRegion' instead")]
	public Vector4 丁丄丟一丐下下丅业
	{
		 get { } //Length: 14
		 set { } //Length: 30
	}

	public UIPanel 丂丗不一丗不与且丞
	{
		 get { } //Length: 8
	}

	public Vector4 丆万丝一丛三不丝业
	{
		 get { } //Length: 14
		 set { } //Length: 307
	}

	public virtual Vector3[] 万专丆丗且丙丒丙专
	{
		 get { } //Length: 1501
	}

	public virtual bool 万丟万上丐三万七丐
	{
		 get { } //Length: 11
	}

	public int 上丏下丅一丘世丂七
	{
		 get { } //Length: 138
	}

	public Vector4 下丌丅一万丅三丌丘
	{
		 get { } //Length: 212
	}

	[Obsolete("Use 'hasClipping' or 'hasCumulativeClipping' instead")]
	public bool 下世丌世七丈业丅不
	{
		 get { } //Length: 7
	}

	public virtual float 丌丌丏丁一下丕丑业
	{
		 get { } //Length: 9
		 set { } //Length: 249
	}

	public Vector3 与业不丒丏业与丌下
	{
		 get { } //Length: 725
	}

	public static int 丐丏东丄丌上下万丏
	{
		 get { } //Length: 252
	}

	public virtual Vector3[] 丒与丝丐丒丛丄丙丌
	{
		 get { } //Length: 693
	}

	public bool 专万与丞丄丒专丕世
	{
		 get { } //Length: 141
	}

	public int 专上丌丞万丗不丐丑
	{
		 get { } //Length: 7
		 set { } //Length: 22
	}

	public Texture2D 丗丌且丂丝丛不丐丄
	{
		 get { } //Length: 8
		 set { } //Length: 133
	}

	public float 丗丕丒丏业丐三丗丟
	{
		 get { } //Length: 103
	}

	public bool 丕丝丗丕丂丄与丂丐
	{
		 get { } //Length: 23
	}

	public bool 世丐丂丄一丈丆丑下
	{
		 get { } //Length: 137
	}

	public 丗丁丑七下丟丘与与 世丕上且与七三丕下
	{
		 get { } //Length: 7
		 set { } //Length: 32
	}

	public float 业丙丕丒丈东万丙丘
	{
		 get { } //Length: 99
	}

	public Vector2 丛丏且丗万业且丘丁
	{
		 get { } //Length: 25
		 set { } //Length: 77
	}

	public bool 丞丂丅丏丝与东七东
	{
		 get { } //Length: 8
	}

	public Vector2 丞上丗丅丑丙丅与丟
	{
		 get { } //Length: 25
		 set { } //Length: 183
	}

	private static UIPanel() { }

	public UIPanel() { }

	public void AddWidget(UIWidget 业且丙丕三三下丛丑) { }

	public bool Affects(UIWidget 业且丙丕三三下丛丑) { }

	protected virtual void Awake() { }

	public override Vector3 CalculateConstrainOffset(Vector2 丅丕专三不东丒丛丂, Vector2 丈丞万丕专七丆丝丙) { }

	public virtual float CalculateFinalAlpha(int 上丗丗上丅不不丗且) { }

	public static int CompareFunc(UIPanel 丒丄丈丌丘七丐丈丙, UIPanel 丈不丝下丈与业丏丒) { }

	public bool ConstrainTargetToBounds(Transform 丗丛与丝丂丟业上丗, bool 丐丛东东丗丁丟上东) { }

	public bool ConstrainTargetToBounds(Transform 丗丛与丝丂丟业上丗, ref Bounds 万上丆世丑万丏丛丄, bool 丐丛东东丗丁丟上东) { }

	public bool FillDrawCall(UIDrawCall 与下丏万丑不下丏丂) { }

	public static UIPanel Find(Transform 业万丗丞丑业丄丁丕, bool 七丄丌丐丄专万丂丌, int 世丗丈三丒七丛丕下) { }

	public static UIPanel Find(Transform 业万丗丞丑业丄丁丕, bool 七丄丌丐丄专万丂丌) { }

	public static UIPanel Find(Transform 业万丗丞丑业丄丁丕) { }

	public UIDrawCall FindDrawCall(UIWidget 业且丙丕三三下丛丑) { }

	public virtual float get_alpha() { }

	public Vector4 get_baseClipRegion() { }

	public virtual bool get_canBeAnchored() { }

	public int get_clipCount() { }

	public Vector2 get_clipOffset() { }

	public 丗丁丑七下丟丘与与 get_clipping() { }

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

	public virtual Vector3[] get_localCorners() { }

	public static int get_nextUnusedDepth() { }

	public UIPanel get_parentPanel() { }

	public int get_sortingOrder() { }

	public bool get_usedForUI() { }

	public float get_width() { }

	public virtual Vector3[] get_worldCorners() { }

	public virtual Vector3[] GetSides(Transform 且丂丙丑七丁丟丏下) { }

	public Vector2 GetViewSize() { }

	public Vector2 GetWindowSize() { }

	public virtual void Invalidate(bool 丞世丛下万且丅丈丂) { }

	public bool IsVisible(Vector3 丒丄丈丌丘七丐丈丙, Vector3 丈不丝下丈与业丏丒, Vector3 丏丝业丗东下丁且七, Vector3 业一丑上丘一丂丒丁) { }

	public bool IsVisible(Vector3 丘丈下万丕丌丌丌丘) { }

	public bool IsVisible(UIWidget 业且丙丕三三下丛丑) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void ParentHasChanged() { }

	[ContextMenu("Force Refresh")]
	public void RebuildAllDrawCalls() { }

	[ContextMenu("Refresh")]
	public void Refresh() { }

	public static void RefreshAllPanels() { }

	public void RemoveWidget(UIWidget 业且丙丕三三下丛丑) { }

	public virtual void set_alpha(float 丒丂丐丘丂三丅丐丕) { }

	public void set_baseClipRegion(Vector4 丒丂丐丘丂三丅丐丕) { }

	public void set_clipOffset(Vector2 丒丂丐丘丂三丅丐丕) { }

	public void set_clipping(丗丁丑七下丟丘与与 丒丂丐丘丂三丅丐丕) { }

	public void set_clipRange(Vector4 丒丂丐丘丂三丅丐丕) { }

	public void set_clipSoftness(Vector2 丒丂丐丘丂三丅丐丕) { }

	public void set_clipTexture(Texture2D 丒丂丐丘丂三丅丐丕) { }

	public void set_depth(int 丒丂丐丘丂三丅丐丕) { }

	public void set_sortingOrder(int 丒丂丐丘丂三丅丐丕) { }

	[ContextMenu("Set Dirty")]
	public void SetDirty() { }

	public virtual void SetRect(float 且三业与丅一丐丒丝, float 丞丘丞丒丅三三丞丅, float 业丙丕丒丈东万丙丘, float 丗丕丒丏业丐三丗丟) { }

	public void SortWidgets() { }

	private void 丁丘丘丅丂丑丈丌东() { }

	private void 七丏丏三上丝与丌丟() { }

	private void 丅万丁丘丏丌专东丛() { }

	private void 丅世不丟丆世丟丅与() { }

	private void 万丛丙丒丆丐丁不一() { }

	private void 丌丞丁丄丕专下且丈() { }

	protected virtual void 丘专东专东丁丞丐丞() { }

	private void 丛上一上丕丗三丈业() { }

	protected virtual void 东丗一丑丒丘丟丞丌() { }

	protected virtual void 东丙专丕业丆丟丑万() { }

	private void 丝丐丗东丆丝专丑丅() { }

}
