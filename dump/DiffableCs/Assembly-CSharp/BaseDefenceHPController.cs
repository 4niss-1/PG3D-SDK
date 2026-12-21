//Type is in global namespace

public class BaseDefenceHPController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 上丒丗业且丅业七丈 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 上丒丗业且丅业七丈(int <>1__state) { }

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
	private sealed class 不丂上丄丂下丈丕丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int health; //Field offset: 0x20
		public 丄丄丅丑专丕万丂一 buildType; //Field offset: 0x24
		public BaseDefenceHPController <>4__this; //Field offset: 0x28
		private SimpleTweenePlayer <tweener>5__2; //Field offset: 0x30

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
		public 不丂上丄丂下丈丕丑(int <>1__state) { }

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
	private sealed class 与万上且丆丒丕丌丄
	{
		public int health; //Field offset: 0x10

		public 与万上且丆丒丕丌丄() { }

		internal void 丙丝丌且丌七丙丈东(UILabel x) { }

	}

	[Header("Animation Settings")]
	[Header("Health Settings")]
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
	private Coroutine 丝一丙三丏丕丌专丏; //Field offset: 0x68
	private float 七丝丐与且丕专不不; //Field offset: 0x70
	private float 丟且丒丄丈丝丝丈且; //Field offset: 0x74

	public bool 丁丏七世丑丝一丕七
	{
		 get { } //Length: 59
	}

	public float 丐三丄丛丏丝丏丐丟
	{
		 get { } //Length: 52
	}

	public BaseDefenceHPController() { }

	private void Awake() { }

	public void DoLayout() { }

	public bool get_IsActive() { }

	public float get_MaxHealth() { }

	public int GetTargetIndex(丄丄丅丑专丕万丂一 丈与丄丂业丅丞不一) { }

	private void OnValidate() { }

	public void RefreshAllWidgets() { }

	public void SetImmediateProgressBarUpdate(bool 丐丛东东丗丁丟上东) { }

	public void SetMaxHealth(丄丄丅丑专丕万丂一 丈与丄丂业丅丞不一, int 业丘七业专丝东丕丏) { }

	public void UpdateHealth(丄丄丅丑专丕万丂一 丈与丄丂业丅丞不一, float 且一丌与一丈丙且丟) { }

	private bool 不丌丐丆丈世且世与() { }

	[IteratorStateMachine(typeof(上丒丗业且丅业七丈))]
	private IEnumerator 世专丟与世丙丂丄丒(int 丈丘丅七上丒世上丆, float 业丄丗与丈东七业丒, float 丒丐丕丘丞丁丐丕不, float 世丙丅丙业丛七丆上, float 丛一丅丘且丏下丂丁) { }

	[IteratorStateMachine(typeof(不丂上丄丂下丈丕丑))]
	private IEnumerator 东七且业上丕丕丅丞(丄丄丅丑专丕万丂一 丈与丄丂业丅丞不一, int 丁丝专东丗一丈七三) { }

}
