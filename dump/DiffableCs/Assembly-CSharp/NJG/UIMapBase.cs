namespace NJG;

public abstract class UIMapBase : MonoBehaviour
{
	internal sealed class 不丟丙一下与丌丘上 : MulticastDelegate
	{

		public 不丟丙一下与丌丘上(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	internal enum 丗与丙丏且丌丛丛丅 : int
	{
		BottomLeft = 0,
		Left = 1,
		TopLeft = 2,
		Top = 3,
		TopRight = 4,
		Right = 5,
		BottomRight = 6,
		Bottom = 7,
		Center = 8,
	}

	[CompilerGenerated]
	private sealed class 东丌丌丆丂丒七丒丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIMapBase <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 东丌丌丆丂丒七丒丄(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public 不丟丙一下与丌丘上 iconsUpdated; //Field offset: 0x20
	public 三丌丟丄丛上丛上丁 shaderType; //Field offset: 0x28
	public Texture maskTexture; //Field offset: 0x30
	public float mapBorderRadius; //Field offset: 0x38
	public Vector2 margin; //Field offset: 0x3C
	public 丗与丙丏且丌丛丛丅 pivot; //Field offset: 0x44
	[SerializeField]
	protected float mBaseZoom; //Field offset: 0x48
	protected float 丘丂丄丕七丙东丛丛; //Field offset: 0x4C
	public float complexZoom; //Field offset: 0x50
	[SerializeField]
	public float scaleOnMovingFactor; //Field offset: 0x54
	[SerializeField]
	public float zoomAmount; //Field offset: 0x58
	public Transform target; //Field offset: 0x60
	public string targetTag; //Field offset: 0x68
	public Transform iconRootParent; //Field offset: 0x70
	[SerializeField]
	public float minZoom; //Field offset: 0x78
	[SerializeField]
	public float maxZoom; //Field offset: 0x7C
	[Range(0, 1)]
	[SerializeField]
	public float zoomSpeed; //Field offset: 0x80
	[SerializeField]
	public KeyCode zoomInKey; //Field offset: 0x84
	[SerializeField]
	public KeyCode zoomOutKey; //Field offset: 0x88
	[SerializeField]
	public bool limitBounds; //Field offset: 0x8C
	[SerializeField]
	public bool rotateWithPlayer; //Field offset: 0x8D
	[SerializeField]
	public bool mouseWheelEnabled; //Field offset: 0x8E
	[SerializeField]
	public bool panning; //Field offset: 0x8F
	[SerializeField]
	public 与东丛丏丟丑下下丄 panningEasing; //Field offset: 0x90
	[SerializeField]
	public float panningSpeed; //Field offset: 0x94
	[SerializeField]
	public float panningSensitivity; //Field offset: 0x98
	[SerializeField]
	public bool panningMoveBack; //Field offset: 0x9C
	[SerializeField]
	public KeyCode[] keysInUse; //Field offset: 0xA0
	[SerializeField]
	public Vector2 panningPosition; //Field offset: 0xA8
	public float mapAngle; //Field offset: 0xB0
	public Vector2 scrollPosition; //Field offset: 0xB4
	public bool drawDirectionalLines; //Field offset: 0xBC
	public Shader linesShader; //Field offset: 0xC0
	public int linePoints; //Field offset: 0xC8
	public Color lineColor; //Field offset: 0xCC
	public float lineWidth; //Field offset: 0xDC
	public List<Transform> controlPoints; //Field offset: 0xE0
	[SerializeField]
	public bool calculateBorder; //Field offset: 0xE8
	[SerializeField]
	public bool tapOnMap; //Field offset: 0xE9
	protected bool 不丌丏丈上丌丗丞丛; //Field offset: 0xEA
	[CompilerGenerated]
	private bool <上丄丕丈丐丕丞一专>k__BackingField; //Field offset: 0xEB
	[HideInInspector]
	[SerializeField]
	protected Transform mMapTrans; //Field offset: 0xF0
	[HideInInspector]
	[SerializeField]
	protected Vector3 mZoom; //Field offset: 0xF8
	[HideInInspector]
	[SerializeField]
	protected List<UIMapIconBase> mList; //Field offset: 0x108
	[HideInInspector]
	[SerializeField]
	protected Transform mIconRoot; //Field offset: 0x110
	[HideInInspector]
	[SerializeField]
	protected Transform mTrans; //Field offset: 0x118
	[HideInInspector]
	[SerializeField]
	protected Vector2 mMapScale; //Field offset: 0x120
	[HideInInspector]
	[SerializeField]
	protected Vector2 mMapHalfScale; //Field offset: 0x128
	[HideInInspector]
	[SerializeField]
	protected Vector2 mIconScale; //Field offset: 0x130
	[HideInInspector]
	[SerializeField]
	protected Matrix4x4 mMatrix; //Field offset: 0x138
	[HideInInspector]
	[SerializeField]
	protected Matrix4x4 rMatrix; //Field offset: 0x178
	[HideInInspector]
	[SerializeField]
	protected bool mMapScaleChanged; //Field offset: 0x1B8
	[HideInInspector]
	[SerializeField]
	protected int mDepth; //Field offset: 0x1BC
	protected Vector3 丑丕丞一一丘下丒丏; //Field offset: 0x1C0
	protected Vector3 丟丟下丙丏丄丆丏丑; //Field offset: 0x1CC
	protected int 丕丐下丑丒丗丗一丗; //Field offset: 0x1D8
	private float 丗三七丟丟七东丝丐; //Field offset: 0x1DC
	private float 上丅丛三丈丙七一丅; //Field offset: 0x1E0
	private float 丌上丙丕丌丙且东丞; //Field offset: 0x1E4
	protected Texture 丙丆三下下丄丙丕丛; //Field offset: 0x1E8
	protected List<UIMapIconBase> 三丌丄万丞上下丘丆; //Field offset: 0x1F0
	protected int 丙上丞业与丑丄不与; //Field offset: 0x1F8
	protected NJGMapBase 业上业一丝不丞万且; //Field offset: 0x200
	protected bool 丈七东专业丏三丗丘; //Field offset: 0x208
	[SerializeField]
	protected Renderer mRenderer; //Field offset: 0x210
	[SerializeField]
	protected Color mColor; //Field offset: 0x218
	protected Quaternion 不一世丑丅与丏丗专; //Field offset: 0x228
	protected Vector3 丝丅丐三七丙丝丑东; //Field offset: 0x238
	[SerializeField]
	private 与东丛丏丟丑下下丄 mZoomEasing; //Field offset: 0x244
	private Vector2 丂上丕丟与万丞业万; //Field offset: 0x248
	private bool 丂丟世丑丌一丟丅丐; //Field offset: 0x250
	protected Vector3 丝丛丗丘三丛一丄万; //Field offset: 0x254
	private int 东世丅丘丛丅且与丂; //Field offset: 0x260
	[SerializeField]
	private Vector3 mArrScale; //Field offset: 0x264
	private Camera 东三丛三丘丕丏三万; //Field offset: 0x270
	private bool 丘丗丆丈丏丈丒丌一; //Field offset: 0x278
	private Transform 丛丂丛三丟丄七丐丅; //Field offset: 0x280
	private LineRenderer 丈丒丒不丒丆丅丗与; //Field offset: 0x288
	[SerializeField]
	protected Vector2 mMapScaleSize; //Field offset: 0x290
	protected bool 丆且专丌世丟丕丏丑; //Field offset: 0x298
	protected Vector3 丛丝专万丕七丆下丂; //Field offset: 0x29C
	private Vector3 丐专丁丅丛丂东丈丛; //Field offset: 0x2A8
	protected Vector2 丒丁与丐丟业丏丕丂; //Field offset: 0x2B4
	private GameObject 三丘丁丘丐丈三一一; //Field offset: 0x2C0
	private Mesh 丏丟丄一不万丐丂丙; //Field offset: 0x2C8
	private Material 丁一丝丁丑丛下丆不; //Field offset: 0x2D0
	private int 丐丂七丘丟丗丗丄丒; //Field offset: 0x2D8
	private int 世万万丗与丝丌东丁; //Field offset: 0x2DC
	private Color 七世丝一丙丛丈丒丐; //Field offset: 0x2E0
	private float 丝丌不丑丕东丞丏一; //Field offset: 0x2F0
	private Vector3 东丏三丅专丌且业丈; //Field offset: 0x2F4
	private Vector3 丏且丁一且下丑丈世; //Field offset: 0x300
	private Vector2 与丆丙丆业丑丌一丌; //Field offset: 0x30C
	protected Vector2 丗东专丘丆下丞万丅; //Field offset: 0x314
	protected Transform 丁七丒丈丝不丟丁万; //Field offset: 0x320
	private Animation 丏丄丆下万丑丁丟丗; //Field offset: 0x328
	private bool 丂丐丙专丏丘世下丅; //Field offset: 0x330
	private bool 不丑丙丌三丌丂且一; //Field offset: 0x331

	public int 一丗与丕丌丙业三丒
	{
		 get { } //Length: 73
		 set { } //Length: 86
	}

	public override bool 一丞三且丞一丗三丅
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	protected override Vector3 三下三丏丘丒东丆世
	{
		 get { } //Length: 59
	}

	public override Color 上七丙世下丘丈丘世
	{
		 get { } //Length: 14
		 set { } //Length: 78
	}

	public override Renderer 上丟丑丟上丘东七业
	{
		 get { } //Length: 286
		 set { } //Length: 19
	}

	public override Transform 下丝丟东一丞丛丛丗
	{
		 get { } //Length: 318
	}

	public bool 与丘丙世丛丛丞丂上
	{
		 get { } //Length: 185
	}

	public override Material 丏与丆丁世一丅丂丌
	{
		 get { } //Length: 140
		 set { } //Length: 57
	}

	public override Vector2 且七丁丒丝丐丘丟下
	{
		 get { } //Length: 73
		 set { } //Length: 96
	}

	public bool 世丂丑丁与丂丕丑世
	{
		 get { } //Length: 111
	}

	protected bool 世三与专世丗丁丟丏
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public float 丘与世万丝丑丅丁万
	{
		 get { } //Length: 6
		 set { } //Length: 16
	}

	public override Vector2 东不丅上不三专且且
	{
		 get { } //Length: 123
	}

	public Transform 东丙七丁一丟丗世丑
	{
		 get { } //Length: 136
	}

	public Transform 丝丈且上丒东丌万丂
	{
		 get { } //Length: 192
	}

	public override Vector3 丞上丝丄上与丙丟丟
	{
		 get { } //Length: 108
	}

	public float 丟丕丆一丂丁专东不
	{
		 get { } //Length: 6
		 set { } //Length: 35
	}

	public 与东丛丏丟丑下下丄 丟世不丕万下丒三丅
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public bool 丟丘丕丁业万专丆丂
	{
		 get { } //Length: 20
	}

	protected UIMapBase() { }

	protected override void Awake() { }

	public void ComputeWorldTransform() { }

	public override Vector3 get_arrowScale() { }

	public Transform get_cachedTransform() { }

	public int get_depth() { }

	public Transform get_iconRoot() { }

	public bool get_isMouseOut() { }

	[CompilerGenerated]
	public override bool get_isMouseOver() { }

	public bool get_isPanning() { }

	public bool get_isVisible() { }

	public override Color get_mapColor() { }

	public override Vector2 get_mapHalfScale() { }

	public override Vector2 get_mapScale() { }

	public override Material get_material() { }

	public override Renderer get_planeRenderer() { }

	public override Transform get_rendererTransform() { }

	public float get_scaleOnMoving() { }

	public float get_zoom() { }

	public 与东丛丏丟丑下下丄 get_zoomEasing() { }

	public Vector3 GetDirection(Vector3 七万丁丞丒丒丘丛万) { }

	public Vector2 GetDirection(Vector2 七万丁丞丒丒丘丛万) { }

	public override UIMapIconBase GetEntry(NJGMapItem 丗专不业丅丙丅三丞) { }

	public override void Hide() { }

	public Vector3 MapToWorld(Vector2 丈万一丗丕专丌丌丑) { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void ResetPanning() { }

	public void set_depth(int 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override void set_isMouseOver(bool 丒丂丐丘丂三丅丐丕) { }

	public override void set_mapColor(Color 丒丂丐丘丂三丅丐丕) { }

	public override void set_mapScale(Vector2 丒丂丐丘丂三丅丐丕) { }

	public override void set_material(Material 丒丂丐丘丂三丅丐丕) { }

	public override void set_planeRenderer(Renderer 丒丂丐丘丂三丅丐丕) { }

	public void set_scaleOnMoving(float 丒丂丐丘丂三丅丐丕) { }

	public void set_zoom(float 丒丂丐丘丂三丅丐丕) { }

	public void set_zoomEasing(与东丛丏丟丑下下丄 丒丂丐丘丂三丅丐丕) { }

	public override void Show() { }

	protected override void Start() { }

	public void Toggle() { }

	protected override void Update() { }

	public void UpdateScrollPosition(bool 丅丟且丂丞丄丝七丆 = false) { }

	public void WorldScrollPosition() { }

	public Vector2 WorldToMap(Vector3 丘丈下万丕丌丌丌丘) { }

	public void ZoomIn(float 一丏万且丕丞且丄丟) { }

	public void ZoomOut(float 一丏万且丕丞且丄丟) { }

	protected bool 丁专丏丑丒东一丅丄() { }

	protected override void 丁丕不与丕一丅上丒(NJGMapItem 丂丛且丒且丈上不东) { }

	protected void 丂丕一丛万七且丁丏(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丅丆三世丝丁与东不(float 丟丕丆一丂丁专东不) { }

	private void 三专不丂且丞业丘且() { }

	[IteratorStateMachine(typeof(东丌丌丆丂丒七丒丄))]
	private IEnumerator 上万七丂丗丆七丞丌() { }

	protected override bool 上下丞东丆丒丒丄三() { }

	protected override void 上丞丕丄丈丆丟上三() { }

	protected override void 丌丆丛丗业丐七丄丌() { }

	protected override Vector3 不七丘丆下丕与丅丒() { }

	protected override void 与丒七下丐丁一上丝() { }

	protected void 丏丁丙专丙丙丙与与() { }

	protected override Transform 丒丆丝丁与丙丟丗丙() { }

	private void 丒丌不丅丟丌世丑东(Vector3 东万丝丗东丏七丅丆) { }

	protected override void 丒丒丅丝丟丑上且业() { }

	protected bool 丗世丑丛下丁丑丐丌(Vector2 丈万一丗丕专丌丌丑) { }

	private void 丕丑一与丕丙丕专丙() { }

	protected override void 丙上世且世丆七上丐(UIMapIconBase 专丅丑且丟东世丙丟) { }

	protected override void 丙丑丅且丈世丑丗三() { }

	private void 东丑丂丕丐丂且丝且() { }

	protected override void 东丗一丑丒丘丟丞丌() { }

	protected override void 丝丂丛丐业丏丝丏下() { }

	protected override void 丞且世丝丂专世且东() { }

	protected override void 丞丟丑一丂丂丌七丅(UIMapIconBase 丏上丒丑丈且丛东丘) { }

	protected override void 丟不下丅丛丙丘丝丘(Vector2 下丈丂专丑丅与丑丁) { }

}
