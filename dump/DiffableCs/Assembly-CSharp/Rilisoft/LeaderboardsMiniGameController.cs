namespace Rilisoft;

[DisallowMultipleComponent]
internal class LeaderboardsMiniGameController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LeaderboardsMiniGameDataRow, Int32> <>9__20_1; //Field offset: 0x8
		public static Func<LeaderboardsMiniGameDataRow, Int32> <>9__20_2; //Field offset: 0x10
		public static Func<LeaderboardsMiniGameDataRow, Boolean> <>9__20_3; //Field offset: 0x18
		public static Action<Boolean> <>9__22_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal int 世丌丄丕丅丆丘七一(LeaderboardsMiniGameDataRow d) { }

		internal int 丛丑丕东业丈丗万上(LeaderboardsMiniGameDataRow d) { }

		internal void 丝丙世丁世丝丅丙三(bool b) { }

		internal bool 丞丞丗东下丑丗上丌(LeaderboardsMiniGameDataRow i) { }

	}

	[CompilerGenerated]
	private sealed class 万丈丗东下且丞世丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LeaderboardsMiniGameController <>4__this; //Field offset: 0x20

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
		public 万丈丗东下且丞世丙(int <>1__state) { }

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
	private sealed class 东丕丕丗丗丑三专与
	{
		public int playerId; //Field offset: 0x10

		public 东丕丕丗丗丑三专与() { }

		internal bool 下丕丂下丛专丘丆丕(LeaderboardsMiniGameDataRow r) { }

	}

	private Nullable<丅丐不丈丐下丒丝丈> 丆丐与丑万业丐三丒; //Field offset: 0x20
	private Nullable<丌下且丂丟世下专丒> 丁丒丆万万七丝丙丂; //Field offset: 0x28
	private bool 丅丌业丞丌上专与丄; //Field offset: 0x30
	private int 万与丌七丅丟世丗且; //Field offset: 0x34
	private bool 丌七丁业与丝丗不丞; //Field offset: 0x38
	private List<LeaderboardsMiniGameDataRow> 丕且丘业丛丛下丄丅; //Field offset: 0x40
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

	internal Nullable<丌下且丂丟世下专丒> 一且丁丂丐丌世丂万
	{
		internal get { } //Length: 5
		internal set { } //Length: 322
	}

	internal Nullable<丅丐不丈丐下丒丝丈> 下世上丈丆万丒丞丌
	{
		internal get { } //Length: 5
		internal set { } //Length: 165
	}

	private UIScrollManager 丞专丐东丙丑不丌丈
	{
		private get { } //Length: 114
	}

	public LeaderboardsMiniGameController() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public void U_ShowFriends() { }

	public void U_ShowTop() { }

	public void UpdateView() { }

	private void 丁丗丆丟与与下丛丅() { }

	internal void 三上丘且丐丄不万丆(Nullable<丌下且丂丟世下专丒> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private int 专丘丈三东上丅万丛() { }

	private void 且上丅丞丂丗不丅丆() { }

	internal Nullable<丅丐不丈丐下丒丝丈> 丘丅三丒一丙丟丑丛() { }

	private void 丘下专丏丐丑与丁世(GameObject 丄丁丅丏丆丛丄世下, int 丈丘丅七上丒世上丆) { }

	internal void 丛丏三丕丏丈丑丞业(Nullable<丅丐不丈丐下丒丝丈> 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(万丈丗东下且丞世丙))]
	private IEnumerator 丛业东世且丑丆三丝() { }

	internal Nullable<丌下且丂丟世下专丒> 丝下丝七丞与且丆万() { }

	private UIScrollManager 丞丗丂世丞丙丄丅业() { }

	private void 丟下丛且丅万东丌丆(LeaderboardsMiniGameCell 世上丑丅丛七丏七丂) { }

}
