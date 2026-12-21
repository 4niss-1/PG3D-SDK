//Type is in global namespace

internal sealed class ItemRewardListViewScrolled : PGBehaviour
{
	public class GridPosition
	{
		public int linesCount; //Field offset: 0x10
		public float position; //Field offset: 0x14

		public GridPosition() { }

	}

	public class GridScale
	{
		public int itemsCount; //Field offset: 0x10
		public float scale; //Field offset: 0x14

		public GridScale() { }

	}

	[CompilerGenerated]
	private sealed class 丂下业上丒与丟七专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ItemRewardListViewScrolled <>4__this; //Field offset: 0x20
		private int <linesCount>5__2; //Field offset: 0x28
		private int <currentLinesCount>5__3; //Field offset: 0x2C
		private int <currentInLineCount>5__4; //Field offset: 0x30
		private int <itemsLeft>5__5; //Field offset: 0x34
		private IEnumerator<丈丛业一业与丅丘三> <>7__wrap5; //Field offset: 0x38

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
		public 丂下业上丒与丟七专(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 业丝一丆丅丟不东一() { }

	}

	[CompilerGenerated]
	private Action 丗丌三丄丝东丗下丛; //Field offset: 0x50
	[CompilerGenerated]
	private Action<丈丛业一业与丅丘三> 世世与丙丆且不七丌; //Field offset: 0x58
	[SerializeField]
	private float defaultScrollPosition; //Field offset: 0x60
	[SerializeField]
	private List<GridPosition> linesScrollValues; //Field offset: 0x68
	[SerializeField]
	private List<GridScale> scaleSettings; //Field offset: 0x70
	[SerializeField]
	private ScrollViewHelper scrollHelper; //Field offset: 0x78
	[SerializeField]
	private UIWidget scrollBarVerical; //Field offset: 0x80
	[SerializeField]
	private int linesCountToShowScrollBar; //Field offset: 0x88
	public float stepDelay; //Field offset: 0x8C
	[SerializeField]
	internal ItemRewardView itemRewardViewExample; //Field offset: 0x90
	[SerializeField]
	private GameObject countHolder; //Field offset: 0x98
	[SerializeField]
	private UILabel countLabel; //Field offset: 0xA0
	private MiniPoolMonoBehaviour 丝七丐丟丟丏下不丁; //Field offset: 0xA8
	private UIGrid 丏下丕丙丗丐丘丕三; //Field offset: 0xB0
	private IEnumerable<丈丛业一业与丅丘三> 万丅上东丁丄七专丞; //Field offset: 0xB8
	private List<ItemRewardView> 下丂万业上世丂一丐; //Field offset: 0xC0
	private Coroutine 丘与下丗丅丕丗丕丈; //Field offset: 0xC8
	[SerializeField]
	internal int linesCountToScroll; //Field offset: 0xD0

	public event Action 丗丌三丄丝东丗下丛
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<丈丛业一业与丅丘三> 世世与丙丆且不七丌
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public ItemRewardListViewScrolled() { }

	[CompilerGenerated]
	public void add_onAddReward(Action<丈丛业一业与丅丘三> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_onFillList(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_onAddReward(Action<丈丛业一业与丅丘三> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_onFillList(Action 丒丂丐丘丂三丅丐丕) { }

	private void SetParent(ItemRewardView 丞丞丌丆丘丘七丑三) { }

	[IteratorStateMachine(typeof(丂下业上丒与丟七专))]
	private IEnumerator 丁丝专世七丝专丟丆() { }

	private void 丄丁一丒一丅业丝丒() { }

	internal void 丏万上世且丒丝丂且() { }

	private void 丐丕丏丆丄不世丆业(int 丟丅业丈丄不丁且三) { }

	private void 世丙丂丆丕丙丕且丑(int 世丟下丝万丆丂且与) { }

	internal void 丘丅业丅不丑丟丗丟(丈丛业一业与丅丘三 丂丛且丒且丈上不东) { }

	internal void 丘丅业丅不丑丟丗丟(IEnumerable<丈丛业一业与丅丘三> 万丅上东丁丄七专丞) { }

}
