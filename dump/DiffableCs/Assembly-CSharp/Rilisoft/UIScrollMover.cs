namespace Rilisoft;

[RequireComponent(typeof(UIScrollView))]
public sealed class UIScrollMover : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Transform> <>9__13_0; //Field offset: 0x8
		public static Func<Transform, float> <>9__14_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Transform 丅不丁丟丏且丅丈丝(GameObject o) { }

		internal float 与丙丘东上丏丗丏丄(Transform i) { }

	}

	[CompilerGenerated]
	private sealed class 丛丙丕专丌丂丞丟专 : IEnumerator<object>, IEnumerator, IDisposable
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
		public 丛丙丕专丌丂丞丟专(int <>1__state) { }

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

	[SerializeField]
	private GameObject _itemsContainer; //Field offset: 0x20
	private bool 丟专与上丏不一丅万; //Field offset: 0x28
	private UIScrollView 丆万丞丟万丂丐丞万; //Field offset: 0x30
	public bool DetectEmptySides; //Field offset: 0x38
	public bool InstantMoving; //Field offset: 0x39
	public float MoveSpeed; //Field offset: 0x3C

	private GameObject 丑专且万且丞东丛丏
	{
		 get { } //Length: 239
	}

	public bool 丕丘万丌七丛丞丈下
	{
		 get { } //Length: 5
	}

	public UIScrollMover() { }

	private void Awake() { }

	public bool get_IsMoving() { }

	public void MoveTo(int 丙丗丐丒三丁丄一三, Action 丄丙一七丄丒丐专丂 = null) { }

	private void OnDisable() { }

	private void Start() { }

	[IteratorStateMachine(typeof(丛丙丕专丌丂丞丟专))]
	private IEnumerator 丈东丏丕七专七万丕(float 丄丛丙丐丁与丙专万, bool 丙丗七业上丝丌丞七, bool 丌丑丏丞丂丟丂丗丙, float 丒与丟七不丁丌上丞, Action 丄丙一七丄丒丐专丂) { }

	[CompilerGenerated]
	private void 下丗丆丛丛世丅下且(UIGrid 丈丁丄丞下丌专丁且) { }

	private IEnumerable<Transform> 业丂且七丛丐丌丙且() { }

	private void 丛万下且丂丑专丘丅() { }

	private GameObject 丝丈上丗专丏丐丂与() { }

}
