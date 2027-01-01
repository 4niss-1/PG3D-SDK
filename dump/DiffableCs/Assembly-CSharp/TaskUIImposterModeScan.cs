//Type is in global namespace

internal sealed class TaskUIImposterModeScan : TaskUIImposterModeAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UILabel> <>9__18_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 与丌丛丈丙丘丘丑七(UILabel x) { }

	}

	internal class ScanData
	{
		public List<string> values; //Field offset: 0x10

		public ScanData() { }

	}

	[CompilerGenerated]
	private sealed class 业丙丞三丞世丅上丈 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TaskUIImposterModeScan <>4__this; //Field offset: 0x20
		private float <scanStepValue>5__2; //Field offset: 0x28
		private int <currentScanStep>5__3; //Field offset: 0x2C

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
		public 业丙丞三丞世丅上丈(int <>1__state) { }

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
	private float barTime; //Field offset: 0x68
	[SerializeField]
	private List<UILabel> scanLabels; //Field offset: 0x70
	[SerializeField]
	private List<ScanData> labelsValues; //Field offset: 0x78
	[SerializeField]
	private UISprite progressBar; //Field offset: 0x80
	[SerializeField]
	private UILabel timerLabel; //Field offset: 0x88
	[SerializeField]
	private UILabel percentLabel; //Field offset: 0x90
	[SerializeField]
	private GameObject completeMessage; //Field offset: 0x98
	[SerializeField]
	private AudioClip fillingClip; //Field offset: 0xA0
	[SerializeField]
	private AudioSource audioSource; //Field offset: 0xA8
	private float 丁万丝丏丐丗丑与不; //Field offset: 0xB0
	private Coroutine 丐上丛与东三与上丟; //Field offset: 0xB8

	public TaskUIImposterModeScan() { }

	protected override void OnEnable() { }

	private void 丅七不东丑不丙丒丐() { }

	[CompilerGenerated]
	private void 下业丈东丈下丞丐丟() { }

	[IteratorStateMachine(typeof(业丙丞三丞世丅上丈))]
	private IEnumerator 世丒东上下丒丁丐且() { }

	protected override void 丙丟丟丕专丙下丅三() { }

	protected override void 业丕丟丁不专一万丟() { }

	private void 丛丟丘丒丕丅丆丒不() { }

	private void 丞丆丐专丗丆业专三() { }

}
