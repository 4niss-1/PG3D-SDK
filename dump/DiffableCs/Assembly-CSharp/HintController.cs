//Type is in global namespace

internal sealed class HintController : MonoBehaviour
{
	public class HintItem
	{
		public string name; //Field offset: 0x10
		public GameObject target; //Field offset: 0x18
		public string hintText; //Field offset: 0x20
		public Vector3 relativeHintPosition; //Field offset: 0x28
		public Vector3 relativeLabelPosition; //Field offset: 0x34
		public 专丛丌丈七丙三丁一 showReason; //Field offset: 0x40
		public 专丈上丏丅丟丁丂下 hideReason; //Field offset: 0x44
		public UIButton[] buttonsToBlock; //Field offset: 0x48
		public GameObject[] objectsToHide; //Field offset: 0x50
		[HideInInspector]
		public bool[] buttonsState; //Field offset: 0x58
		[HideInInspector]
		public bool[] objActiveState; //Field offset: 0x60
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
		public 丞丄丝丈丒丆不万丙 labelPivot; //Field offset: 0xA4
		[HideInInspector]
		public string defaultSpriteName; //Field offset: 0xA8
		public bool enableColliders; //Field offset: 0xB0
		public GameObject collidersObj; //Field offset: 0xB8
		public 一丗丈丁丑丙丏丂世 trainingStage; //Field offset: 0xC0

		public HintItem() { }

	}

	[CompilerGenerated]
	private sealed class 一丗丏丙丗万丐业丁 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public HintController <>4__this; //Field offset: 0x30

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
		public 一丗丏丙丗万丐业丁(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丆丑丐丘丌丕丐三丝 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public HintController <>4__this; //Field offset: 0x30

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
		public 丆丑丐丘丌丕丐三丝(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum 下丗丟上下丛万世不
	{
		onStart = 0,
		onEnable = 1,
	}

	public enum 专丈上丏丅丟丁丂下
	{
		None = 0,
		ButtonClick = 1,
	}

	public enum 专丛丌丈七丙三丁一
	{
		New = 0,
		PlayerDay = 1,
		PlayerSession = 2,
		level = 3,
		TrainingStage = 4,
		OpenByScript = 5,
	}

	private static readonly List<HintController> 丅丕万丈丌万丁丁三; //Field offset: 0x0
	internal static bool 丆丆上业丒丂丘丗丗; //Field offset: 0x8
	public 下丗丟上下丛万世不 typeRegister; //Field offset: 0x20
	public HintObject hintObject; //Field offset: 0x28
	public HintItem[] hints; //Field offset: 0x30
	private readonly List<HintItem> 丐丌丞丐丌丌丆下丈; //Field offset: 0x38
	private EventDelegate 丘七丕且不不丕丑丑; //Field offset: 0x40
	private HintItem 丏上不下丐丘丄丘专; //Field offset: 0x48

	internal static HintController 丆丐丗丘与丒丟丛万
	{
		 get { } //Length: 177
	}

	internal static bool 丆丑七下丄丒下丈丘
	{
		 get { } //Length: 195
	}

	private static HintController() { }

	public HintController() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ShowNext() { }

	[IteratorStateMachine(typeof(丆丑丐丘丌丕丐三丝))]
	public IEnumerable ShowNextD(float 东丄三丑丁丁丌丏丙) { }

	private void Start() { }

	public void StartShow() { }

	private bool 七不丛丞丐丅丆七东(HintItem 上专丅世丙丛不丗丗) { }

	internal void 丄丝万丄丟丗三丟丑() { }

	internal static bool 不专东丄丝丗丕专业() { }

	internal static HintController 且三上东一与上丝丂() { }

	private void 且且丏丝丕七七丈丟() { }

	internal void 丕丙丐丑三丙且丅丗() { }

	internal void 丘七丐万丁丌丗丄业(string 丐丆不丞丕东丂不一, float 丐业丁丞不丕且与七 = 0) { }

	[IteratorStateMachine(typeof(一丗丏丙丗万丐业丁))]
	private IEnumerable 东上万丂七丙一丑丗(float 东丄三丑丁丁丌丏丙) { }

	internal void 丞三东丆不丟世万丐(string 丐丆不丞丕东丂不一) { }

}
