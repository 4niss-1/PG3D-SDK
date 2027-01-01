//Type is in global namespace

internal sealed class TemplateEventViewLoader : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TemplateEventView 丒一丑丁丁丅不丅丒(string path) { }

		internal bool 丟丏七且世不丙丄上(string path) { }

	}

	[CompilerGenerated]
	private sealed class 丅不丄丅丌丈丞丌东
	{
		public TemplateEventViewLoader <>4__this; //Field offset: 0x10
		public string viewPath; //Field offset: 0x18
		public int generation; //Field offset: 0x20

		public 丅不丄丅丌丈丞丌东() { }

		internal void 三丈下丑丅万丘七丘() { }

	}

	[CompilerGenerated]
	private sealed class 丛下一七专丝东丞丌 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string viewPath; //Field offset: 0x20
		public int generation; //Field offset: 0x28
		public TemplateEventViewLoader <>4__this; //Field offset: 0x30
		private float <startedAt>5__2; //Field offset: 0x38
		private IEnumerator<七丒下丕丟丌下丗不> <request>5__3; //Field offset: 0x40
		private bool <waited>5__4; //Field offset: 0x48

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
		public 丛下一七专丝东丞丌(int <>1__state) { }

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

	internal enum 丞万东丕丈丁七万丝
	{
		None = 0,
		Main = 1,
		Info = 2,
		Notification = 3,
		LobbyButton = 4,
		LobbyView = 5,
		LobbyViewAdditional_1 = 6,
		LobbyViewAdditional_2 = 7,
	}

	internal static Func<string, bool> 与丝上七丅丞丈东上; //Field offset: 0x0
	internal static Func<string, TemplateEventView> 不丏七丒丒丆丕上丙; //Field offset: 0x8
	[SerializeField]
	internal 丞万东丕丈丁七万丝 viewType; //Field offset: 0x50
	[SerializeField]
	internal Transform holder; //Field offset: 0x58
	private TemplateEventView 万丒万一世丛世丞丏; //Field offset: 0x60
	private Stack<TemplateEventView> 丄丝丌丒丟丈丒下一; //Field offset: 0x68
	[CompilerGenerated]
	private Action<TemplateEventView> 万下丏丙丟与丏丐业; //Field offset: 0x70
	private string 丁业丟不丅业七丞下; //Field offset: 0x78
	private 专世世丛丁丘丞丂丐 丞丒七丁且丑丝丒丘; //Field offset: 0x80
	private 万与丅丟不丞东丏万 丗丝丗丝不丝七且丟; //Field offset: 0x88
	private int 丝万丗东丌丌丟且丄; //Field offset: 0x90
	private bool 丆一丁丂丄下丛丌下; //Field offset: 0x94
	private bool 与三丏丏丞下丞东丒; //Field offset: 0x95

	internal event Action<TemplateEventView> 万下丏丙丟与丏丐业
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal TemplateEventView 七七一专丑丌丒丂丈
	{
		 get { } //Length: 5
	}

	internal bool 不丙丙丙丌且业丂丁
	{
		 get { } //Length: 64
	}

	internal string 丞丆丛业丈世丝丁下
	{
		 get { } //Length: 5
	}

	private static TemplateEventViewLoader() { }

	public TemplateEventViewLoader() { }

	public void Back(TemplateEventView 丈东丏丄丘丗丈与丟) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private bool 丁丑丈丈丐一丕下丗(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, 万与丅丟不丞东丏万 上万不丆丏丞丏丗下) { }

	[CompilerGenerated]
	internal void 丄下丁丛丘专丝与丛(Action<TemplateEventView> 丁丗世下七丒丑丏丒) { }

	private void 丄世且丝丝丘不三丆(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, 万与丅丟不丞东丏万 上万不丆丏丞丏丗下, TemplateEventView 丁丝丈丗与丌丈丐七, string 一丆下三万丒世世且) { }

	internal string 丅七丘且丒丙上丐七() { }

	internal static bool 丅丐世丏七业与下丗(丞万东丕丈丁七万丝 三丗一专丑丂丙不丑) { }

	internal bool 丅丞与业世七丂万丂(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, 万与丅丟不丞东丏万 上万不丆丏丞丏丗下) { }

	internal bool 丅丞与业世七丂万丂(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, Action<TemplateEventView> 东东丛丈丂丟丗丏丟, 万与丅丟不丞东丏万 上万不丆丏丞丏丗下, bool 丟丞一丛下丝丄业丐) { }

	internal bool 丆业丂上且万丈东丗(string 与丄丏下一东丅丟且) { }

	private string 万世丅万丗丒丆丌丘(string 一丆下三万丒世世且) { }

	private string 三丝万一丄丘丝专与() { }

	internal bool 下丌世世丝专一世丙() { }

	private void 丌丈丞丅不丐丐丂不(string 与丄丏下一东丅丟且, int 且三下丁丆丌下丑丞) { }

	private void 丌三丝丗丙丁丛丛丕() { }

	[IteratorStateMachine(typeof(丛下一七专丝东丞丌))]
	private IEnumerator 与丁丕一万丗丗丛丟(string 与丄丏下一东丅丟且, int 且三下丁丆丌下丑丞) { }

	private void 与世丙丄丒业不丆一() { }

	private void 丒丙丒与丄与不丙下(string 与丄丏下一东丅丟且, 专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, 万与丅丟不丞东丏万 上万不丆丏丞丏丗下) { }

	private string 专下丁丙丑丕丝丕丝(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, out TemplateEventView 丁丝丈丗与丌丈丐七) { }

	private string 且丌丂三丟丌丄丆丏(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙) { }

	private void 且不丒丒丅上丅世丌(string 一丆下三万丒世世且) { }

	[CompilerGenerated]
	internal void 丕丗丘一丟业业丏丛(Action<TemplateEventView> 丁丗世下七丒丑丏丒) { }

	internal TemplateEventView 丕丞丆丘丛不丛业世() { }

}
