//Type is in global namespace

internal sealed class SimpleRowClearProgressView : SimpleProgressView
{
	[CompilerGenerated]
	private sealed class 丅丘丟七丂丗三丘丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SimpleRowClearProgressView <>4__this; //Field offset: 0x20
		public int rowToRemove; //Field offset: 0x28
		private int <maxPerRow>5__2; //Field offset: 0x2C
		private int <row>5__3; //Field offset: 0x30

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
		public 丅丘丟七丂丗三丘丗(int <>1__state) { }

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
	private sealed class 丐不业丗七丐且丛上
	{
		public int i; //Field offset: 0x10
		public Func<Int32, Boolean> <>9__0; //Field offset: 0x18

		public 丐不业丗七丐且丛上() { }

		internal bool 七丘丕丕丏丗且上丌(int x) { }

	}

	[CompilerGenerated]
	private sealed class 丙丗丌东丟丒且专且
	{
		public SimpleRowClearProgressView <>4__this; //Field offset: 0x10
		public int row; //Field offset: 0x18
		public Func<Int32, Boolean> <>9__0; //Field offset: 0x20

		public 丙丗丌东丟丒且专且() { }

		internal bool 一丒上万丁丄丏七丝(int col) { }

	}

	[SerializeField]
	private int gridRows; //Field offset: 0x180
	[SerializeField]
	private float rowClearAnimationDuration; //Field offset: 0x184
	[SerializeField]
	private float cellMoveAnimationDuration; //Field offset: 0x188
	[SerializeField]
	private float rowsMoveDelay; //Field offset: 0x18C
	[SerializeField]
	private AnimationCurve rowClearCurve; //Field offset: 0x190
	[SerializeField]
	private AnimationCurve cellMoveCurve; //Field offset: 0x198
	[SerializeField]
	private GameObject rowClearEffectPrefab; //Field offset: 0x1A0
	[SerializeField]
	private Transform effectsContainer; //Field offset: 0x1A8
	[SerializeField]
	private GameObject uiBlocker; //Field offset: 0x1B0
	private BaseProgressCellView[2] 万丝丈上丗丌丈三丄; //Field offset: 0x1B8
	private List<BaseProgressCellView> 与上世专丄丙丆专丟; //Field offset: 0x1C0

	private List<万丒万丁丙七丅上丐> 丗丅丗丌丙七丒丒与
	{
		private get { } //Length: 53
	}

	public SimpleRowClearProgressView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void 丁一业丟丘丐下丒与() { }

	private Vector3 七三且三丏丐七丏丂(int 丘丝丌丝下丅丆丙丗, int 丗上丑丒丐丗丘丄丅) { }

	private void 丅丑一且业丂七丙丂(万丒万丁丙七丅上丐 世上丑丅丛七丏七丂, 三丈丝不丅三丁丏一 上丘东丕丒丟丄上丁) { }

	private List<Int32> 丅丘丂上一丏丐丐丑() { }

	private void 丆下专丟丄丝专丆七() { }

	private List<万丒万丁丙七丅上丐> 上三东丕丒一丑三丛() { }

	private static bool 上世丂丁丆丘丅丁丐() { }

	private BaseProgressCellView 下丙东东与丏丏一丘(万丒万丁丙七丅上丐 世上丑丅丛七丏七丂, int 丐世专七丁丌丕业且) { }

	protected virtual void 丌不丁丏丂丟不丌下() { }

	private void 与业丄与丛丆业且丛() { }

	private BaseProgressCellView 丐丁丈业不一东上丂(万丒万丁丙七丅上丐 世上丑丅丛七丏七丂, int 丘丝丌丝下丅丆丙丗, int 丗上丑丒丐丗丘丄丅, int 丐世专七丁丌丕业且) { }

	protected virtual void 丐三丆丅上世丆丑丛() { }

	private static bool 丕世丈与丗业上上丗() { }

	[IteratorStateMachine(typeof(丅丘丟七丂丗三丘丗))]
	private IEnumerator 业不与东下丌丅丙三(int 丌丒且丝丒一丄丕丙) { }

}
