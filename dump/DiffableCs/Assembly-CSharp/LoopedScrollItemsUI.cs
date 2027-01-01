//Type is in global namespace

internal class LoopedScrollItemsUI : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UIRect> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 业丌丂世且丌丒且与(UIRect x) { }

	}

	[CompilerGenerated]
	private sealed class 丄万丙丈上三万且七 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LoopedScrollItemsUI <>4__this; //Field offset: 0x20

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
		public 丄万丙丈上三万且七(int <>1__state) { }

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
	private sealed class 丙丄丗丈丕上丂丏丛
	{
		public 丅万丟丂丆丙且一丂 itemParams; //Field offset: 0x10

		public 丙丄丗丈丕上丂丏丛() { }

		internal bool 丅丁东丒上丆丞丏丂(InventoryItemView x) { }

	}

	[CompilerGenerated]
	private Action 与丑丂七专丑丏丄专; //Field offset: 0x50
	[CompilerGenerated]
	private Action<丅万丟丂丆丙且一丂> 丒专丘且丒丘上东与; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丙丁不丗丘三丛丌丆; //Field offset: 0x60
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
	[SerializeField]
	private LoopedScrollItemSelector itemSelector; //Field offset: 0x90
	[SerializeField]
	private InventoryItemView droppedItemView; //Field offset: 0x98
	[SerializeField]
	private List<UIRect> anchoredToScrollPanel; //Field offset: 0xA0
	[Header("Animation Settings")]
	public float startDelay; //Field offset: 0xA8
	public float timeStep; //Field offset: 0xAC
	public float finishDelay; //Field offset: 0xB0
	[Header("Scroll Settings")]
	public float maxScrollWidht; //Field offset: 0xB4
	public float finalLapsCount; //Field offset: 0xB8
	public float randomOffset; //Field offset: 0xBC
	public float distanceDelta; //Field offset: 0xC0
	public float scrollSpeed; //Field offset: 0xC4
	public float scrollAcceleration; //Field offset: 0xC8
	private List<丅万丟丂丆丙且一丂> 七丞不七丌且与不丌; //Field offset: 0xD0
	private List<丅万丟丂丆丙且一丂> 七丏丂丅三专丅丒丙; //Field offset: 0xD8
	private List<InventoryItemView> 世三丒丁世上三丂丁; //Field offset: 0xE0
	private List<InventoryItemView> 万万丙丟丞丆万丕丑; //Field offset: 0xE8
	private float 丞丝下世丄业丞丆丟; //Field offset: 0xF0
	private Coroutine 不丁东与丙丞不不业; //Field offset: 0xF8
	private InventoryItemView 世丐不世不东万丘丈; //Field offset: 0x100
	private Nullable<Vector3> 三丞丏丘不丛万丛丗; //Field offset: 0x108
	private Nullable<Vector3> 丌七业专丏丆世丛丁; //Field offset: 0x118
	private float 丟万万下丅丙上丛丞; //Field offset: 0x128

	internal event Action 与丑丂七专丑丏丄专
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event Action<丅万丟丂丆丙且一丂> 丒专丘且丒丘上东与
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal event Action 丙丁不丗丘三丛丌丆
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public LoopedScrollItemsUI() { }

	public void SetFinalTargetPosition() { }

	private void 一上丟世七丌丒丙丟() { }

	[IteratorStateMachine(typeof(丄万丙丈上三万且七))]
	private IEnumerator 七丅三丈万丝丑丏且() { }

	internal void 丅丞与业世七丂万丂(List<丅万丟丂丆丙且一丂> 且丙上七世丐万且丂) { }

	private void 丆一专丝丒丗丄世一() { }

	private void 丆业丆丛且丄东丛丑() { }

	private float 三丄丞上丐丏一丟丈() { }

	private void 三丙丁丟七丘不世丆() { }

	private void 与丆丝东且东与上丑() { }

	internal void 丏丕丝丐丞东且丌万(List<丅万丟丂丆丙且一丂> 丕丞三丘业丐丑丁丞) { }

	private float 丑丅丂丐下丌丛丐下(InventoryItemView 世丐不世不东万丘丈) { }

	[CompilerGenerated]
	internal void 丑丕一丕世丑丟丅丕(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 且专一丕七不下丝丘(Action 丁丗世下七丒丑丏丒) { }

	private void 且丗丌丐丌东下丄丛(丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

	private void 丘丐东丏丛丌丅丂丕() { }

	[CompilerGenerated]
	internal void 丘丕不业业丐世三丁(Action<丅万丟丂丆丙且一丂> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 业一丙专东丌世下丆(Action 丁丗世下七丒丑丏丒) { }

	private void 丛下且一丝丝丐丂丗() { }

	[CompilerGenerated]
	internal void 丛丛丗丄三丒下万且(Action<丅万丟丂丆丙且一丂> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丝七丈丐丄不丐丞世(Action 丁丗世下七丒丑丏丒) { }

}
