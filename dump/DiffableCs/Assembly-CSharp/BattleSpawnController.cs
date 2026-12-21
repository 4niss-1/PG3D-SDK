//Type is in global namespace

internal sealed class BattleSpawnController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<PlayerSpawnPoint> <>9__27_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 下丝且丗万下丈丅丙(PlayerSpawnPoint pointA, PlayerSpawnPoint pointB) { }

	}

	[CompilerGenerated]
	private sealed class 万丑业与丞业丑丑不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Queue<Vector3> positionsQueue; //Field offset: 0x20
		public Vector3 position; //Field offset: 0x28
		public BattleSpawnController <>4__this; //Field offset: 0x38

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
		public 万丑业与丞业丑丑不(int <>1__state) { }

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

	internal static BattleSpawnController 下专专丆丞下东丂万; //Field offset: 0x0
	private const float 东丗丂一丅丆七丗丙; //Field offset: 0x0
	[SerializeField]
	private float enemyMinDistance; //Field offset: 0x50
	[SerializeField]
	private float allyMinDistance; //Field offset: 0x54
	private float 丛专丐丙丌丕丐丛世; //Field offset: 0x58
	private float 三七丘东丆丟下三且; //Field offset: 0x5C
	private float 丌专一一丟丞丁下丁; //Field offset: 0x60
	private float 丈丏丞三与与丛三且; //Field offset: 0x64
	private readonly Queue<Vector3> 世丛一丌丝丁东丑上; //Field offset: 0x68
	private readonly Queue<Vector3> 七上业上专不七丕丝; //Field offset: 0x70
	private Boolean[] 丏丝世丘七丝丏且东; //Field offset: 0x78
	private Boolean[] 上丑业与丏七七上万; //Field offset: 0x80
	private List<PlayerSpawnPoint> 丈上丄不世三世且丑; //Field offset: 0x88
	private List<PlayerSpawnPoint> 丞三不丄丏丂三丙丑; //Field offset: 0x90

	public BattleSpawnController() { }

	private void Awake() { }

	private void Start() { }

	private void 一业丕丁丗三东专且(List<PlayerSpawnPoint> 丂丈丕不丞一丄丙东, List<PlayerSpawnPoint> 丝丙丟丆丄丝丗丛丕) { }

	internal PlayerSpawnPoint 丁丄三下丒丈丏丛丂(丁三丏丂万丛且三且 丅丐丙上丆丐丞上丘, 世丅丘一丙丟丞丛且 且丕丗丛丛一上世业) { }

	[IteratorStateMachine(typeof(万丑业与丞业丑丑不))]
	private IEnumerator 丂一与丙业丑丆且万(Queue<Vector3> 世且丅丞丌丐丒一丁, Vector3 七万丁丞丒丒丘丛万) { }

	private List<PlayerSpawnPoint> 丄丘丂专下丛丌丈丕(List<PlayerSpawnPoint>[] 三一上丅三丗丆下一, bool 世上不丈丛丏与丕丟, float 丄丒世丗丑丌丁丑丆 = 1) { }

	internal void 丅丛专丂丘丄上丒丘(Vector3 七万丁丞丒丒丘丛万, int 丏专丝丌丕丄丛且专) { }

	private bool 丆丕丑三下万业丝三(Vector3 丟上下不一业东万上, Vector3 丆丈专丝丞丘三不东, float 与丐不与专三与丄丂) { }

	internal PlayerSpawnPoint 三丛丈丒业丁丈三丛(int 七世丟丂丟不专七与, int 丂一丒丅丘专万丁三) { }

	internal PlayerSpawnPoint 上世丈丁不东丕丞丒(int 业丘丒东万丈丒丐丈, int 七世丟丂丟不专七与, 丁三丏丂万丛且三且 丅丐丙上丆丐丞上丘, 世丅丘一丙丟丞丛且 且丕丗丛丛一上世业) { }

	private void 下丕丙丅丙东丞丝东(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅, int 丟丕丈业专丗丛丙专) { }

	private void 丌丒丆丑丙丘丐丐丙(List<PlayerSpawnPoint> 丂丈丕不丞一丄丙东, List<PlayerSpawnPoint> 丝丙丟丆丄丝丗丛丕, List<PlayerSpawnPoint> 丒丏丗且与业丁丟丙, List<PlayerSpawnPoint> 下世丐万丟丛丐丙丙) { }

	internal void 丌丛三丈丂丕丕丕丈() { }

	private bool 丒丏丈万丑东上下丐(PlayerSpawnPoint 万丄七丆丐下不且丟, float 丂丄丟丒丕丌三丟丛, bool 丛丅丑丄东业丞与丙, float 七七上专业东丗丆丛, float 下万丞不丌七一丄丟) { }

	private void 丘世丏且丝下七丞不() { }

	private List<PlayerSpawnPoint> 丛丘丏丌丐且丑与丈(List<PlayerSpawnPoint> 丆丌专东丒业七丟丄, float 丒丝三丒三业丛丞万) { }

	private int 东丄丝丅丐丆丆丅丆() { }

	private List<PlayerSpawnPoint>[] 东上丆东丟丟丞丅丞(世丅丘一丙丟丞丛且 且丕丗丛丛一上世业) { }

	private List<PlayerSpawnPoint>[] 丟不世专不不丝丌丄(丁三丏丂万丛且三且 丅丐丙上丆丐丞上丘, 世丅丘一丙丟丞丛且 且丕丗丛丛一上世业) { }

}
