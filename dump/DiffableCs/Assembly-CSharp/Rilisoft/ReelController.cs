namespace Rilisoft;

public class ReelController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 专丌丘七与丒丆下丌 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 专丌丘七与丒丆下丌(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丙丛丝丙丑丐丕丁三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ReelController <>4__this; //Field offset: 0x20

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
		public 丙丛丝丙丑丐丕丁三(int <>1__state) { }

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

	private Vector4 三丁丛丌东丛且丈丐; //Field offset: 0x20
	private Action<Transform, Int32> 且丐且世且丝三丁丘; //Field offset: 0x30
	private int 丘丞业丞上丆丒万东; //Field offset: 0x38
	private int 且专丗下丆丁业业一; //Field offset: 0x3C
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x40
	private Coroutine 上丆丟七丒丆丒与不; //Field offset: 0x48
	[SerializeField]
	protected AudioClip _spinClip; //Field offset: 0x50
	private Coroutine 丂一丆丆丐丒万下丅; //Field offset: 0x58
	private Func<Transform, Boolean> 丘丂东丞丈三丘丅丆; //Field offset: 0x60
	[SerializeField]
	private AnimationCurve _stopCurve; //Field offset: 0x68
	[SerializeField]
	private float _time; //Field offset: 0x70
	protected bool 世七世丏丁丞丌丟丌; //Field offset: 0x74
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x78
	private bool 七丞丆丑万丗丄丐不; //Field offset: 0x80
	[SerializeField]
	private float spinClipPlayDelay; //Field offset: 0x84
	[CompilerGenerated]
	private bool <一丑世丛丘丑丙丗业>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private float <丕丁丆世丘丗丄丕丟>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private Action<Int32> 丛上丝一且上不业丅; //Field offset: 0x90

	public event Action<Int32> 丛上丝一且上不业丅
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public private float 丂三丗且丅七丂丕不
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private bool 丗三丏万丒丞丑丟七
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public ReelController() { }

	[CompilerGenerated]
	public void add_OnFakeSpin(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public float get_ScrollMoveTime() { }

	[CompilerGenerated]
	public bool get_ToCenterMoving() { }

	[CompilerGenerated]
	public void remove_OnFakeSpin(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	public void Spin(int 与且丄丁下丂丒丕万, int 与丒丟丅一上世下丙, Action<Transform, Int32> 丞七世丄专丒丏丁丘, Func<Transform, Boolean> 丞丘丂丛专业不丌丘) { }

	[IteratorStateMachine(typeof(专丌丘七与丒丆下丌))]
	private IEnumerator 丁丂七且专丁上丕三(GameObject 丅丆丏丄七丂丑世七, Vector3 三丘业东丛丗上丏丏, float 业丙丕丒丈东万丙丘) { }

	[CompilerGenerated]
	private void 七丁与丄丛丛东丝业(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丅丗七上丌丑丛世丛(bool 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(丙丛丝丙丑丐丕丁三))]
	private IEnumerator 不丏七丒七丅丞三且() { }

	private void 丑世与丒丞丗丕不三(int 与且丄丁下丂丒丕万) { }

	private void 业丞专丌丛上丏上丗(Transform 丗丛与丝丂丟业上丗, bool 丆丂专丈丂丗丗丘丂) { }

}
