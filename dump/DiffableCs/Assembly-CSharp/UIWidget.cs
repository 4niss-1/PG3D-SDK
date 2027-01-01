//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Widget")]
[ExecuteInEditMode]
public class UIWidget : UIRect
{
	public delegate 丁丘丘丙业三丑与不
	{

		public 丁丘丘丙业三丑与不(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(Vector3 丕丟丌丑一丄丕东丙, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual bool EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual bool Invoke(Vector3 丕丟丌丑一丄丕东丙) { }

	}

	public delegate 丅东万一业丈下丒三
	{

		public 丅东万一业丈下丒三(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public enum 丒东丗上丅丗丞丑丒
	{
		Free = 0,
		BasedOnWidth = 1,
		BasedOnHeight = 2,
	}

	public delegate 丗丅丝丂丗丕丙东丆
	{

		public 丗丅丝丂丗丕丙东丆(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(UIWidget 丐丑不丛丑丗丙丄不, int 丛丛丞丗上丁丟世丁, 与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(UIWidget 丐丑不丛丑丗丙丄不, int 丛丛丞丗上丁丟世丁, 与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东) { }

	}

	public enum 丞丄丝丈丒丆不万丙
	{
		TopLeft = 0,
		Top = 1,
		TopRight = 2,
		Left = 3,
		Center = 4,
		Right = 5,
		BottomLeft = 6,
		Bottom = 7,
		BottomRight = 8,
	}

	[SerializeField]
	private bool _isMinimapLabel; //Field offset: 0x98
	[HideInInspector]
	[SerializeField]
	protected Color mColor; //Field offset: 0x9C
	[HideInInspector]
	[SerializeField]
	protected 丞丄丝丈丒丆不万丙 mPivot; //Field offset: 0xAC
	[HideInInspector]
	[SerializeField]
	protected int mWidth; //Field offset: 0xB0
	[HideInInspector]
	[SerializeField]
	protected int mHeight; //Field offset: 0xB4
	[HideInInspector]
	[SerializeField]
	protected int mDepth; //Field offset: 0xB8
	public 丅东万一业丈下丒三 onChange; //Field offset: 0xC0
	public 丝丌不丛丂丟丕上丙 mOnRender; //Field offset: 0xC8
	public bool autoResizeBoxCollider; //Field offset: 0xD0
	public bool hideIfOffScreen; //Field offset: 0xD1
	public 丒东丗上丅丗丞丑丒 keepAspectRatio; //Field offset: 0xD4
	public float aspectRatio; //Field offset: 0xD8
	public UIPanel panel; //Field offset: 0xE0
	public 丏三丄丕丗丁丆专下 geometry; //Field offset: 0xE8
	public bool fillGeometry; //Field offset: 0xF0
	protected bool 业丐与东丌东三上东; //Field offset: 0xF1
	protected Vector4 丕业丟丑业丗三丅丕; //Field offset: 0xF4
	private Matrix4x4 七丂世三丛丑上丙丒; //Field offset: 0x104
	private bool 丏丕丙丁丂东七专且; //Field offset: 0x144
	private bool 一七业丅一一丙丛丘; //Field offset: 0x145
	private bool 万丛不丕丙业丕东丛; //Field offset: 0x146
	private float 丒丈且丞世万专下下; //Field offset: 0x148
	private bool 且业丅业且丄丂丟丙; //Field offset: 0x14C
	public UIDrawCall drawCall; //Field offset: 0x150
	protected Vector3[] 世丌丆丌丆丑业丕专; //Field offset: 0x158
	private int 丁业丅丛丛东丘世丏; //Field offset: 0x160
	private int 世丆丂丈三七丐丄丕; //Field offset: 0x164
	private Vector3 专丂且万且丄下与上; //Field offset: 0x168
	private Vector3 专丏丁丒丌丛丆与丒; //Field offset: 0x174

	public Color color
	{
		 get { } //Length: 14
		 set { } //Length: 170
	}

	public Vector3 一丄与一丞丆丟丈不
	{
		 get { } //Length: 159
	}

	public bool 一丌三丕万专丞世三
	{
		 get { } //Length: 273
	}

	public override float 丁上丈丛丌丄专丏丆
	{
		 get { } //Length: 9
		 set { } //Length: 46
	}

	public int 丁丞丆丐丑不下丑世
	{
		 get { } //Length: 7
		 set { } //Length: 622
	}

	[Obsolete("There is no relative scale anymore. Widgets now have width and height instead")]
	public Vector2 丄丘且丁丂东业东丂
	{
		 get { } //Length: 69
	}

	public int 三世且上世丌丂丏万
	{
		 get { } //Length: 7
		 set { } //Length: 309
	}

	public override Vector3[] 丌一与丘一丛专丕丐
	{
		 get { } //Length: 294
	}

	public Vector2 丌丙丞七不丘丙丛下
	{
		 get { } //Length: 13
	}

	public virtual Shader 不丅与丟一丆业专丞
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	public bool 与下一丟丌下丂丆业
	{
		 get { } //Length: 125
	}

	public override Vector3[] 丏与三丘不丑丈东东
	{
		 get { } //Length: 547
	}

	public virtual int 丐丌与丄与丞丟东丕
	{
		 get { } //Length: 6
	}

	public virtual Vector4 丐东下丄丏丑丞丌专
	{
		 get { } //Length: 401
	}

	public 丝丌不丛丂丟丕上丙 丑丅丕世下丝丏丘丞
	{
		 get { } //Length: 8
		 set { } //Length: 527
	}

	public virtual Texture 丑专丗上世丟丗丛不
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	public bool 专丗丏且东七不丏丈
	{
		 get { } //Length: 54
	}

	public virtual Material 丗一丗世丟三丟丘业
	{
		 get { } //Length: 3
		 set { } //Length: 142
	}

	public virtual Vector4 丗且不丆丐丁世丁丐
	{
		 get { } //Length: 66
		 set { } //Length: 3
	}

	public Vector3 丕与与丑丅丛丙丙丟
	{
		 get { } //Length: 258
	}

	public 丞丄丝丈丒丆不万丙 世丞丅丑丞丝丛丝世
	{
		 get { } //Length: 7
		 set { } //Length: 73
	}

	public Vector4 丙丂一丘七丘丞丌丒
	{
		 get { } //Length: 14
		 set { } //Length: 181
	}

	public int 业下三专丏丛丛东丈
	{
		 get { } //Length: 202
	}

	public 丞丄丝丈丒丆不万丙 业与丙丈丌丘丟丕丝
	{
		 get { } //Length: 7
		 set { } //Length: 491
	}

	public virtual Vector2 丛一不丑丂丅一丁丄
	{
		 get { } //Length: 88
	}

	public virtual Texture 丛万丞丒业与三下专
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	public virtual int 丝丂下且丅丆丁丛且
	{
		 get { } //Length: 6
	}

	public int 丟专七且丂丛丞专丌
	{
		 get { } //Length: 7
		 set { } //Length: 619
	}

	public UIWidget() { }

	protected override void Awake() { }

	public Bounds CalculateBounds(Transform 万丏丗丙丌丄丏丕且) { }

	public Bounds CalculateBounds() { }

	public float CalculateCumulativeAlpha(int 一丆三丈丙丁三不丐) { }

	public override float CalculateFinalAlpha(int 一丆三丈丙丁三不丐) { }

	public void CheckLayer() { }

	public UIPanel CreatePanel() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int FullCompareFunc(UIWidget 专丗东三丕丛业业且, UIWidget 业七丛丌丐丅业丏丅) { }

	public override float get_alpha() { }

	public virtual Vector4 get_border() { }

	public Color get_color() { }

	public int get_depth() { }

	public virtual Vector4 get_drawingDimensions() { }

	public Vector4 get_drawRegion() { }

	public bool get_hasBoxCollider() { }

	public bool get_hasVertices() { }

	public int get_height() { }

	public bool get_isVisible() { }

	public Vector3 get_localCenter() { }

	public override Vector3[] get_localCorners() { }

	public virtual Vector2 get_localSize() { }

	public virtual Texture get_mainTexture() { }

	public virtual Material get_material() { }

	public virtual int get_minHeight() { }

	public virtual int get_minWidth() { }

	public 丝丌不丛丂丟丕上丙 get_onRender() { }

	public 丞丄丝丈丒丆不万丙 get_pivot() { }

	public Vector2 get_pivotOffset() { }

	public 丞丄丝丈丒丆不万丙 get_rawPivot() { }

	public int get_raycastDepth() { }

	public Vector2 get_relativeSize() { }

	public virtual Shader get_shader() { }

	public virtual Texture get_textureAlpha() { }

	public int get_width() { }

	public Vector3 get_worldCenter() { }

	public override Vector3[] get_worldCorners() { }

	public override Vector3[] GetSides(Transform 万丅丑且世丙业丗丏) { }

	public override void Invalidate(bool 丙下丗三七丏万丐丙) { }

	public virtual void MakePixelPerfect() { }

	public virtual void MarkAsChanged() { }

	private void OnApplicationPause(bool 上丙丁三丄丈丘丞丞) { }

	private void OnDestroy() { }

	protected override void OnDisable() { }

	public virtual void OnFill(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int PanelCompareFunc(UIWidget 专丗东三丕丛业业且, UIWidget 业七丛丌丐丅业丏丅) { }

	public override void ParentHasChanged() { }

	public void RemoveFromPanel() { }

	public void ResizeCollider() { }

	public override void set_alpha(float 丁丗世下七丒丑丏丒) { }

	public virtual void set_border(Vector4 丁丗世下七丒丑丏丒) { }

	public void set_color(Color value) { }

	public void set_depth(int 丁丗世下七丒丑丏丒) { }

	public void set_drawRegion(Vector4 丁丗世下七丒丑丏丒) { }

	public void set_height(int 丁丗世下七丒丑丏丒) { }

	public virtual void set_mainTexture(Texture 丁丗世下七丒丑丏丒) { }

	public virtual void set_material(Material 丁丗世下七丒丑丏丒) { }

	public void set_onRender(丝丌不丛丂丟丕上丙 丁丗世下七丒丑丏丒) { }

	public void set_pivot(丞丄丝丈丒丆不万丙 丁丗世下七丒丑丏丒) { }

	public void set_rawPivot(丞丄丝丈丒丆不万丙 丁丗世下七丒丑丏丒) { }

	public virtual void set_shader(Shader 丁丗世下七丒丑丏丒) { }

	public virtual void set_textureAlpha(Texture 丁丗世下七丒丑丏丒) { }

	public void set_width(int 丁丗世下七丒丑丏丒) { }

	public void SetDimensions(int 丌丈丟丗东专不丏丄, int 丞与一丛丒丏丟丑丏) { }

	public void SetDirty() { }

	public override void SetRect(float 丈丘专丁丒万丄丒丝, float 专丝丌不丞丁丕上丂, float 丟专七且丂丛丞专丌, float 丁丞丆丐丑不下丑世) { }

	public bool UpdateGeometry(int 世业不丐七丛业丞下) { }

	public bool UpdateTransform(int 世业不丐七丛业丞下) { }

	public bool UpdateVisibility(bool 丞丒一东丛丒丐丁万, bool 且七丂丆东丄丟一上) { }

	public void WriteToBuffers(与丂一丂丄且下丂一<Vector3> 丑丕丛丒丑丛丟不下, 与丂一丂丄且下丂一<Vector2> 丐丞万不丞丝丄丑丂, 与丂一丂丄且下丂一<Color32> 丌丛丘业丁丅丑丂丈, 与丂一丂丄且下丂一<Vector3> 业丂丟丂业万丞一且, 与丂一丂丄且下丂一<Vector4> 丕丙下丕丈世丒丒丑) { }

	protected override void 一丈丘一丛丆且下丄() { }

	protected override void 丈下不丁丘丅丁丏丟() { }

	protected override void 上丐丁与丗七与与且() { }

	protected virtual void 丗上上丁与丒丞下丑() { }

	protected override void 丘丞丂上丒业丅一上() { }

	protected void 丞不丂丅丑丁三丑世(int 一丆三丈丙丁三不丐) { }

}
