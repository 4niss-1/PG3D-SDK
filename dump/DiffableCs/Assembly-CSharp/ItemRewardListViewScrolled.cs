//Type is in global namespace

internal sealed class ItemRewardListViewScrolled : PGBehaviour
{
	internal class GridPosition
	{
		public int linesCount; //Field offset: 0x10
		public float position; //Field offset: 0x14

		public GridPosition() { }

	}

	internal class GridScale
	{
		public int itemsCount; //Field offset: 0x10
		public float scale; //Field offset: 0x14

		public GridScale() { }

	}

	[CompilerGenerated]
	private sealed class 三丞丄丝七丟下专丑 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ItemRewardListViewScrolled <>4__this; //Field offset: 0x20
		private int <linesCount>5__2; //Field offset: 0x28
		private int <currentLinesCount>5__3; //Field offset: 0x2C
		private int <currentInLineCount>5__4; //Field offset: 0x30
		private int <itemsLeft>5__5; //Field offset: 0x34
		private IEnumerator<上丐三与下丕丛丈丘> <>7__wrap5; //Field offset: 0x38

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
		public 三丞丄丝七丟下专丑(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	[CompilerGenerated]
	private Action 丙丒不下东下不专与; //Field offset: 0x50
	[CompilerGenerated]
	private Action<上丐三与下丕丛丈丘> 丕丐三丅七丘丙东丁; //Field offset: 0x58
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
	private MiniPoolMonoBehaviour 且丙与东丕世丝丘丆; //Field offset: 0xA8
	private UIGrid 丈丁丄丞下丌专丁且; //Field offset: 0xB0
	private IEnumerable<上丐三与下丕丛丈丘> 下丝丐七上丈世三丘; //Field offset: 0xB8
	private List<ItemRewardView> 专丝东丄丅丅且丈丗; //Field offset: 0xC0
	private Coroutine 一三丆丌七丒丒丞丞; //Field offset: 0xC8
	[SerializeField]
	internal int linesCountToScroll; //Field offset: 0xD0

	public event Action<上丐三与下丕丛丈丘> 丕丐三丅七丘丙东丁
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action 丙丒不下东下不专与
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public ItemRewardListViewScrolled() { }

	[CompilerGenerated]
	public void add_onAddReward(Action<上丐三与下丕丛丈丘> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_onFillList(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_onAddReward(Action<上丐三与下丕丛丈丘> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_onFillList(Action 丁丗世下七丒丑丏丒) { }

	private void SetParent(ItemRewardView 一丝丞世与专下世丐) { }

	internal void 丁丈丞专且丙丝丞丞() { }

	[IteratorStateMachine(typeof(三丞丄丝七丟下专丑))]
	private IEnumerator 丂世丂丑丙世丕专且() { }

	private void 七万丒丈与丗丅不上() { }

	internal void 丅丞与业世七丂万丂(上丐三与下丕丛丈丘 丂一丈七丈丂且丂丑) { }

	internal void 丅丞与业世七丂万丂(IEnumerable<上丐三与下丕丛丈丘> 下丝丐七上丈世三丘) { }

	private void 丌丂不丞丝丂丟世一(int 丘丙丝与专丆东丞丘) { }

	private void 丒丝丌业丅丘丂丙丏(int 东丛上七丛且丐世丘) { }

}
