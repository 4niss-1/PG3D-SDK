//Type is in global namespace

internal sealed class TemplateEventViewLoader : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TemplateEventView 下丙丑专丒丂与下丟(string path) { }

		internal bool 丟丕丞专丆一丝丑丌(string path) { }

	}

	[CompilerGenerated]
	private sealed class 丏丘世一东丄且丌丟
	{
		public TemplateEventViewLoader <>4__this; //Field offset: 0x10
		public string viewPath; //Field offset: 0x18
		public int generation; //Field offset: 0x20

		public 丏丘世一东丄且丌丟() { }

		internal void 丐丌丂业丟丅世丟与() { }

	}

	public enum 丐丛丕丏丞丗丛丒丒 : int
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

	[CompilerGenerated]
	private sealed class 丕东专三与丞丏丞业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string viewPath; //Field offset: 0x20
		public int generation; //Field offset: 0x28
		public TemplateEventViewLoader <>4__this; //Field offset: 0x30
		private float <startedAt>5__2; //Field offset: 0x38
		private IEnumerator<丘万世丅丂且万丐丅> <request>5__3; //Field offset: 0x40
		private bool <waited>5__4; //Field offset: 0x48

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
		public 丕东专三与丞丏丞业(int <>1__state) { }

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

	internal static Func<String, Boolean> 东丅丝三七丟丄丟丙; //Field offset: 0x0
	internal static Func<String, TemplateEventView> 丂丅且丛丝丁专万不; //Field offset: 0x8
	[SerializeField]
	internal 丐丛丕丏丞丗丛丒丒 viewType; //Field offset: 0x50
	[SerializeField]
	internal Transform holder; //Field offset: 0x58
	private TemplateEventView 下丐下业丙丁东丒丈; //Field offset: 0x60
	private Stack<TemplateEventView> 世下丛下丙上丅丙丕; //Field offset: 0x68
	[CompilerGenerated]
	private Action<TemplateEventView> 万与专万丕丛丝丛且; //Field offset: 0x70
	private string 丝丑丒且丐三丛丒不; //Field offset: 0x78
	private 一丄与丒丐丌丆万丅 丝且丕七万专丅丑丙; //Field offset: 0x80
	private 丗不世一丟七丙丂丘 丅七丏丙丗专丞丝东; //Field offset: 0x88
	private int 不专业下丒丅丐三丗; //Field offset: 0x90
	private bool 世丂东下丞一与丝丄; //Field offset: 0x94
	private bool 丟三丅丐丆丐丝丗丘; //Field offset: 0x95

	internal event Action<TemplateEventView> 万与专万丕丛丝丛且
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal TemplateEventView 专丛丌丂丑丐丒丕丄
	{
		internal get { } //Length: 5
	}

	internal bool 丘三丄丁丁丁丟下丕
	{
		internal get { } //Length: 64
	}

	internal string 丛上且丒上丌丅上丕
	{
		internal get { } //Length: 5
	}

	private static TemplateEventViewLoader() { }

	public TemplateEventViewLoader() { }

	public void Back(TemplateEventView 丘专丕万丏三丒丏与) { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal TemplateEventView 一丏一丝万丂丙丅东() { }

	internal string 丅丘丕丝丁丙丝万丂() { }

	private string 上七上丗世丁三丕业(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专) { }

	private void 上下专世丂丌丄业丞(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, 丗不世一丟七丙丂丘 一七上丒东丕丗丆丅, TemplateEventView 三丙丏丛丛业下不丆, string 丐业三三丛丙丗丁丟) { }

	private void 上业丁万丑三丟丗三(string 丐业三三丛丙丗丁丟) { }

	[IteratorStateMachine(typeof(丕东专三与丞丏丞业))]
	private IEnumerator 不上丆东丈丒专丆丈(string 丈七专世专丂东丒丌, int 东丘丙下一丂丒丙一) { }

	private void 不丗丙上上丕不丝丑() { }

	internal bool 与丙上丛丅丄且丛丌(string 丈七专世专丂东丒丌) { }

	private string 丐丁丄丝丘不丞丙丈(string 丐业三三丛丙丗丁丟) { }

	private void 丑不丌专丄丛上不丟() { }

	internal static bool 丑业下丗下不丅丟与(丐丛丕丏丞丗丛丒丒 丅丝与上丏丌丝丝丝) { }

	private void 丗业一万丂丒丆丅丐(string 丈七专世专丂东丒丌, 一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, 丗不世一丟七丙丂丘 一七上丒东丕丗丆丅) { }

	[CompilerGenerated]
	internal void 世丗七世且上业丙业(Action<TemplateEventView> 丒丂丐丘丂三丅丐丕) { }

	internal bool 丘丅业丅不丑丟丗丟(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, 丗不世一丟七丙丂丘 一七上丒东丕丗丆丅) { }

	internal bool 丘丅业丅不丑丟丗丟(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, Action<TemplateEventView> 丛丌丛业专丏丘丄丌, 丗不世一丟七丙丂丘 一七上丒东丕丗丆丅, bool 不三丂丝专东上丅丌) { }

	internal bool 丙万丝不丏丑业丈丑() { }

	[CompilerGenerated]
	internal void 丙丏丝东丞东丏万丘(Action<TemplateEventView> 丒丂丐丘丂三丅丐丕) { }

	private string 丛丛专丈丝且丆丙丐(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, out TemplateEventView 三丙丏丛丛业下不丆) { }

	private void 丛丝世丒丑丕丆丁丛(string 丈七专世专丂东丒丌, int 东丘丙下一丂丒丙一) { }

	private string 丞七丙丐丏且万丆且() { }

	private bool 丟东不丌业丕七丕丛(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, 丗不世一丟七丙丂丘 一七上丒东丕丗丆丅) { }

}
