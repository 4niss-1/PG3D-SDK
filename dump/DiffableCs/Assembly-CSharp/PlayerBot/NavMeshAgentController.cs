namespace PlayerBot;

internal class NavMeshAgentController : MonoBehaviour
{
	internal enum 丄丂丙且万三丐丆丂
	{
		SetDestination = 0,
		SetPath = 1,
		SetDestinationSafe = 2,
		ResetPath = 3,
		Warp = 4,
		Disable = 5,
		Enable = 6,
		SetStopped = 7,
		CompleteOffMeshLink = 8,
		CalculatePath = 9,
		SetVelocity = 10,
	}

	private static readonly string[] 三丌且丛上丟丌东业; //Field offset: 0x0
	private const float 丗丁下丙丁与万丌专; //Field offset: 0x0
	private const float 丈丗丄丏丘丏丂世万; //Field offset: 0x0
	private static float 丗丛丟丈丁丙丅丕与; //Field offset: 0x8
	private static float 丛业业与丏上丈丝丈; //Field offset: 0xC
	private static readonly bool[] 万三业丈三丒丝丁丏; //Field offset: 0x10
	[CompilerGenerated]
	private static int <丈万不丈丛世丙丅丘>k__BackingField; //Field offset: 0x18
	private static readonly HashSet<int> 丞丏丐不丂下专丆丛; //Field offset: 0x20
	private static float 上丅丁丄丌丛下丌一; //Field offset: 0x28
	private static bool 东丛丟业丒丆丐且且; //Field offset: 0x2C
	[SerializeField]
	internal NavMeshAgent agent; //Field offset: 0x20
	private Vector3 丁丙丆下东上东三丟; //Field offset: 0x28
	private Vector3 丐不丂不丕丙丆世丂; //Field offset: 0x34
	private NavMeshPath 丟丞万且万丁丏不不; //Field offset: 0x40

	internal bool 丆丕三丏丄丞丒且丛
	{
		 get { } //Length: 77
	}

	internal static int 丗丗丌丘丄不三丞丌
	{
		[CompilerGenerated]
		 get { } //Length: 78
		[CompilerGenerated]
		private set { } //Length: 83
	}

	internal static bool 丕丐丂丝丌丈丐丅世
	{
		 get { } //Length: 210
	}

	private static NavMeshAgentController() { }

	public NavMeshAgentController() { }

	private void Awake() { }

	private void Update() { }

	internal static void 一一丐七三七丑一世() { }

	private static void 丁丈丗东丞丞丐三丏(Scene 丘业万丙丞与丐丂丏, LoadSceneMode 万上专东丝上下丐丆) { }

	internal virtual bool 丁三上丞七丌下丅丛() { }

	internal virtual void 丁丙丕七丙不丆丙上(Vector3 丑丕丛丒丑丛丟不下) { }

	internal virtual void 丂丁与上丛丂丟丘丁() { }

	internal static void 丂丏下丛三丟丈丗丙(NavMeshAgent 东丞丗下不丒丘丏不) { }

	[CompilerGenerated]
	private static void 丄一东丘三三一丙丙(int 丁丗世下七丒丑丏丒) { }

	internal static bool 丅上丕上丂丞且丕东(NavMeshAgent 东丞丗下不丒丘丏不, NavMeshPath 丒丕一丐丑且丗丄丞) { }

	internal virtual bool 丅东丗丛丐丕丅且丗(Vector3 丑丕丛丒丑丛丟不下) { }

	internal static bool 丈丈下丝丒丘与下丈() { }

	internal virtual bool 丈且丌丞丏丝丝丗丘() { }

	internal virtual void 三万与丈丅七丁丙丗() { }

	internal virtual float 上七丁三与丈丅七丝() { }

	internal static void 上不世下丕上丒丛万(NavMeshAgent 东丞丗下不丒丘丏不) { }

	internal virtual float 上丐丟丕世丙三专丏() { }

