//Type is in global namespace

internal sealed class FortBossSpawnMob : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<BaseBot> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丙万丌丕丞下丈丞丑(BaseBot x) { }

	}

	[CompilerGenerated]
	private sealed class 丂不与丁万上丟丝业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortBossSpawnMob <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 丂不与丁万上丟丝业(int <>1__state) { }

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

	private const string 丗丅丂丝丞与丛丕丙; //Field offset: 0x0
	[SerializeField]
	private List<String> _spawnBot; //Field offset: 0x50
	public int maxCountSpawnMob; //Field offset: 0x58
	public float timeForSpawnMob; //Field offset: 0x5C
	private List<BaseBot> 万三丈丁丞丐丙世上; //Field offset: 0x60
	private Coroutine 丗丞东丕丑丙丛丂丐; //Field offset: 0x68
	private BaseBot 丁丘丁丄丒专丙与丟; //Field offset: 0x70

	public FortBossSpawnMob() { }

	private void Awake() { }

	private void OnDestroy() { }

	internal void 万万下三丟丛丅东丂() { }

	private void 丑丞丛业一丒丁丐丑(string 丐专丕丟丟一丞丌万) { }

	[IteratorStateMachine(typeof(丂不与丁万上丟丝业))]
	private IEnumerator 丒丄不丐丂丈丗丑丂() { }

	private void 丒丙丟世丘丛丟丛万(BotAiController 上丗丞丂万一丞丑丗) { }

	private void 丞世丁且上丐丘丌万() { }

}
