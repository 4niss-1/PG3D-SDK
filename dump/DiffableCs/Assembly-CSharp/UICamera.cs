//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Event System (UICamera)")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class UICamera : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static 丕一丕丁丑丟丞丞丒<丞丟丌丑丂丐七与丞> <>9__164_0; //Field offset: 0x8
		public static 丕一丕丁丑丟丞丞丒<丞丟丌丑丂丐七与丞> <>9__164_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int 丐专专丐与业丁丑丝(丞丟丌丑丂丐七与丞 r1, 丞丟丌丑丂丐七与丞 r2) { }

		internal int 丞上丗专东丕丞东东(丞丟丌丑丂丐七与丞 r1, 丞丟丌丑丂丐七与丞 r2) { }

	}

	public delegate 一丈下丅丟丂丁世丟
	{

		public 一丈下丅丟丂丁世丟(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, Vector2 丝丛丑七丝丁丌三世, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不, Vector2 丝丛丑七丝丁丌三世) { }

	}

	public delegate 一三丙丈丐丗东丝丏
	{

		public 一三丙丈丐丗东丝丏(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, GameObject 丛且丈丕丅上下世不, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不, GameObject 丛且丈丕丅上下世不) { }

	}

	public delegate 一业丆且丅万丆上一
	{

		public 一业丆且丅万丆上一(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(string 丐丆不丞丕东丂不一, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual float EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual float Invoke(string 丐丆不丞丕东丂不一) { }

	}

	public delegate 丁丄丞与丗上与下上
	{

		public 丁丄丞与丗上与下上(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(int 丒丐丑万丝丗七丕丑, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual 万丈丘丂丘丞丂丌丈 EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual 万丈丘丂丘丞丂丌丈 Invoke(int 丒丐丑万丝丗七丕丑) { }

	}

	public delegate 丂丈丐业丞丑丑丘世
	{

		public 丂丈丐业丞丑丑丘世(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public delegate 七三七丁丌丛下丒且
	{

		public 七三七丁丌丛下丒且(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, float 丝丛丑七丝丁丌三世, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不, float 丝丛丑七丝丁丌三世) { }

	}

	public class 丆一丅丁三丅业丌丙
	{
		public KeyCode 丈丟丐与三丕丈万七; //Field offset: 0x10
		public Vector2 一一丛与丝丝丅丞丏; //Field offset: 0x14
		public Vector2 丁丙丆下东上东三丟; //Field offset: 0x1C
		public Vector2 丝丛丑七丝丁丌三世; //Field offset: 0x24
		public Vector2 丅丘丒丂世丈世下丑; //Field offset: 0x2C
		public Camera 上丄一丑丏丗业丂东; //Field offset: 0x38
		public GameObject 丞丅丛与专不一专丏; //Field offset: 0x40
		public GameObject 丐与丆丟三七专丘东; //Field offset: 0x48
		public GameObject 丅丒上丆丈丂业不丘; //Field offset: 0x50
		public GameObject 丌一东丟丙丑丄世丞; //Field offset: 0x58
		public bool 丝下不丙丅万专丕三; //Field offset: 0x60
		public float 万与丛丌丕丆丁丝上; //Field offset: 0x64
		public float 丛上丒丝丑丑东丂与; //Field offset: 0x68
		public 丆不丈丟丝且世丙丑 且丙不且丂丈万丐不; //Field offset: 0x6C
		public bool 丅与丒丈上下上丘上; //Field offset: 0x70
		public bool 丒丙丆丌丝丈丐三丈; //Field offset: 0x71
		public bool 专丙丌业丏专丂业丏; //Field offset: 0x72
		public bool 丏与丂丆上丟丝丛一; //Field offset: 0x73
		public int 丛丘与丑下三丄专丐; //Field offset: 0x74
		public float 且丛丈丗且丁丙专丏; //Field offset: 0x78
		public float 上专专业丞丙且且丐; //Field offset: 0x7C

		public float 一丌丆丆不三丗丕三
		{
			 get { } //Length: 27
		}

		public bool 丁丕专业世丗丘丐三
		{
			 get { } //Length: 326
		}

		public 丆一丅丁三丅业丌丙() { }

		public float 七丒丐万丑且一丂一() { }

		public bool 丕丟丂三丕丌丅业下() { }

	}

	public enum 丆不丈丟丝且世丙丑
	{
		None = 0,
		Always = 1,
		BasedOnDelta = 2,
	}

	public class 万丈丘丂丘丞丂丌丈
	{
		public int 丒万丒丕一丕业丝丑; //Field offset: 0x10
		public TouchPhase 丈七丑丅丑丆下丛丁; //Field offset: 0x14
		public Vector2 丘丘丒下且七下丄丁; //Field offset: 0x18
		public int 下七丛业丗七丈丕丟; //Field offset: 0x20

		public 万丈丘丂丘丞丂丌丈() { }

	}

	public delegate 丈且丈丏万与东专丟
	{

		public 丈且丈丏万与东专丟(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(Vector2 丝丛丑七丝丁丌三世, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(Vector2 丝丛丑七丝丁丌三世) { }

	}

	public delegate 丈业丟丞且丅一三丆
	{

		public 丈业丟丞且丅一三丆(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public delegate 下世丟丗东丅不且专
	{

		public 下世丟丗东丅不且专(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, bool 下上丞丐专三丁三丕, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不, bool 下上丞丐专三丁三丕) { }

	}

	public enum 丌丄上丑丅丟三丑丐
	{
		World_3D = 0,
		UI_3D = 1,
		World_2D = 2,
		UI_2D = 3,
	}

	public delegate 丌不丞丛世丐丗丐上
	{

		public 丌不丞丛世丐丗丐上(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	public delegate 丏丒三专丂东七丐上
	{

		public 丏丒三专丂东七丐上(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(KeyCode 丈丟丐与三丕丈万七, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual bool EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual bool Invoke(KeyCode 丈丟丐与三丕丈万七) { }

	}

	public enum 丐世丞一丏不三丆上
	{
		Mouse = 0,
		Touch = 1,
		Controller = 2,
	}

	public delegate 丘丝且丑万丟丗丁丙
	{

		public 丘丝且丑万丟丗丁丙(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不) { }

	}

	public delegate 丛丆七丒下不专丙丘
	{

		public 丛丆七丒下不专丙丘(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual bool EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual bool Invoke() { }

	}

	[CompilerGenerated]
	private sealed class 丝业且丙下丞上且且 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UICamera <>4__this; //Field offset: 0x20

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
		public 丝业且丙下丞上且且(int <>1__state) { }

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

	public delegate 丞一万一丄上丘丁万
	{

		public 丞一万一丄上丘丁万(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 七丙丛丕丘七且丒不, KeyCode 丈丟丐与三丕丈万七, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 七丙丛丕丘七且丒不, KeyCode 丈丟丐与三丕丈万七) { }

	}

	private struct 丞丟丌丑丂丐七与丞
	{
		public int 三世且上世丌丂丏万; //Field offset: 0x0
		public RaycastHit 丙丌丐丅专世丝丙丐; //Field offset: 0x4
		public Vector3 业上丘丏丕不下上丆; //Field offset: 0x30
		public GameObject 七丙丛丕丘七且丒不; //Field offset: 0x40

	}

	public delegate 丞丟专且世七丞丐丝
	{

		public 丞丟专且世七丞丐丝(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual int EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual int Invoke() { }

	}

	internal static HashSet<GameObject> 丄且丙丈三丞上万丂; //Field offset: 0x0
	public static 与丂一丂丄且下丂一<UICamera> list; //Field offset: 0x8
	public static 丏丒三专丂东七丐上 GetKeyDown; //Field offset: 0x10
	public static 丏丒三专丂东七丐上 GetKeyUp; //Field offset: 0x18
	public static 丏丒三专丂东七丐上 GetKey; //Field offset: 0x20
	public static 一业丆且丅万丆上一 GetAxis; //Field offset: 0x28
	public static 丛丆七丒下不专丙丘 GetAnyKeyDown; //Field offset: 0x30
	public static 丂丈丐业丞丑丑丘世 onScreenResize; //Field offset: 0x38
	public static 丌不丞丛世丐丗丐上 onCustomInput; //Field offset: 0x40
	public static bool showTooltips; //Field offset: 0x48
	private static bool 丄上丟下不丟丘下丑; //Field offset: 0x49
	private static Vector2 丞丟专业万万丗丈不; //Field offset: 0x4C
	public static Vector3 lastWorldPosition; //Field offset: 0x54
	public static RaycastHit lastHit; //Field offset: 0x60
	public static int lastHitFrame; //Field offset: 0x8C
	public static UICamera current; //Field offset: 0x90
	public static Camera currentCamera; //Field offset: 0x98
	public static 丈业丟丞且丅一三丆 onSchemeChange; //Field offset: 0xA0
	private static 丐世丞一丏不三丆上 丅丌丛丐丈丂世丂三; //Field offset: 0xA8
	public static int currentTouchID; //Field offset: 0xAC
	private static KeyCode 丂万丝七丙丏一专丞; //Field offset: 0xB0
	public static 丆一丅丁三丅业丌丙 currentTouch; //Field offset: 0xB8
	private static bool 上下不丝世丈上丒丝; //Field offset: 0xC0
	private static GameObject 下丈与上与七不专丝; //Field offset: 0xC8
	public static GameObject fallThrough; //Field offset: 0xD0
	public static 丘丝且丑万丟丗丁丙 onClick; //Field offset: 0xD8
	public static 丘丝且丑万丟丗丁丙 onDoubleClick; //Field offset: 0xE0
	public static 下世丟丗东丅不且专 onHover; //Field offset: 0xE8
	public static 下世丟丗东丅不且专 onPress; //Field offset: 0xF0
	public static 下世丟丗东丅不且专 onSelect; //Field offset: 0xF8
	public static 七三七丁丌丛下丒且 onScroll; //Field offset: 0x100
	public static 一丈下丅丟丂丁世丟 onDrag; //Field offset: 0x108
	public static 一丈下丅丟丂丁世丟 onMovedThumb; //Field offset: 0x110
	public static 丘丝且丑万丟丗丁丙 onDragStart; //Field offset: 0x118
	public static 一三丙丈丐丗东丝丏 onDragOver; //Field offset: 0x120
	public static 一三丙丈丐丗东丝丏 onDragOut; //Field offset: 0x128
	public static 丘丝且丑万丟丗丁丙 onDragEnd; //Field offset: 0x130
	public static 一三丙丈丐丗东丝丏 onDrop; //Field offset: 0x138
	public static 丞一万一丄上丘丁万 onKey; //Field offset: 0x140
	public static 丞一万一丄上丘丁万 onNavigate; //Field offset: 0x148
	public static 一丈下丅丟丂丁世丟 onPan; //Field offset: 0x150
	public static 下世丟丗东丅不且专 onTooltip; //Field offset: 0x158
	public static 丈且丈丏万与东专丟 onMouseMove; //Field offset: 0x160
	private static 丆一丅丁三丅业丌丙[] 丘丑东丘上丘丟丈东; //Field offset: 0x168
	public static 丆一丅丁三丅业丌丙 controller; //Field offset: 0x170
	public static List<丆一丅丁三丅业丌丙> activeTouches; //Field offset: 0x178
	private static List<int> 丐三丅丌世且丆丆丒; //Field offset: 0x180
	private static int 丄丈丄七且世丝丞业; //Field offset: 0x188
	private static int 专丂丕丆下丝丈丄丘; //Field offset: 0x18C
	private static GameObject 丅丟与丄丄丅丗不丄; //Field offset: 0x190
	private static float 丛下丗丐丗丆不与丐; //Field offset: 0x198
	public static bool isDragging; //Field offset: 0x19C
	private static GameObject 丞丙丝丟与丒业丆不; //Field offset: 0x1A0
	private static GameObject 丒丒丕丑丛业东丂上; //Field offset: 0x1A8
	private static GameObject 专丄一丘与丆丒丏万; //Field offset: 0x1B0
	private static 丞丟丌丑丂丐七与丞 七业丘丈上丏丁丆丏; //Field offset: 0x1B8
	private static 与丂一丂丄且下丂一<丞丟丌丑丂丐七与丞> 七丈丁七丌丑丙一丌; //Field offset: 0x200
	private static Plane 丌丞丁业万专丅万三; //Field offset: 0x208
	private static float 丏丑丒万丄丈且下专; //Field offset: 0x218
	private static int 丟下东七丈丏丛丘丛; //Field offset: 0x21C
	private static RaycastHit[] 丁丄丕丘三上业丒七; //Field offset: 0x220
	private static bool 丈丟丑三丂三与丛丕; //Field offset: 0x228
	private static bool 一丝丝丅丕东不丅丟; //Field offset: 0x229
	public static 丞丟专且世七丞丐丝 GetInputTouchCount; //Field offset: 0x230
	public static 丁丄丞与丗上与下上 GetInputTouch; //Field offset: 0x238
	private bool 七万业且万丑上专丈; //Field offset: 0x20
	public 丌丄上丑丅丟三丑丐 eventType; //Field offset: 0x24
	public bool eventsGoToColliders; //Field offset: 0x28
	public LayerMask forcedEventReceiverMask; //Field offset: 0x2C
	public LayerMask eventReceiverMask; //Field offset: 0x30
	public bool debug; //Field offset: 0x34
	public bool useMouse; //Field offset: 0x35
	public bool useTouch; //Field offset: 0x36
	public bool allowMultiTouch; //Field offset: 0x37
	public bool useKeyboard; //Field offset: 0x38
	public bool useController; //Field offset: 0x39
	public bool stickyTooltip; //Field offset: 0x3A
	private float 丈丗丄万丅丞丂丆专; //Field offset: 0x3C
	public bool longPressTooltip; //Field offset: 0x40
	public float mouseDragThreshold; //Field offset: 0x44
	public float mouseClickThreshold; //Field offset: 0x48
	public float touchDragThreshold; //Field offset: 0x4C
	public float touchClickThreshold; //Field offset: 0x50
	public float rangeDistance; //Field offset: 0x54
	public string horizontalAxisName; //Field offset: 0x58
	public string verticalAxisName; //Field offset: 0x60
	public string horizontalPanAxisName; //Field offset: 0x68
	public string verticalPanAxisName; //Field offset: 0x70
	public string scrollAxisName; //Field offset: 0x78
	public bool commandClick; //Field offset: 0x80
	public KeyCode submitKey0; //Field offset: 0x84
	public KeyCode submitKey1; //Field offset: 0x88
	public KeyCode cancelKey0; //Field offset: 0x8C
	public KeyCode cancelKey1; //Field offset: 0x90
	public bool autoHideCursor; //Field offset: 0x94
	private Camera 专丂丕丕丁专一上东; //Field offset: 0x98
	private float 世丞丁一丁丛丒丒丂; //Field offset: 0xA0

	[Obsolete("Use either 'CountInputSources()' or 'activeTouches.Count'")]
	public static int 一丏丞与丄东上上丌
	{
		 get { } //Length: 64
	}

	public static 丐世丞一丏不三丆上 丁丑丙丗丑下丁丌丆
	{
		 get { } //Length: 421
		 set { } //Length: 209
	}

	public static bool 丁丕专业世丗丘丐三
	{
		 get { } //Length: 1677
	}

	public static UICamera 七东丅丘下丟丝丏东
	{
		 get { } //Length: 196
	}

	[Obsolete("Use new OnDragStart / OnDragOver / OnDragOut / OnDragEnd events instead")]
	public bool 三丛丁不七一丕丄业
	{
		 get { } //Length: 3
	}

	public static Ray 上丂下业一丒下丛丌
	{
		 get { } //Length: 360
	}

	public static GameObject 上丑丑丑东丅丛丑丙
	{
		 get { } //Length: 476
		 set { } //Length: 2377
	}

	private bool 丌世丕丒丐丏丆丂下
	{
		 get { } //Length: 129
	}

	public static UICamera 不丕下丝丈世不丌丆
	{
		 get { } //Length: 359
	}

	public static bool 与上丐与丘与丂丈业
	{
		 get { } //Length: 297
	}

	public static GameObject 与丘不丁三专丆丙丐
	{
		 get { } //Length: 82
	}

	public static Vector2 丑丗丑东丄丟丞丝下
	{
		 get { } //Length: 422
		 set { } //Length: 102
	}

	public static GameObject 专丑丌业世丌丟丏三
	{
		 get { } //Length: 332
		 set { } //Length: 2280
	}

	public Camera 丗丛丕丁丅丞丐一业
	{
		 get { } //Length: 203
	}

	[Obsolete("Use lastEventPosition instead. It handles controller input properly.")]
	public static Vector2 丕丝丝不丐东丏丆世
	{
		 get { } //Length: 93
		 set { } //Length: 102
	}

	public static Camera 世丑三丟七丁丕丙丁
	{
		 get { } //Length: 148
	}

	public static int 世丑丒丅七丏丒且丂
	{
		 get { } //Length: 621
	}

	public static bool 丞七七丄业丂丟丝不
	{
		 get { } //Length: 97
		 set { } //Length: 84
	}

	public static KeyCode 丞丏丄丘与丄丟东丘
	{
		 get { } //Length: 81
		 set { } //Length: 658
	}

	[Obsolete("Use delegates instead such as UICamera.onClick, UICamera.onHover, etc.")]
	public static GameObject 丞丝丂丟丐丞三一丂
	{
		 get { } //Length: 82
		 set { } //Length: 116
	}

	public static GameObject 丞丝丘专丞丞丒丕万
	{
		 get { } //Length: 1234
		 set { } //Length: 588
	}

	private static UICamera() { }

	public UICamera() { }

	private void Awake() { }

	public static int CountInputSources() { }

	public static UICamera FindCameraForLayer(int 业丘丁且丝不丂上丟) { }

	public void GamepadClickProcess() { }

	public Camera get_cachedCamera() { }

	public static GameObject get_controllerNavigationObject() { }

	public static KeyCode get_currentKey() { }

	public static Ray get_currentRay() { }

	public static 丐世丞一丏不三丆上 get_currentScheme() { }

	public static bool get_disableController() { }

	public static int get_dragCount() { }

	public static UICamera get_eventHandler() { }

	public static UICamera get_first() { }

	public static GameObject get_genericEventHandler() { }

	public static GameObject get_hoveredObject() { }

	public static bool get_inputHasFocus() { }

	public static bool get_isOverUI() { }

	public static Vector2 get_lastEventPosition() { }

	public static Vector2 get_lastTouchPosition() { }

	public static Camera get_mainCamera() { }

	public static GameObject get_selectedObject() { }

	public bool get_stickyPress() { }

	public static GameObject get_tooltipObject() { }

	public static int get_touchCount() { }

	public static 丆一丅丁三丅业丌丙 GetMouse(int 丟丝丛上丑不丛丒业) { }

	public static 丆一丅丁三丅业丌丙 GetTouch(int 不丟丏丑丆丄丝丛丑, bool 东丒下不丝丌丑丙丁 = false) { }

	public static bool HideTooltip() { }

	public static bool IsHighlighted(GameObject 七丙丛丕丘七且丒不) { }

	public static bool IsPressed(GameObject 七丙丛丕丘七且丒不) { }

	private void LateUpdate() { }

	public static void Notify(GameObject 七丙丛丕丘七且丒不, string 丛丌丝丟三丘丂丏丐, object 丛且丈丕丅上下世不) { }

	private void OnApplicationPause(bool 业丏丑丐一下丐业丕) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ProcessMouse() { }

	public void ProcessOthers() { }

	public void ProcessTouch(bool 丅丒上丆丈丂业不丘, bool 丏丗丁丂万丝丂丂东) { }

	public void ProcessTouches() { }

	public static void Raycast(丆一丅丁三丅业丌丙 丒丂丏丒丘专下专丈) { }

	public static bool Raycast(Vector3 三丞业一丙东丟下丌) { }

	public static void RemoveTouch(int 不丟丏丑丆丄丝丛丑) { }

	[IteratorStateMachine(typeof(丝业且丙下丞上且且))]
	private IEnumerator ReturnAccesToScreenSize() { }

	public static void set_controllerNavigationObject(GameObject 丁丗世下七丒丑丏丒) { }

	public static void set_currentKey(KeyCode 丁丗世下七丒丑丏丒) { }

	public static void set_currentScheme(丐世丞一丏不三丆上 丁丗世下七丒丑丏丒) { }

	public static void set_disableController(bool 丁丗世下七丒丑丏丒) { }

	public static void set_genericEventHandler(GameObject 丁丗世下七丒丑丏丒) { }

	public static void set_hoveredObject(GameObject 丁丗世下七丒丑丏丒) { }

	public static void set_lastEventPosition(Vector2 丁丗世下七丒丑丏丒) { }

	public static void set_lastTouchPosition(Vector2 丁丗世下七丒丑丏丒) { }

	public static void set_selectedObject(GameObject 丁丗世下七丒丑丏丒) { }

	public static bool ShowTooltip(GameObject 七丙丛丕丘七且丒不) { }

	private void Start() { }

	private void Update() { }

	private static Rigidbody2D 一丅丄丏丝丞丒丗上(Transform 丞世丂丛不下世丄丂) { }

	private void 丅丑丕下万丈丅丆不(bool 丅丒上丆丈丂业不丘, float 丆丟丕且丙上丝业世, float 与丘且丈东丑丅丕万) { }

	private void 三丗世上丁万丄丆且() { }

	private bool 三丞万丐丄丘世丏丈() { }

	private static Rigidbody 与且丕丞三万上丛丌(Transform 丞世丂丛不下世丄丂) { }

	private static int 专七一万专丕且丅丏(KeyCode 万万业三世丆丐下三, KeyCode 丐丏丗丙丏丟七丘业) { }

	private static int 专七一万专丕且丅丏(KeyCode 丛万丆丂丞七业丈下, KeyCode 丐业东丕业丁与与丘, KeyCode 丗业丛东丗世下三丌, KeyCode 与不丂七丅专不丌丂) { }

	private static int 专七一万专丕且丅丏(string 丝与丁丝丑丘七专丗) { }

	private static bool 丗丛七世东丅丅不丒(Vector3 丄下丄下东丏丅丈世, GameObject 七丙丛丕丘七且丒不) { }

	private static bool 丗丛七世东丅丅不丒(ref 丞丟丌丑丂丐七与丞 丒与丂下与专丄丕丕) { }

	private static int 丕一丕丁丑丟丞丞丒(UICamera 东丞丗下不丒丘丏不, UICamera 一万丏东丆丁七丂丑) { }

	private void 丘与丒丛丏丆丆且世(bool 丑世专丕丌且东一三, float 与丘且丈东丑丅丕万) { }

	private bool 丞丞丂丕丒丑业丆专(GameObject 七丙丛丕丘七且丒不) { }

}
