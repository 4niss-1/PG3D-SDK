namespace Rilisoft;

public class ReelController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丄且丄丟丘丟世丈丄 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ReelController <>4__this; //Field offset: 0x20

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
		public 丄且丄丟丘丟世丈丄(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 世丟业丂一七丅七东 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ReelController <>4__this; //Field offset: 0x20
		public GameObject obj; //Field offset: 0x28
		public Vector3 localOffset; //Field offset: 0x30
		private UIPanel <panel>5__2; //Field offset: 0x40
		private float <scrollTime>5__3; //Field offset: 0x48
		private float <timeElapsed>5__4; //Field offset: 0x4C
		private float <fakeSpinTimeElapsed>5__5; //Field offset: 0x50
		private int <fakeSpinsCounter>5__6; //Field offset: 0x54
		private Transform <panelTransform>5__7; //Field offset: 0x58
		private Vector3 <startPanelPosition>5__8; //Field offset: 0x60
		private Vector3 <endPanelPosition>5__9; //Field offset: 0x6C
		private Vector2 <startOffset>5__10; //Field offset: 0x78
		private Vector2 <endOffset>5__11; //Field offset: 0x80
		private float <acceleration>5__12; //Field offset: 0x88
		private int <prevElapsedItems>5__13; //Field offset: 0x8C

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
		public 世丟业丂一七丅七东(int <>1__state) { }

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

	private Vector4 丐不丙与丐业一与丆; //Field offset: 0x20
	private Action<Transform, int> 上与不丆丕丟丝业丗; //Field offset: 0x30
	private int 丒业丕丒且丞丝七丗; //Field offset: 0x38
	private int 丑丗丌丘丛丂丈七丘; //Field offset: 0x3C
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x40
	private Coroutine 丁丛东丗丅丟且东丂; //Field offset: 0x48
	[SerializeField]
	protected AudioClip _spinClip; //Field offset: 0x50
	private Coroutine 丕丌一专一丘丐丑丟; //Field offset: 0x58
	private Func<Transform, bool> 丙丌丂丁丅丕丐丑丟; //Field offset: 0x60
	[SerializeField]
	private AnimationCurve _stopCurve; //Field offset: 0x68
	[SerializeField]
	private float _time; //Field offset: 0x70
	protected bool 丞丆下东丐丕专丟且; //Field offset: 0x74
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x78
	private bool 丘丝丌且丘丟万三丒; //Field offset: 0x80
	[SerializeField]
	private float spinClipPlayDelay; //Field offset: 0x84
	[CompilerGenerated]
	private bool <且丄丕丕下且三下与>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private float <专丝丟丑东丆丗丞丈>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private Action<int> 丟丄丄丒东丂丞丐丕; //Field offset: 0x90

	public event Action<int> 丟丄丄丒东丂丞丐丕
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public bool 与专与专丒丂丕三不
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public float 丟三丘与丁丈万世东
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public ReelController() { }

	[CompilerGenerated]
	public void add_OnFakeSpin(Action<int> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public float get_ScrollMoveTime() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	[CompilerGenerated]
	public void remove_OnFakeSpin(Action<int> 丁丗世下七丒丑丏丒) { }

	public void Spin(int 七丒丟丄丐丛丙丂专, int 世丞丘丐三丗丏丏与, Action<Transform, int> 业东丟丙万七丒东丆, Func<Transform, bool> 丙东丂世丆东丅丐丈) { }

	[CompilerGenerated]
	private void 丈三丌一丏世且丛丘(bool 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(世丟业丂一七丅七东))]
	private IEnumerator 不丏丞丂上丑丝丈丗(GameObject 丛且丈丕丅上下世不, Vector3 丙丗丞东丕丗丅丈丞, float 丟专七且丂丛丞专丌) { }

	[IteratorStateMachine(typeof(丄且丄丟丘丟世丈丄))]
	private IEnumerator 丑丏与一不丄丁丐丙() { }

	private void 丕丘七丅丌业与丈丏(int 七丒丟丄丐丛丙丂专) { }

	[CompilerGenerated]
	private void 业丛丄丟七丘丗且上(float 丁丗世下七丒丑丏丒) { }

	private void 丝一世丒丈上丟上不(Transform 世丐不世不东万丘丈, bool 东与丁丈上下丑丄不) { }

}
