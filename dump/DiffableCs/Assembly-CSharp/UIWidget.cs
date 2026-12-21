//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Widget")]
[ExecuteInEditMode]
public class UIWidget : UIRect
{
	internal sealed class 七丗上七丏丌七丄丝 : MulticastDelegate
	{

		public 七丗上七丏丌七丄丝(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	internal sealed class 万下且丐丑丑丑不丝 : MulticastDelegate
	{

		public 万下且丐丑丑丑不丝(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(UIWidget 业丑三丂丕丄与下世, int 且丛丕丅与世丘丂七, 丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(UIWidget 业丑三丂丕丄与下世, int 且丛丕丅与世丘丂七, 丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一) { }

	}

	internal sealed class 上丐三丁丛丟丈世丐 : MulticastDelegate
	{

		public 上丐三丁丛丟丈世丐(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(Vector3 丘丈下万丕丌丌丌丘, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override bool EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override bool Invoke(Vector3 丘丈下万丕丌丌丌丘) { }

	}

	internal enum 丏丙丌世丌下上丘丅 : int
	{
		Free = 0,
		BasedOnWidth = 1,
		BasedOnHeight = 2,
	}

	internal enum 丗与丙丏且丌丛丛丅 : int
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
	protected 丗与丙丏且丌丛丛丅 mPivot; //Field offset: 0xAC
	[HideInInspector]
	[SerializeField]
	protected int mWidth; //Field offset: 0xB0
	[HideInInspector]
	[SerializeField]
	protected int mHeight; //Field offset: 0xB4
	[HideInInspector]
	[SerializeField]
	protected int mDepth; //Field offset: 0xB8
	public 七丗上七丏丌七丄丝 onChange; //Field offset: 0xC0
	public 与丟万丄丅且丟丌丑 mOnRender; //Field offset: 0xC8
	public bool autoResizeBoxCollider; //Field offset: 0xD0
	public bool hideIfOffScreen; //Field offset: 0xD1
	public 丏丙丌世丌下上丘丅 keepAspectRatio; //Field offset: 0xD4
	public float aspectRatio; //Field offset: 0xD8
	public UIPanel panel; //Field offset: 0xE0
	public 东丝丛丛丛丝丒丄丌 geometry; //Field offset: 0xE8
	public bool fillGeometry; //Field offset: 0xF0
	protected bool 丞世丂一丂丛丄丈七; //Field offset: 0xF1
	protected Vector4 丛丝丕上丟下不丄丞; //Field offset: 0xF4
	private Matrix4x4 下丐七专一丆一丈东; //Field offset: 0x104
	private bool 丞丝世下丈丞丅世业; //Field offset: 0x144
	private bool 丌世与下丏与万丄业; //Field offset: 0x145
	private bool 不丟丏丅业丗专丌上; //Field offset: 0x146
	private float 世丗丝丅丏丘丏且丌; //Field offset: 0x148
	private bool 丞三丙丑世丑东丐东; //Field offset: 0x14C
	public UIDrawCall drawCall; //Field offset: 0x150
	protected Vector3[] 东且丄丝七丁且丐丂; //Field offset: 0x158
	private int 丕与丅一业万丗丌丐; //Field offset: 0x160
	private int 东丄丈丌七丂丘不七; //Field offset: 0x164
	private Vector3 丌业丅丑万东万丑丕; //Field offset: 0x168
	private Vector3 丒东东下专丏丒丞丈; //Field offset: 0x174

	public Color color
	{
		 get { } //Length: 14
		 set { } //Length: 170
	}

	public int 一丗与丕丌丙业三丒
	{
		 get { } //Length: 7
		 set { } //Length: 309
	}

	public override Vector4 丂丛上上丘丂专万丆
	{
		 get { } //Length: 401
	}

	public override int 七七丂丅丙且上下业
	{
		 get { } //Length: 6
	}

	public 丗与丙丏且丌丛丛丅 七丆专丏丑丆丅丘丗
	{
		 get { } //Length: 7
		 set { } //Length: 491
	}

	public override Vector2 丄丂七且丒七丒三七
	{
		 get { } //Length: 88
	}

	public override Texture 丆丆丌与上丌丙丘丆
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	public override Texture 万三丘上丘丙七丙丟
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	public virtual Vector3[] 万专丆丗且丙丒丙专
	{
		 get { } //Length: 547
	}

	public Vector2 下丆丙下丗上丕丁丟
	{
		 get { } //Length: 13
	}

	public override Shader 下丛东丂上丑丟丝丅
	{
		 get { } //Length: 133
		 set { } //Length: 142
	}

	public virtual float 丌丌丏丁一下丕丑业
	{
		 get { } //Length: 9
		 set { } //Length: 46
	}

	public Vector4 不万丂丐丞七世丟一
	{
		 get { } //Length: 14
		 set { } //Length: 181
	}

	public bool 与丘丙世丛丛丞丂上
	{
		 get { } //Length: 125
	}

	public override Material 丏与丆丁世一丅丂丌
	{
		 get { } //Length: 3
		 set { } //Length: 142
	}

	public Vector3 丏丏丗丆七东三与丘
	{
		 get { } //Length: 258
	}

	public bool 丐七上一丘丏丛业丏
	{
		 get { } //Length: 273
	}

	public int 丑丗丑世丌丄丄丐丆
	{
		 get { } //Length: 202
	}

	public override int 丑业丞不一世丅丅丐
	{
		 get { } //Length: 6
	}

	public virtual Vector3[] 丒与丝丐丒丛丄丙丌
	{
		 get { } //Length: 294
	}

	public int 丗丕丒丏业丐三丗丟
	{
		 get { } //Length: 7
		 set { } //Length: 622
	}

	public Vector3 世与且七世一东与丂
	{
		 get { } //Length: 159
	}

	public 与丟万丄丅且丟丌丑 丙上丝丘丈丆丁三丅
	{
		 get { } //Length: 8
		 set { } //Length: 527
	}

	public int 业丙丕丒丈东万丙丘
	{
		 get { } //Length: 7
		 set { } //Length: 619
	}

	public override Vector4 丝且丞七丆丐一丄丅
	{
		 get { } //Length: 66
		 set { } //Length: 3
	}

	[Obsolete("There is no relative scale anymore. Widgets now have width and height instead")]
	public Vector2 丟一东上一丟与三下
	{
		 get { } //Length: 69
	}

	public bool 丟下丂丂丈丏丝丟丑
	{
		 get { } //Length: 54
	}

	public 丗与丙丏且丌丛丛丅 丟丗丅丙丑三七丁一
	{
		 get { } //Length: 7
		 set { } //Length: 73
	}

	public UIWidget() { }

	protected virtual void Awake() { }

	public Bounds CalculateBounds(Transform 丂丄且丟业下丙与丅) { }

	public Bounds CalculateBounds() { }

	public float CalculateCumulativeAlpha(int 上丗丗上丅不不丗且) { }

	public virtual float CalculateFinalAlpha(int 上丗丗上丅不不丗且) { }

	public void CheckLayer() { }

	public UIPanel CreatePanel() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int FullCompareFunc(UIWidget 丙丘丄三丙丗丁丟丑, UIWidget 丒丟丂与下丅丒丅丝) { }

	public virtual float get_alpha() { }

	public override Vector4 get_border() { }

	public Color get_color() { }

	public int get_depth() { }

	public override Vector4 get_drawingDimensions() { }

	public Vector4 get_drawRegion() { }

	public bool get_hasBoxCollider() { }

	public bool get_hasVertices() { }

	public int get_height() { }

	public bool get_isVisible() { }

	public Vector3 get_localCenter() { }

	public virtual Vector3[] get_localCorners() { }

	public override Vector2 get_localSize() { }

	public override Texture get_mainTexture() { }

	public override Material get_material() { }

	public override int get_minHeight() { }

	public override int get_minWidth() { }

	public 与丟万丄丅且丟丌丑 get_onRender() { }

	public 丗与丙丏且丌丛丛丅 get_pivot() { }

	public Vector2 get_pivotOffset() { }

	public 丗与丙丏且丌丛丛丅 get_rawPivot() { }

	public int get_raycastDepth() { }

	public Vector2 get_relativeSize() { }

	public override Shader get_shader() { }

	public override Texture get_textureAlpha() { }

	public int get_width() { }

	public Vector3 get_worldCenter() { }

	public virtual Vector3[] get_worldCorners() { }

	public virtual Vector3[] GetSides(Transform 且丂丙丑七丁丟丏下) { }

	public virtual void Invalidate(bool 丞世丛下万且丅丈丂) { }

	public override void MakePixelPerfect() { }

	public override void MarkAsChanged() { }

	private void OnApplicationPause(bool 丟上丁七上丐七丅丐) { }

	private void OnDestroy() { }

	protected virtual void OnDisable() { }

	public override void OnFill(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int PanelCompareFunc(UIWidget 丙丘丄三丙丗丁丟丑, UIWidget 丒丟丂与下丅丒丅丝) { }

	public virtual void ParentHasChanged() { }

	public void RemoveFromPanel() { }

	public void ResizeCollider() { }

	public virtual void set_alpha(float 丒丂丐丘丂三丅丐丕) { }

	public override void set_border(Vector4 丒丂丐丘丂三丅丐丕) { }

	public void set_color(Color value) { }

	public void set_depth(int 丒丂丐丘丂三丅丐丕) { }

	public void set_drawRegion(Vector4 丒丂丐丘丂三丅丐丕) { }

	public void set_height(int 丒丂丐丘丂三丅丐丕) { }

	public override void set_mainTexture(Texture 丒丂丐丘丂三丅丐丕) { }

	public override void set_material(Material 丒丂丐丘丂三丅丐丕) { }

	public void set_onRender(与丟万丄丅且丟丌丑 丒丂丐丘丂三丅丐丕) { }

	public void set_pivot(丗与丙丏且丌丛丛丅 丒丂丐丘丂三丅丐丕) { }

	public void set_rawPivot(丗与丙丏且丌丛丛丅 丒丂丐丘丂三丅丐丕) { }

	public override void set_shader(Shader 丒丂丐丘丂三丅丐丕) { }

	public override void set_textureAlpha(Texture 丒丂丐丘丂三丅丐丕) { }

	public void set_width(int 丒丂丐丘丂三丅丐丕) { }

	public void SetDimensions(int 业且丙丕三三下丛丑, int 丕且丞丄丄下丑专丅) { }

	public void SetDirty() { }

	public virtual void SetRect(float 且三业与丅一丐丒丝, float 丞丘丞丒丅三三丞丅, float 业丙丕丒丈东万丙丘, float 丗丕丒丏业丐三丗丟) { }

	public bool UpdateGeometry(int 丐丈丙丟东丞与丝丌) { }

	public bool UpdateTransform(int 丐丈丙丟东丞与丝丌) { }

	public bool UpdateVisibility(bool 且东丌业丈丁不下丌, bool 丒丝七丁丅丙丌一且) { }

	public void WriteToBuffers(丆不丆丐丈世丕东丏<Vector3> 丐世一丞专丆丑专丈, 丆不丆丐丈世丕东丏<Vector2> 丁丏下丗丌丕丑丆丄, 丆不丆丐丈世丕东丏<Color32> 丏丝业丗东下丁且七, 丆不丆丐丈世丕东丏<Vector3> 丏不丐丑丈世万东丗, 丆不丆丐丈世丕东丏<Vector4> 东世丂丗丄丏丁不丝) { }

	protected void 三丞丈丌东专世东丏(int 上丗丗上丅不不丗且) { }

	protected virtual void 上下丞东丆丒丒丄三() { }

	protected virtual void 丘专东专东丁丞丐丞() { }

	protected override void 丛与上丂丟七三丛丟() { }

	protected virtual void 东丗一丑丒丘丟丞丌() { }

	protected virtual void 东丙专丕业丆丟丑万() { }

}
