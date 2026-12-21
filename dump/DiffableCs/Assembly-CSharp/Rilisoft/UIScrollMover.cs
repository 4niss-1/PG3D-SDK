namespace Rilisoft;

[RequireComponent(typeof(UIScrollView))]
public sealed class UIScrollMover : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Transform> <>9__13_0; //Field offset: 0x8
		public static Func<Transform, Single> <>9__14_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Transform 丌七世丞且东丈丕丞(GameObject o) { }

		internal float 专丞丕丕丘不丕丑丅(Transform i) { }

	}

	[CompilerGenerated]
	private sealed class 丂万三上丞丈丙与丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIScrollMover <>4__this; //Field offset: 0x20
		public float offset; //Field offset: 0x28
		public float moveSpeed; //Field offset: 0x2C
		public Action onMoveEnded; //Field offset: 0x30
		public bool isHorizontal; //Field offset: 0x38
		public bool detectEmptySides; //Field offset: 0x39
		private Transform <panelTransform>5__2; //Field offset: 0x40
		private float <left>5__3; //Field offset: 0x48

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
		public 丂万三上丞丈丙与丅(int <>1__state) { }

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

	[SerializeField]
	private GameObject _itemsContainer; //Field offset: 0x20
	private bool 丆丈七上东丒丕丐一; //Field offset: 0x28
	private UIScrollView 不丄丅一丆万不专不; //Field offset: 0x30
	public bool DetectEmptySides; //Field offset: 0x38
	public bool InstantMoving; //Field offset: 0x39
	public float MoveSpeed; //Field offset: 0x3C

	public bool 一下业三且丁丐丛丅
	{
		 get { } //Length: 5
	}

	private GameObject 东丟丕丏丗丌丗世丞
	{
		private get { } //Length: 239
	}

	public UIScrollMover() { }

	private void Awake() { }

	public bool get_IsMoving() { }

	public void MoveTo(int 丞世丝七七丈丑丏丙, Action 七专丘丈世东丑丌丒 = null) { }

	private void OnDisable() { }

	private void Start() { }

	[IteratorStateMachine(typeof(丂万三上丞丈丙与丅))]
	private IEnumerator 丂丝丏丅丙丞与丘七(float 丅丑丌专丙专丞下丈, bool 丙丛丕丐丑丄丘世一, bool 一丁丅丘东一丝丗丌, float 丘丝下上七与丈丝七, Action 七专丘丈世东丑丌丒) { }

	private IEnumerable<Transform> 七丝丟丆丙下三丞丑() { }

	private GameObject 丅丄丈丝三丗丑且丘() { }

	[CompilerGenerated]
	private void 丆丙丅专丞丆不东世(UIGrid 丏下丕丙丗丐丘丕三) { }

	private void 丝丅与丁与丛世东丈() { }

}
