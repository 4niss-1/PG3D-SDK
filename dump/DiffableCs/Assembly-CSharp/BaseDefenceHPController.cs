//Type is in global namespace

public class BaseDefenceHPController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 万丛丕丟万丘专七业
	{
		public int health; //Field offset: 0x10

		public 万丛丕丟万丘专七业() { }

		internal void 丟一丛丙丘丂丟东与(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 业丂不丟丆丝万与丄 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseDefenceHPController <>4__this; //Field offset: 0x20
		public float rawValue; //Field offset: 0x28
		public float delta; //Field offset: 0x2C
		public float startProg; //Field offset: 0x30
		public float endProg; //Field offset: 0x34
		private HPSegment <seg>5__2; //Field offset: 0x38
		private float <elapsed>5__3; //Field offset: 0x40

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
		public 业丂不丟丆丝万与丄(int <>1__state) { }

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
	private sealed class 业丛且丘丝丞丌专丑 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int health; //Field offset: 0x20
		public 与丘丕丂丙不丒丆上 buildType; //Field offset: 0x24
		public BaseDefenceHPController <>4__this; //Field offset: 0x28
		private SimpleTweenePlayer <tweener>5__2; //Field offset: 0x30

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
		public 业丛且丘丝丞丌专丑(int <>1__state) { }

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

	[Header("Health Settings")]
	[Header("Animation Settings")]
	[SerializeField]
	private float _timeDelay; //Field offset: 0x20
	[SerializeField]
	private float _timeAnimation; //Field offset: 0x24
	[Header("UI Structure")]
	[SerializeField]
	private int _maxWidth; //Field offset: 0x28
	[SerializeField]
	public HPSegment[] _segments; //Field offset: 0x30
	[Header("Custom Layout")]
	[SerializeField]
	private WidgetLayout _layoutComponent; //Field offset: 0x38
	[Header("Notif Tweeners")]
	[SerializeField]
	private SimpleTweenePlayer defenceTweener; //Field offset: 0x40
	[SerializeField]
	private SimpleTweenePlayer turretTweener; //Field offset: 0x48
	[SerializeField]
	private List<UILabel> tweenerLabels; //Field offset: 0x50
	[SerializeField]
	private float _tweenerHideTimeDelay; //Field offset: 0x58
	public GameObject redMark; //Field offset: 0x60
	private Coroutine 丏丗丟上世东丆万世; //Field offset: 0x68
	private float 丏丑不丟丗与且丆七; //Field offset: 0x70
	private float 上丌下丙丑丙丛丏丌; //Field offset: 0x74

	public bool 丁丒丑丄业七丅丅丝
	{
		 get { } //Length: 59
	}

	public float 丆丂丂三丗下丂丏下
	{
		 get { } //Length: 52
	}

	public BaseDefenceHPController() { }

	private void Awake() { }

	public void DoLayout() { }

	public bool get_IsActive() { }

	public float get_MaxHealth() { }

	public int GetTargetIndex(与丘丕丂丙不丒丆上 三丂专丝万丘丌上丛) { }

	private void OnValidate() { }

	public void RefreshAllWidgets() { }

	public void SetImmediateProgressBarUpdate(bool 专丝万丏丏上上丑世) { }

	public void SetMaxHealth(与丘丕丂丙不丒丆上 三丂专丝万丘丌上丛, int 丆三丐专丅丟丅丙一) { }

	public void UpdateHealth(与丘丕丂丙不丒丆上 三丂专丝万丘丌上丛, float 丄丌下不丛三万世且) { }

	[IteratorStateMachine(typeof(业丛且丘丝丞丌专丑))]
	private IEnumerator 丁一丗丒丁丕专业专(与丘丕丂丙不丒丆上 三丂专丝万丘丌上丛, int 丗专丏丟且且丁一世) { }

	[IteratorStateMachine(typeof(业丂不丟丆丝万与丄))]
	private IEnumerator 丅世七一丄丂七七万(int 且丞丅丛与丟且丆且, float 丄与丗丈丆下丗丟丙, float 丂万丗丄丏丝丈一丁, float 丝丛丑七丝丁丌三世, float 丈丁丙丞丛世与丂丄) { }

	private bool 丞丈丘丕丕丄丞丕丕() { }

}
