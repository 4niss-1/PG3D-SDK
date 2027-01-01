namespace Rilisoft;

[DisallowMultipleComponent]
internal class LeaderboardsMiniGameController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LeaderboardsMiniGameDataRow, int> <>9__20_1; //Field offset: 0x8
		public static Func<LeaderboardsMiniGameDataRow, int> <>9__20_2; //Field offset: 0x10
		public static Func<LeaderboardsMiniGameDataRow, bool> <>9__20_3; //Field offset: 0x18
		public static Action<bool> <>9__22_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 丑万丐不三丝专丒七(LeaderboardsMiniGameDataRow i) { }

		internal int 丕丛丞丅丄一丕丛且(LeaderboardsMiniGameDataRow d) { }

		internal void 东丁东丕丟丗三丅丛(bool b) { }

		internal int 丟丄丝丑丕下丂丕丁(LeaderboardsMiniGameDataRow d) { }

	}

	[CompilerGenerated]
	private sealed class 丁丁七一丌丟且不东 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LeaderboardsMiniGameController <>4__this; //Field offset: 0x20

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
		public 丁丁七一丌丟且不东(int <>1__state) { }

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
	private sealed class 丄不与专上丅丙丙丟
	{
		public int playerId; //Field offset: 0x10

		public 丄不与专上丅丙丙丟() { }

		internal bool 丏业丑丗不丛丆丞丌(LeaderboardsMiniGameDataRow r) { }

	}

	private Nullable<三丌业丏专七丘三丕> 不丅丘丅丟丄丂丂丞; //Field offset: 0x20
	private Nullable<业且世丝丗且不丕丛> 上且业丛七丐世丛丈; //Field offset: 0x28
	private bool 与东不万丈丂丞且丟; //Field offset: 0x30
	private int 丐七不丏七丁一丕七; //Field offset: 0x34
	private bool 专丑与业丙三且丒丟; //Field offset: 0x38
	private List<LeaderboardsMiniGameDataRow> 专丟丞一七丛丌东专; //Field offset: 0x40
	[SerializeField]
	private UIButton _friendsButton; //Field offset: 0x48
	[SerializeField]
	private UIButton _topButton; //Field offset: 0x50
	[SerializeField]
	private UIScrollView _scrollView; //Field offset: 0x58
	[SerializeField]
	private BetterWrapContent _betterWrapContent; //Field offset: 0x60
	[SerializeField]
	private LeaderboardsMiniGameCell _baseCell; //Field offset: 0x68

	internal Nullable<三丌业丏专七丘三丕> 丈七丅上丛丞世丛丁
	{
		 get { } //Length: 5
		 set { } //Length: 165
	}

	private UIScrollManager 丏且万丙且丒且丁三
	{
		 get { } //Length: 114
	}

	internal Nullable<业且世丝丗且不丕丛> 业丂丂与丒丆丆丒万
	{
		 get { } //Length: 5
		 set { } //Length: 322
	}

	public LeaderboardsMiniGameController() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public void U_ShowFriends() { }

	public void U_ShowTop() { }

	public void UpdateView() { }

	private void 丄丛万丙丑丟丁丈七(GameObject 丂丐丞丝丑东专丐东, int 且丞丅丛与丟且丆且) { }

	private UIScrollManager 丅一丅东与丛一丌丄() { }

	internal Nullable<三丌业丏专七丘三丕> 下丈丏丘丂三丗丞上() { }

	private void 不丌一一且一丛世丆(LeaderboardsMiniGameCell 世丘丂且丄丗一七世) { }

	internal void 丗三下丕丕丝不丕七(Nullable<业且世丝丗且不丕丛> 丁丗世下七丒丑丏丒) { }

	internal Nullable<业且世丝丗且不丕丛> 且上一丁下世丗东丛() { }

	internal void 世丂与丆丟七丄丝丂(Nullable<三丌业丏专七丘三丕> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private int 丙丝丁丗丘丈丙丄丛() { }

	private void 丛丂丐三丒下丝丝丛() { }

	private void 丝丈丛丟丂下丞丒丆() { }

	[IteratorStateMachine(typeof(丁丁七一丌丟且不东))]
	private IEnumerator 丞丆下丗专丘丙三丆() { }

}
