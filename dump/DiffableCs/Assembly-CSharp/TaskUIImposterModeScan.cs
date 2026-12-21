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

		internal void 丆丅丄丕东丆丌且丟(UILabel x) { }

	}

	public class ScanData
	{
		public List<String> values; //Field offset: 0x10

		public ScanData() { }

	}

	[CompilerGenerated]
	private sealed class 不丛丐丈丈丅丑七丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TaskUIImposterModeScan <>4__this; //Field offset: 0x20
		private float <scanStepValue>5__2; //Field offset: 0x28
		private int <currentScanStep>5__3; //Field offset: 0x2C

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
		public 不丛丐丈丈丅丑七丝(int <>1__state) { }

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
	private float 丘上丘三东东专丁丟; //Field offset: 0xB0
	private Coroutine 丛丌下丄丐上业丒丐; //Field offset: 0xB8

	public TaskUIImposterModeScan() { }

	protected virtual void OnEnable() { }

	[IteratorStateMachine(typeof(不丛丐丈丈丅丑七丝))]
	private IEnumerator 丆三万万丏丕丂丌丆() { }

	private void 不七丙丕丐丐丈东世() { }

	private void 不世上专世下业丝丐() { }

	[CompilerGenerated]
	private void 与不丏三下下上丗丞() { }

	private void 与专丅与三丙世丅世() { }

	protected virtual void 丙丑丆万丁丂丈下与() { }

	protected virtual void 丞丂专丞世丛七与丑() { }

}
