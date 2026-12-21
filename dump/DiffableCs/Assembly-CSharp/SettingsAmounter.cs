//Type is in global namespace

internal sealed class SettingsAmounter : PGBehaviour, 丛丑与丁丆七三丟丞
{
	[CompilerGenerated]
	private sealed class 丌万丐且丘且丅丏丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SettingsAmounter <>4__this; //Field offset: 0x20
		public int i; //Field offset: 0x28
		private float <waitTime>5__2; //Field offset: 0x2C
		private int <repeatsLeftToSpeedUp>5__3; //Field offset: 0x30
		private List<Int32> <speedAddingPoints>5__4; //Field offset: 0x38
		private int <speedAddingIndex>5__5; //Field offset: 0x40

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
		public 丌万丐且丘且丅丏丈(int <>1__state) { }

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
	private UILabel amountLabel; //Field offset: 0x50
	[SerializeField]
	private int minValue; //Field offset: 0x58
	[SerializeField]
	private int maxValue; //Field offset: 0x5C
	[SerializeField]
	private int _value; //Field offset: 0x60
	[SerializeField]
	private int defaultValue; //Field offset: 0x64
	private IEnumerator 丌丘丞丄三业与下不; //Field offset: 0x68

	public SettingsAmounter() { }

	public void AddToValue(int 丐世一丞专丆丑专丈) { }

	public void CheckValue() { }

	public override object Get() { }

	public override bool IsDefault() { }

	public override void Set(object 丅丗专丏丟丗丝丘丑) { }

	public override void SetDefault() { }

	public override void SetReadonly(bool 且三业与丅一丐丒丝) { }

	public void SetValue(int 丐世一丞专丆丑专丈) { }

	private void Start() { }

	public void StartAdding() { }

	public void StartSubtracting() { }

	public void StopChanging() { }

	private void Update() { }

	public int Value() { }

	private void 与丁丅丄丕丌丗丝丄() { }

	[IteratorStateMachine(typeof(丌万丐且丘且丅丏丈))]
	private IEnumerator 丏丄丅丏上三世丞丏(int 一丌万丈丝丗不丕丞) { }

	private void 世丙丙丝丘丘业丆万(int 一丌万丈丝丗不丕丞) { }

}
