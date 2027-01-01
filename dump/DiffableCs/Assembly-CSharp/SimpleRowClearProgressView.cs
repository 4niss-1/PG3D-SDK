//Type is in global namespace

internal sealed class SimpleRowClearProgressView : SimpleProgressView
{
	[CompilerGenerated]
	private sealed class 丄万丛丛丄丟丟丕丆
	{
		public int i; //Field offset: 0x10
		public Func<int, bool> <>9__0; //Field offset: 0x18

		public 丄万丛丛丄丟丟丕丆() { }

		internal bool 不与一丄三丘丏三丏(int x) { }

	}

	[CompilerGenerated]
	private sealed class 丑东丛丈上丂丐丄与 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SimpleRowClearProgressView <>4__this; //Field offset: 0x20
		public int rowToRemove; //Field offset: 0x28
		private int <maxPerRow>5__2; //Field offset: 0x2C
		private int <row>5__3; //Field offset: 0x30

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
		public 丑东丛丈上丂丐丄与(int <>1__state) { }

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
	private sealed class 丝丒丗丆一东丄万丁
	{
		public SimpleRowClearProgressView <>4__this; //Field offset: 0x10
		public int row; //Field offset: 0x18
		public Func<int, bool> <>9__0; //Field offset: 0x20

		public 丝丒丗丆一东丄万丁() { }

		internal bool 丐东丑世且丕三丂三(int col) { }

	}

	[SerializeField]
	private int gridRows; //Field offset: 0x188
	[SerializeField]
	private float rowClearAnimationDuration; //Field offset: 0x18C
	[SerializeField]
	private float cellMoveAnimationDuration; //Field offset: 0x190
	[SerializeField]
	private float rowsMoveDelay; //Field offset: 0x194
	[SerializeField]
	private AnimationCurve rowClearCurve; //Field offset: 0x198
	[SerializeField]
	private AnimationCurve cellMoveCurve; //Field offset: 0x1A0
	[SerializeField]
	private GameObject rowClearEffectPrefab; //Field offset: 0x1A8
	[SerializeField]
	private Transform effectsContainer; //Field offset: 0x1B0
	[SerializeField]
	private GameObject uiBlocker; //Field offset: 0x1B8
	private BaseProgressCellView[,] 丒丏上万丑丌三丝世; //Field offset: 0x1C0
	private List<BaseProgressCellView> 丝不丗七丙丗业丂丈; //Field offset: 0x1C8

	private List<丘丟丏业丝丁且丂万> 丁丘丅丕丒丙东丛下
	{
		 get { } //Length: 53
	}

	public SimpleRowClearProgressView() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	private BaseProgressCellView 一七丙三丙一丛丑三(丘丟丏业丝丁且丂万 世丘丂且丄丗一七世, int 东丆丑世业东丗丂丗, int 丂丙丞丙丟上七丒丄, int 丌丘丕丂丙且丄丂丈) { }

	private List<丘丟丏业丝丁且丂万> 丆万上丙丅七业与丗() { }

	private static bool 丆丘与丌丝丑三下丑() { }

	protected override void 丆业丆丛且丄东丛丑() { }

	protected override void 三丙丁丟七丘不世丆() { }

	private BaseProgressCellView 下丁下丁丘丒东丛丆(丘丟丏业丝丁且丂万 世丘丂且丄丗一七世, int 丌丘丕丂丙且丄丂丈) { }

	private void 不丏专丏丆下丂且万() { }

	private void 丏万丅丏丟丘丟业一(丘丟丏业丝丁且丂万 世丘丂且丄丗一七世, 丟专丏丞丙丙东丒三 与东丆丄不七丈丙丝) { }

	[IteratorStateMachine(typeof(丑东丛丈上丂丐丄与))]
	private IEnumerator 专丙丝上丙丐三丗丞(int 丘丛万丆丆不丟一丁) { }

	private static bool 丕丁专七丏丂丝丌丘() { }

	private void 丕丒业不丕丌且丆丟() { }

	private Vector3 世丁三丟丝丄且丞专(int 东丆丑世业东丗丂丗, int 丂丙丞丙丟上七丒丄) { }

	private void 丙丘丘丛丄世上丏丛() { }

	private List<int> 丟丏丞丁丏丐上丄七() { }

}