	internal static void 下丌下不万东一不丝(NavMeshAgent 东丞丗下不丒丘丏不, bool 丞丘丆丒丁丅不丗丄) { }

	internal static bool 下丘不万东与丅丐丂(NavMeshAgent 东丞丗下不丒丘丏不) { }

	internal virtual Vector3 丌不丈丕丞丅丁丟一() { }

	internal static bool 丌丙下丈丐丒不丄不(NavMeshAgent 东丞丗下不丒丘丏不, Vector3 世丐不世不东万丘丈, NavMeshPath 丒丕一丐丑且丗丄丞) { }

	internal virtual float 不万业丁丌丅专丂丗() { }

	internal bool 不业丝三世三丗丑丂(Vector3 世丐不世不东万丘丈, NavMeshPath 丒丕一丐丑且丗丄丞) { }

	internal static bool 与三世七丅丌丌丝丙(NavMeshAgent 东丞丗下不丒丘丏不) { }

	internal virtual void 与丏世丌丙三万七丄(float 丆丏不丘丄丟且丗丁) { }

	internal virtual void 与丙丗万丞万丞业丙(float 丆丏不丘丄丟且丗丁) { }

	internal virtual bool 与丟丅丌世与丐世下() { }

	internal virtual bool 丏丄丛丝丈丆且丈不() { }

	internal static bool 丏丈丐三东丄一丗丒(NavMeshAgent 东丞丗下不丒丘丏不, bool 丆丆下丙世下且与三) { }

	internal static bool 丐丏不丏上丆世丐且(NavMeshAgent 东丞丗下不丒丘丏不) { }

	internal virtual bool 丑丑丝三丆丐丑上七(Vector3 丑丕丛丒丑丛丟不下) { }

	internal bool 丑丑丝三丆丐丑上七(NavMeshPath 丒丕一丐丑且丗丄丞) { }

	internal static void 丑业世丁丄丏世丑丕(NavMeshAgent 东丞丗下不丒丘丏不, Vector3 丏丘丙丗丁丒丙丞丒) { }

	internal virtual bool 丒丂业丈丅丛丗上丞() { }

	internal virtual void 丒丕世万且七丏丆不() { }

	internal static bool 专丝丐万丒不上下丕(NavMeshAgent 东丞丗下不丒丘丏不, Vector3 一一丛与丝丝丅丞丏) { }

	internal void 专丞丁专世丟丒业丟(bool 丞丘丆丒丁丅不丗丄) { }

	[CompilerGenerated]
	internal static int 丗丂三丏丈上丞七七() { }

	internal static bool 且不万丑丟丈丙世与(NavMeshAgent 东丞丗下不丒丘丏不, Vector3 丑丕丛丒丑丛丟不下) { }

	internal static void 丕世与丌丄上东丙丁(丄丂丙且万三丐丆丂 丛丄丝万丄不专丏丅) { }

	internal virtual void 丕丛丕上业丈丏丗丁(float 丆丏不丘丄丟且丗丁) { }

	internal virtual Vector3[] 世丂丗下丙丞且下丄() { }

	internal static void 世丈丐专丟丝三一丙() { }

	internal static void 世丗三万上丑丂世丑(丄丂丙且万三丐丆丂 丛丄丝万丄不专丏丅) { }

	internal void 世且丙丝与丛丝不丗() { }

	internal static bool 丘丒上丂丘丝丌丄丆(NavMeshAgent 东丞丗下不丒丘丏不) { }

	internal void 丘丗业丙丛且丒丕丄(float 丅丝丘东丕丆东与下) { }

	internal bool 丘丕三丗业业丛丂丄() { }

	internal virtual float 丙丅丑七不丛丟丁丂() { }

	internal static void 业丑且丝丑丐世下东() { }

	internal void 业丞不丏七丘一丌丘(Vector3 一一丛与丝丝丅丞丏) { }

	internal virtual bool 东丒丝丛丞丞东业丘() { }

	internal void 丝丐丙丆丁业丗丟世(GameObject 丕下且丘丄丏丌丄丈) { }

}
