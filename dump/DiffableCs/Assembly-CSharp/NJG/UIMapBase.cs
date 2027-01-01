namespace NJG;

public abstract class UIMapBase : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丅丛丐丝三丑丟上上 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIMapBase <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丅丛丐丝三丑丟上上(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum 丞丄丝丈丒丆不万丙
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

	public delegate 丟上丂不丑与且丆丄
	{

		public 丟上丂不丑与且丆丄(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public 丟上丂不丑与且丆丄 iconsUpdated; //Field offset: 0x20
	public 一丟丝丝三丑丌东丄 shaderType; //Field offset: 0x28
	public Texture maskTexture; //Field offset: 0x30
	public float mapBorderRadius; //Field offset: 0x38
	public Vector2 margin; //Field offset: 0x3C
	public 丞丄丝丈丒丆不万丙 pivot; //Field offset: 0x44
	[SerializeField]
	protected float mBaseZoom; //Field offset: 0x48
	protected float 丌丏丏下三丅世丛丈; //Field offset: 0x4C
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
	public 丝丝丈丟丄丒丅丑丛 panningEasing; //Field offset: 0x90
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
	protected bool 东丕丒丞丒丕丙万七; //Field offset: 0xEA
	[CompilerGenerated]
	private bool <且丘丌丄丌丘且丄专>k__BackingField; //Field offset: 0xEB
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
	protected Vector3 丛丝丑丝东上丝世丁; //Field offset: 0x1C0
	protected Vector3 丘丛丞丞丝万且丄不; //Field offset: 0x1CC
	protected int 丙丄丐不丗万丈丗丆; //Field offset: 0x1D8
	private float 丙三上丕丂丗与东与; //Field offset: 0x1DC
	private float 丈业业丗丂丁丌丅丛; //Field offset: 0x1E0
	private float 丐上业丏丏丄丆一丌; //Field offset: 0x1E4
	protected Texture 不丅下丂丄丙丝丌丅; //Field offset: 0x1E8
	protected List<UIMapIconBase> 丑丙丒业七丘丞世七; //Field offset: 0x1F0
	protected int 专七丐丏丒万业下三; //Field offset: 0x1F8
	protected NJGMapBase 丟丅丞丅业万丞万一; //Field offset: 0x200
	protected bool 丐丄一丑丑丐专丁丝; //Field offset: 0x208
	[SerializeField]
	protected Renderer mRenderer; //Field offset: 0x210
	[SerializeField]
	protected Color mColor; //Field offset: 0x218
	protected Quaternion 丐丈与丅丗一丌丆三; //Field offset: 0x228
	protected Vector3 丂丙丑丁丗下丘丗不; //Field offset: 0x238
	[SerializeField]
	private 丝丝丈丟丄丒丅丑丛 mZoomEasing; //Field offset: 0x244
	private Vector2 上一东丅丌丂丆万上; //Field offset: 0x248
	private bool 三三丙丆丑丐丞东丏; //Field offset: 0x250
	protected Vector3 七丈万丆丆一丌专且; //Field offset: 0x254
	private int 丏且专一三丒下丐世; //Field offset: 0x260
	[SerializeField]
	private Vector3 mArrScale; //Field offset: 0x264
	private Camera 三与丈丅丝丏丝东丁; //Field offset: 0x270
	private bool 丗丒丐丌上业一七丛; //Field offset: 0x278
	private Transform 七专世且丙丏上丐且; //Field offset: 0x280
	private LineRenderer 丝不丌丘万丐丗东丛; //Field offset: 0x288
	[SerializeField]
	protected Vector2 mMapScaleSize; //Field offset: 0x290
	protected bool 丐且丐七不下丈七且; //Field offset: 0x298
	protected Vector3 丆丏七业丛丝与丂与; //Field offset: 0x29C
	private Vector3 与丕下丐丙丟丄七与; //Field offset: 0x2A8
	protected Vector2 丞与万丁丏七丗丘且; //Field offset: 0x2B4
	private GameObject 丐万万丟七不丐丕不; //Field offset: 0x2C0
	private Mesh 下七与丆丐丈丁一丅; //Field offset: 0x2C8
	private Material 不丌丆一万丐丈东丞; //Field offset: 0x2D0
	private int 七丁丞业业丌丁丏丗; //Field offset: 0x2D8
	private int 丙丅丛丞丌丘丒丅上; //Field offset: 0x2DC
	private Color 业专且上丗丅丈丘丕; //Field offset: 0x2E0
	private float 七世世丑丅专丙世丒; //Field offset: 0x2F0
	private Vector3 丙丁不世丁丞丕一丑; //Field offset: 0x2F4
	private Vector3 业世上且与专丁下上; //Field offset: 0x300
	private Vector2 世七丟丗丐上丁丗丌; //Field offset: 0x30C
	protected Vector2 万丑七且丗丟丝丑三; //Field offset: 0x314
	protected Transform 与丂万丌丟丄下七东; //Field offset: 0x320
	private Animation 丅专丂七丆上丐万丁; //Field offset: 0x328
	private bool 丒丐七丅下一三且专; //Field offset: 0x330
	private bool 丛丑丝专丒丒三丂丂; //Field offset: 0x331

	public virtual Color 七丄丆东丁丏丅丙丙
	{
		 get { } //Length: 14
		 set { } //Length: 78
	}

	public int 三世且上世丌丂丏万
	{
		 get { } //Length: 73
		 set { } //Length: 86
	}

	public virtual bool 下丂上丐丕丆丆丁丗
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public float 下丐上丌丁丈世不丂
	{
		 get { } //Length: 6
		 set { } //Length: 35
	}

	public bool 不丝东丝丛世丝丑丘
	{
		 get { } //Length: 20
	}

	public Transform 与上丏与下丛不东下
	{
		 get { } //Length: 136
	}

	public bool 与下一丟丌下丂丆业
	{
		 get { } //Length: 185
	}

	public bool 丏专世与世丅丝丏丞
	{
		 get { } //Length: 111
	}

	public virtual Vector2 丐业丑丞专与上丌三
	{
		 get { } //Length: 123
	}

	public Transform 丐丛东上丌七东不丌
	{
		 get { } //Length: 192
	}

	public 丝丝丈丟丄丒丅丑丛 专世丟丆下且丕丌且
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public virtual Renderer 专丟丅与丆丈丄且专
	{
		 get { } //Length: 286
		 set { } //Length: 19
	}

	public virtual Material 丗一丗世丟三丟丘业
	{
		 get { } //Length: 140
		 set { } //Length: 57
	}

	protected virtual Vector3 丕丐七与三东业业丄
	{
		 get { } //Length: 59
	}

	public virtual Transform 丙专一丑且丞丈丟丑
	{
		 get { } //Length: 318
	}

	public virtual Vector3 业世万丂丛上与东丙
	{
		 get { } //Length: 108
	}

	public virtual Vector2 东不东世且丞东不丝
	{
		 get { } //Length: 73
		 set { } //Length: 96
	}

	public float 丟七与丏且丐上七世
	{
		 get { } //Length: 6
		 set { } //Length: 16
	}

	protected bool 丟丛不且丛上丟三丏
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	protected UIMapBase() { }

	protected virtual void Awake() { }

	public void ComputeWorldTransform() { }

	public virtual Vector3 get_arrowScale() { }

	public Transform get_cachedTransform() { }

	public int get_depth() { }

	public Transform get_iconRoot() { }

	public bool get_isMouseOut() { }

	[CompilerGenerated]
	public virtual bool get_isMouseOver() { }

	public bool get_isPanning() { }

	public bool get_isVisible() { }

	public virtual Color get_mapColor() { }

	public virtual Vector2 get_mapHalfScale() { }

	public virtual Vector2 get_mapScale() { }

	public virtual Material get_material() { }

	public virtual Renderer get_planeRenderer() { }

	public virtual Transform get_rendererTransform() { }

	public float get_scaleOnMoving() { }

	public float get_zoom() { }

	public 丝丝丈丟丄丒丅丑丛 get_zoomEasing() { }

	public Vector3 GetDirection(Vector3 丘丘丒下且七下丄丁) { }

	public Vector2 GetDirection(Vector2 丘丘丒下且七下丄丁) { }

	public virtual UIMapIconBase GetEntry(NJGMapItem 丅世世丅与下丕丞丙) { }

	public virtual void Hide() { }

	public Vector3 MapToWorld(Vector2 一一丛与丝丝丅丞丏) { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void ResetPanning() { }

	public void set_depth(int 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public virtual void set_isMouseOver(bool 丁丗世下七丒丑丏丒) { }

	public virtual void set_mapColor(Color 丁丗世下七丒丑丏丒) { }

	public virtual void set_mapScale(Vector2 丁丗世下七丒丑丏丒) { }

	public virtual void set_material(Material 丁丗世下七丒丑丏丒) { }

	public virtual void set_planeRenderer(Renderer 丁丗世下七丒丑丏丒) { }

	public void set_scaleOnMoving(float 丁丗世下七丒丑丏丒) { }

	public void set_zoom(float 丁丗世下七丒丑丏丒) { }

	public void set_zoomEasing(丝丝丈丟丄丒丅丑丛 丁丗世下七丒丑丏丒) { }

	public virtual void Show() { }

	protected virtual void Start() { }

	public void Toggle() { }

	protected virtual void Update() { }

	public void UpdateScrollPosition(bool 世丗下与丞丐丆下万 = false) { }

	public void WorldScrollPosition() { }

	public Vector2 WorldToMap(Vector3 丕丟丌丑一丄丕东丙) { }

	public void ZoomIn(float 上与与丒且七丕七丒) { }

	public void ZoomOut(float 上与与丒且七丕七丒) { }

	private void 一一丝丈七丌世东丒() { }

	protected virtual bool 一丈丘一丛丆且下丄() { }

	protected virtual void 丂丒业且丛不丈丁东(Vector2 丞且丒丅丐东丞丌丌) { }

	protected virtual void 丄丏丛一丅丝丂丙丏() { }

	protected virtual void 丆丑丗丏三丗丅丝七() { }

	protected virtual void 万七丏丑丏丈不丐丒(UIMapIconBase 世业丅一七丝上丗丂) { }

	protected virtual Transform 丈万世丐丛七万下丞() { }

	protected virtual void 丈下不丁丘丅丁丏丟() { }

	protected virtual Vector3 与且丛丌丗下东且与() { }

	protected virtual void 丏丏丙三丐不丑丞丈() { }

	protected virtual void 丏丒世丏万丑丐世丕() { }

	protected virtual void 丐丌世与丟丞丑世三() { }

	private void 丒丙丄专业丗一丛丈(Vector3 丝丁万丒七丄丈七丙) { }

	[IteratorStateMachine(typeof(丅丛丐丝三丑丟上上))]
	private IEnumerator 专丒丕与万业丏丄丄() { }

	protected virtual void 丗丕不世丙丙丛丗不() { }

	protected bool 丗丛七世东丅丅不丒(Vector2 一一丛与丝丝丅丞丏) { }

	private void 世丆东丑丏且丗丁专(float 下丐上丌丁丈世不丂) { }

	protected void 丙三丆万丟丆下丌丘(bool 丁丗世下七丒丑丏丒) { }

	protected void 业一业丟丁世丕丗丈() { }

	protected virtual void 业丒下丛丈七丌上丘(NJGMapItem 丂一丈七丈丂且丂丑) { }

	protected bool 丛一丟丁丑三一丆丌() { }

	private void 东且丈且丟丒与世与() { }

	private void 丝丆丑一丛下丗丙丟() { }

	protected virtual void 丝丌一丈七一丙不东() { }

	protected virtual void 丝不丄不丑上丏专丙(UIMapIconBase 丕丝丅丝丗丟下丕丆) { }

}
