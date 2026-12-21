//Type is in global namespace

internal sealed class HintController : MonoBehaviour
{
	internal class HintItem
	{
		public string name; //Field offset: 0x10
		public GameObject target; //Field offset: 0x18
		public string hintText; //Field offset: 0x20
		public Vector3 relativeHintPosition; //Field offset: 0x28
		public Vector3 relativeLabelPosition; //Field offset: 0x34
		public 丛丂丆且丆七丙丛丞 showReason; //Field offset: 0x40
		public 丆丟一丆丄丂专丕丌 hideReason; //Field offset: 0x44
		public UIButton[] buttonsToBlock; //Field offset: 0x48
		public GameObject[] objectsToHide; //Field offset: 0x50
		[HideInInspector]
		public Boolean[] buttonsState; //Field offset: 0x58
		[HideInInspector]
		public Boolean[] objActiveState; //Field offset: 0x60
		[HideInInspector]
		public UIButton targetButton; //Field offset: 0x68
		[HideInInspector]
		public UISprite targetSprite; //Field offset: 0x70
		[HideInInspector]
		public UISprite[] targetSprites; //Field offset: 0x78
		public float timeout; //Field offset: 0x80
		public bool indicateTarget; //Field offset: 0x84
		public bool manualRotateArrow; //Field offset: 0x85
		public bool scaleTween; //Field offset: 0x86
		public bool showLabelByCode; //Field offset: 0x87
		public Vector3 manualArrowRotation; //Field offset: 0x88
		public string indicatedSpriteName; //Field offset: 0x98
		public bool manualLabelPivot; //Field offset: 0xA0
		public 丗与丙丏且丌丛丛丅 labelPivot; //Field offset: 0xA4
		[HideInInspector]
		public string defaultSpriteName; //Field offset: 0xA8
		public bool enableColliders; //Field offset: 0xB0
		public GameObject collidersObj; //Field offset: 0xB8
		public 丙丌丞下丗上七丞丈 trainingStage; //Field offset: 0xC0

		public HintItem() { }

	}

	internal enum 丅与丕三专丐业万丑 : int
	{
		onStart = 0,
		onEnable = 1,
	}

	[CompilerGenerated]
	private sealed class 丅丘丞丒丘丝丅七丆 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public HintController <>4__this; //Field offset: 0x30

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
		public 丅丘丞丒丘丝丅七丆(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal enum 丆丟一丆丄丂专丕丌 : int
	{
		None = 0,
		ButtonClick = 1,
	}

	[CompilerGenerated]
	private sealed class 上七丆三不丙丟丛专 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public HintController <>4__this; //Field offset: 0x30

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
		public 上七丆三不丙丟丛专(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal enum 丛丂丆且丆七丙丛丞 : int
	{
		New = 0,
		PlayerDay = 1,
		PlayerSession = 2,
		level = 3,
		TrainingStage = 4,
		OpenByScript = 5,
	}

	private static readonly List<HintController> 丌丑丑万丕丅且丌丆; //Field offset: 0x0
	internal static bool 万且且七丂丘东丟丟; //Field offset: 0x8
	public 丅与丕三专丐业万丑 typeRegister; //Field offset: 0x20
	public HintObject hintObject; //Field offset: 0x28
	public HintItem[] hints; //Field offset: 0x30
	private readonly List<HintItem> 与丄丟丆丄丈丒丅专; //Field offset: 0x38
	private EventDelegate 世且丑不下丟丙丁丆; //Field offset: 0x40
	private HintItem 丘专七丟丒丁丂七丑; //Field offset: 0x48

	internal static bool 一七丄丗丝三丙丘丂
	{
		internal get { } //Length: 195
	}

	internal static HintController 三丄丌丛丏丅与丗丏
	{
		internal get { } //Length: 177
	}

	private static HintController() { }

	public HintController() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ShowNext() { }

	[IteratorStateMachine(typeof(上七丆三不丙丟丛专))]
	public IEnumerable ShowNextD(float 世专丏丘丌下业与丄) { }

	private void Start() { }

	public void StartShow() { }

	internal static HintController 一世丝东丒与丗且丘() { }

	internal static bool 丂下丂业东丁丒世万() { }

	internal void 丅丘世丐七丞丈丕丝() { }

	private void 丒丅世丛丑与丈丈丆() { }

	internal void 专丆万丕东丛丐专丈(string 丆万丘丑七专丆七且, float 丄且丙丐上丞丅且丅 = 0) { }

	[IteratorStateMachine(typeof(丅丘丞丒丘丝丅七丆))]
	private IEnumerable 丗万丆丕专下专丄丗(float 世专丏丘丌下业与丄) { }

	internal void 世丅丈丅丙与与三与(string 丆万丘丑七专丆七且) { }

	internal void 丙不下丆专丐万丄丌() { }

	private bool 丞且万丄业丌丂丄丟(HintItem 丒丑丘不与万丏丈丕) { }

}
