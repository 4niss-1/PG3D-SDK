//Type is in global namespace

internal sealed class SettingsAmounter : PGBehaviour, 丞丞丝上专丕丗丛上
{
	[CompilerGenerated]
	private sealed class 业丘丝丏丗丐七丅丗 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SettingsAmounter <>4__this; //Field offset: 0x20
		public int i; //Field offset: 0x28
		private float <waitTime>5__2; //Field offset: 0x2C
		private int <repeatsLeftToSpeedUp>5__3; //Field offset: 0x30
		private List<int> <speedAddingPoints>5__4; //Field offset: 0x38
		private int <speedAddingIndex>5__5; //Field offset: 0x40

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
		public 业丘丝丏丗丐七丅丗(int <>1__state) { }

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
	private UILabel amountLabel; //Field offset: 0x50
	[SerializeField]
	private int minValue; //Field offset: 0x58
	[SerializeField]
	private int maxValue; //Field offset: 0x5C
	[SerializeField]
	private int _value; //Field offset: 0x60
	[SerializeField]
	private int defaultValue; //Field offset: 0x64
	private IEnumerator 与七丒丏一丕丒业丕; //Field offset: 0x68

	public SettingsAmounter() { }

	public void AddToValue(int 丑丕丛丒丑丛丟不下) { }

	public void CheckValue() { }

	public object Get() { }

	public bool IsDefault() { }

	public void Set(object 丕丟三万丘丕与三丒) { }

	public void SetDefault() { }

	public void SetReadonly(bool 丈丘专丁丒万丄丒丝) { }

	public void SetValue(int 丑丕丛丒丑丛丟不下) { }

	private void Start() { }

	public void StartAdding() { }

	public void StartSubtracting() { }

	public void StopChanging() { }

	private void Update() { }

	public int Value() { }

	private void 丂丙丏丆丒与丙下丘() { }

	private void 丄丂丞专丌丏丏丂丙(int 专丘丑丙丘三专丟专) { }

	[IteratorStateMachine(typeof(业丘丝丏丗丐七丅丗))]
	private IEnumerator 东丑七丐下丑丗丌下(int 专丘丑丙丘三专丟专) { }

}
