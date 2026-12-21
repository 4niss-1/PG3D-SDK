//Type is in global namespace

internal sealed class LoopedScrollRewardsUI : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UIRect> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丗丕丏丄且丆丑世下(UIRect x) { }

	}

	[CompilerGenerated]
	private sealed class 三且世丆丑世丂丁丏
	{
		public 丙业上丌下丐丌下三 item; //Field offset: 0x10

		public 三且世丆丑世丂丁丏() { }

		internal bool 上七上且丆丟三丁丞(LootBoxRewardView x) { }

	}

	[CompilerGenerated]
	private sealed class 不专丛丏业丘世下下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LoopedScrollRewardsUI <>4__this; //Field offset: 0x20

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
		public 不专丛丏业丘世下下(int <>1__state) { }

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
	private Action 丗丂且丟丈丘丆下不; //Field offset: 0x50
	[CompilerGenerated]
	private Action<丙业上丌下丐丌下三> 丕丌丑丂丞下丏丝丑; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丄东七丕丕丂与上世; //Field offset: 0x60
	[SerializeField]
	private MiniPoolMonoBehaviour itemViewPool; //Field offset: 0x68
	[SerializeField]
	private UIPanel scrollPanel; //Field offset: 0x70
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x78
	[SerializeField]
	private Transform scrollContent; //Field offset: 0x80
	[SerializeField]
	private UIWrapContent wrapContent; //Field offset: 0x88
	public LoopedScrollItemSelector itemSelector; //Field offset: 0x90
	[SerializeField]
	private LootBoxRewardView droppedItemView; //Field offset: 0x98
	[SerializeField]
	private List<UIRect> anchoredToScrollPanel; //Field offset: 0xA0
	[Header("Animation Settings")]
	public float startDelay; //Field offset: 0xA8
	public float timeStep; //Field offset: 0xAC
	public float showDroppedTime; //Field offset: 0xB0
	public float finishDelay; //Field offset: 0xB4
	[Header("Scroll Settings")]
	public float maxScrollWidht; //Field offset: 0xB8
	public float finalLapsCount; //Field offset: 0xBC
	public float randomOffset; //Field offset: 0xC0
	public float distanceDelta; //Field offset: 0xC4
	public float scrollSpeed; //Field offset: 0xC8
	public float scrollAcceleration; //Field offset: 0xCC
	private List<丙业上丌下丐丌下三> 丑丅丗丏业业丏丘东; //Field offset: 0xD0
	private List<丙业上丌下丐丌下三> 万丆丌丙且丅丈丄三; //Field offset: 0xD8
	private List<LootBoxRewardView> 丝七丅丝丞专丈专丁; //Field offset: 0xE0
	private List<LootBoxRewardView> 丘丝七丐丗下一丈三; //Field offset: 0xE8
	private float 丄世丞不丕丄丄丌丑; //Field offset: 0xF0
	private Coroutine 丁业丘丄上世三丒丄; //Field offset: 0xF8
	private LootBoxRewardView 丗丛与丝丂丟业上丗; //Field offset: 0x100
	private Nullable<Vector3> 丁下丗丑丏上世丏丆; //Field offset: 0x108
	private Nullable<Vector3> 七丟丙东上丑世丑丛; //Field offset: 0x118
	private float 丏丘丗业业一丈业不; //Field offset: 0x128

	internal event Action 丄东七丕丕丂与上世
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丗丂且丟丈丘丆下不
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action<丙业上丌下丐丌下三> 丕丌丑丂丞下丏丝丑
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public LoopedScrollRewardsUI() { }

	public void SetFinalTargetPosition() { }

	private float 一下世丘丂不三丌丕() { }

	internal void 七丑丏丆丑丛七东世(List<丙业上丌下丐丌下三> 丐丄专世丙丟丄万丁) { }

	internal void 七丑丏丆丑丛七东世(丙业上丌下丐丌下三 丙七丛七丞一业万丄) { }

	[CompilerGenerated]
	internal void 丆一一业下丒下丅丒(Action 丒丂丐丘丂三丅丐丕) { }

	private void 万东东丌一丛丐专世(丙业上丌下丐丌下三 丙七丛七丞一业万丄) { }

	private void 丈丆丗与不丑丈丘与() { }

	[IteratorStateMachine(typeof(不专丛丏业丘世下下))]
	private IEnumerator 下丏七丙丟下丘丏世() { }

	internal void 丌不丁丏丂丟不丌下() { }

	private void 不世丅专业业丗丆万() { }

	private void 丐三丆丅上世丆丑丛() { }

	private void 丐上丞不业丏下丗丆() { }

	private void 丑丂丗万丒丕东丐丐() { }

	[CompilerGenerated]
	internal void 丒丑丏丙丆业不东丂(Action<丙业上丌下丐丌下三> 丒丂丐丘丂三丅丐丕) { }

	private void 丒丝专下专丐丛丛专() { }

	[CompilerGenerated]
	internal void 丗丞与丅丅丆丈丁丏(Action<丙业上丌下丐丌下三> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 且丑丒丝丂丟下不丂(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 丘丅业丅不丑丟丗丟(List<丙业上丌下丐丌下三> 世丟丞丝三丝丗丁丆) { }

	[CompilerGenerated]
	internal void 丘万一丆丄东丂丕丂(Action 丒丂丐丘丂三丅丐丕) { }

	private float 丙丈七三丝丈七世上(LootBoxRewardView 丗丛与丝丂丟业上丗) { }

	[CompilerGenerated]
	internal void 丛与丑上丒世丗丟东(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丝世不丅丑丛丗丙业() { }

}
