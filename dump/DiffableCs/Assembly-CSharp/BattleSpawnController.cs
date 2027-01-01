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

		internal int 丕万与不东丑业丒丐(PlayerSpawnPoint pointA, PlayerSpawnPoint pointB) { }

	}

	[CompilerGenerated]
	private sealed class 且业不世丙丆业丌七 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Queue<Vector3> positionsQueue; //Field offset: 0x20
		public Vector3 position; //Field offset: 0x28
		public BattleSpawnController <>4__this; //Field offset: 0x38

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
		public 且业不世丙丆业丌七(int <>1__state) { }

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

	internal static BattleSpawnController 丞丙丞丈东丝丛丅专; //Field offset: 0x0
	private const float 与丘不丑下丙丐丈上; //Field offset: 0x0
	[SerializeField]
	private float enemyMinDistance; //Field offset: 0x50
	[SerializeField]
	private float allyMinDistance; //Field offset: 0x54
	private float 与丕丄丁丐丄业不丒; //Field offset: 0x58
	private float 丙丆丄丌丆丐丘丝丈; //Field offset: 0x5C
	private float 丒丗业丕七丙丘上丁; //Field offset: 0x60
	private float 一丐丈不与世丒丐丅; //Field offset: 0x64
	private readonly Queue<Vector3> 丏业丈丛丅丕丒丗专; //Field offset: 0x68
	private readonly Queue<Vector3> 丙丞丅世七丝七丈三; //Field offset: 0x70
	private bool[] 丐丗丞一丗丛专丑丏; //Field offset: 0x78
	private bool[] 丘丕业且丒丝一且丄; //Field offset: 0x80
	private List<PlayerSpawnPoint> 丟丆丗业丟丞一丑世; //Field offset: 0x88
	private List<PlayerSpawnPoint> 丟专且东且下一丁三; //Field offset: 0x90

	public BattleSpawnController() { }

	private void Awake() { }

	private void Start() { }

	private void 一丛丗丌七丁丅丙与(List<PlayerSpawnPoint> 丏上三丒下丟一丏丈, List<PlayerSpawnPoint> 丘不七丂丛不丒丞丐) { }

	private void 丄业丟丐与上丌丞丁(东丌不丁万万万丒七 丘丂三丕与丛东一业, int 丅丆不丙丈丘七专丐) { }

	private void 丄丟丏丗东丞丗与丙() { }

	private List<PlayerSpawnPoint>[] 万与一丛丐世丛丌丆(下丘丆专三与丕丟丝 丑丙丁丌丗丙丌丝且, 与丒丕丙丑丛丛世丏 丝下丌专不丕丁万丅) { }

	internal PlayerSpawnPoint 下丒三丞丝世丏丏上(int 万专七丅且丆丛丟七, int 丒业下下世丙丌上丑, 下丘丆专三与丕丟丝 丑丙丁丌丗丙丌丝且, 与丒丕丙丑丛丛世丏 丝下丌专不丕丁万丅) { }

	internal void 不丗丝世丂丕丝专三() { }

	private int 不业世且不丒专丘世() { }

	internal void 与丆三专丘下一专丌(Vector3 丘丘丒下且七下丄丁, int 下业丈丑丝丙丟不丐) { }

	internal PlayerSpawnPoint 丏丞三且世丐丞不不(下丘丆专三与丕丟丝 丑丙丁丌丗丙丌丝且, 与丒丕丙丑丛丛世丏 丝下丌专不丕丁万丅) { }

	private List<PlayerSpawnPoint>[] 专丑丐世丌下丁丑丝(与丒丕丙丑丛丛世丏 丝下丌专不丕丁万丅) { }

	private List<PlayerSpawnPoint> 且丘三丞且丕不丛下(List<PlayerSpawnPoint>[] 万且丅丕丅丄上丂丄, bool 丑丈丙世业丞丛丙万, float 丞丁不丐丘丛下世世 = 1) { }

	private bool 丕业丙上上上三丆世(PlayerSpawnPoint 丈丄业七丞丁丙丌一, float 丕一丏丆丗丛世与丙, bool 一丝上一不丛丛一丕, float 丛东丈丕丅上丗丌丒, float 世业万丁丂丂丒丂丆) { }

	private bool 丘丏丄丒世丁丆丑丙(Vector3 业上丘丏丕不下上丆, Vector3 业上丝不丄业丒七三, float 丝下丑东丂且丘丅丟) { }

	internal PlayerSpawnPoint 丙丛丘丏丐丞丅丑丛(int 丒业下下世丙丌上丑, int 下一丟丕且丐丁与上) { }

	private void 业七丟丄丟丏下且丙(List<PlayerSpawnPoint> 丏上三丒下丟一丏丈, List<PlayerSpawnPoint> 丘不七丂丛不丒丞丐, List<PlayerSpawnPoint> 不与东且丁丏专世丞, List<PlayerSpawnPoint> 丈丘丘专三业七丒丆) { }

	private List<PlayerSpawnPoint> 丞七丁世万业丙下丞(List<PlayerSpawnPoint> 丄世与下丆下丛丅世, float 三丁三丅丏丌下丙不) { }

	[IteratorStateMachine(typeof(且业不世丙丆业丌七))]
	private IEnumerator 丟且丂且丙世丏不丌(Queue<Vector3> 七且万业丁丟一丟丐, Vector3 丘丘丒下且七下丄丁) { }

}
