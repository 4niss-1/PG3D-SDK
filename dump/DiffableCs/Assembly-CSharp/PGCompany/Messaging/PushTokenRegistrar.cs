namespace PGCompany.Messaging;

internal sealed class PushTokenRegistrar
{
	[CompilerGenerated]
	private struct 丆丂下丈丛丒上三丗 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x18
		private bool <completed>5__2; //Field offset: 0x20
		private bool <available>5__3; //Field offset: 0x21
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<Boolean, Boolean>> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丑丄一东世三七丟下 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x10
		private int <attempt>5__2; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class 且丑丕丄丗东三丂三
	{
		internal bool 下丏下丑丅万丑丐业; //Field offset: 0x10
		internal string 三丝丈丞丅业丗丂丑; //Field offset: 0x18

		public 且丑丕丄丗东三丂三() { }

	}

	[CompilerGenerated]
	private struct 世东业业丝丂丑丏不 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		private Task<String> <tokenFuture>5__2; //Field offset: 0x28
		private bool <completed>5__3; //Field offset: 0x30
		private string <token>5__4; //Field offset: 0x38
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<Boolean, String>> <>u__1; //Field offset: 0x40
		private Awaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丙丕丐万世丆丞丟一
	{
		public UniTaskCompletionSource<且丑丕丄丗东三丂三> completion; //Field offset: 0x10

		public 丙丕丐万世丆丞丟一() { }

		internal void 丝三世丛七丝丞丞丛(Dictionary<String, Object> serverResponse, Dictionary<Object, Object> request, List<Byte[]> attachments) { }

	}

	[CompilerGenerated]
	private struct 丙丟丝丁丏三不丒一 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public float seconds; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		public int attempt; //Field offset: 0x28
		private float <startTime>5__2; //Field offset: 0x2C
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丝丂一与丝七丄丙丆 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int attempt; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		private string <playerId>5__2; //Field offset: 0x28
		private string <source>5__3; //Field offset: 0x30
		private string <tokenFilePath>5__4; //Field offset: 0x38
		private 丌丌万丑业丟不不丆 <tokenMetadata>5__5; //Field offset: 0x40
		private bool <received>5__6; //Field offset: 0x48
		private 且丑丕丄丗东三丂三 <response>5__7; //Field offset: 0x50
		private Awaiter <>u__1; //Field offset: 0x58
		private Awaiter<String> <>u__2; //Field offset: 0x68
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<Boolean, 且丑丕丄丗东三丂三>> <>u__3; //Field offset: 0x80
		private Awaiter <>u__4; //Field offset: 0xA0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string 丌且丅业不且丗丆丄; //Field offset: 0x0
	private static readonly Single[] 一丄不丄丐丗专丒一; //Field offset: 0x0
	private const string 丁丛丂丐东下丐一丙; //Field offset: 0x0
	private const string 丏丏专丏丆丞丘专一; //Field offset: 0x0
	private const float 丛丙丝且丗业丟与丐; //Field offset: 0x0
	private const float 万丑丒丒一丑丂丏丝; //Field offset: 0x0
	private const float 三上专丛下丕丄丛丆; //Field offset: 0x0
	private const int 业丑丆下且丈与丏世; //Field offset: 0x0
	private const string 三丘丆与丙丒丘不不; //Field offset: 0x0
	private const string 下七丞丁丒下丄丕上; //Field offset: 0x0
	private const string 丅丗丂万丑不下丅丗; //Field offset: 0x0
	private const string 丌与丅丙丕丁丑丈且; //Field offset: 0x0
	private const string 丅丕七丈上丛业丑不; //Field offset: 0x0
	private const string 丄万丂丁一丙丕七专; //Field offset: 0x0
	private const float 下七世丕丞一东丛丆; //Field offset: 0x0
	private static CancellationTokenSource 丞丝一丟丞丄丅丘东; //Field offset: 0x8
	private static bool 万丏丈丌东丏丙丒专; //Field offset: 0x10
	private static bool 下丆丑丟丘三业丌丑; //Field offset: 0x11
	private static bool 丝丘丒丞丁业上丑下; //Field offset: 0x12
	private static bool 丂下业丈丛丈丒东丞; //Field offset: 0x13
	private static int 丙丏专世世丝不丑丗; //Field offset: 0x14
	internal static bool 丛丈丅东世三丘丈专; //Field offset: 0x18

	private static CultureInfo 丂丗丙丐三丟丂丑与
	{
		private get { } //Length: 64
	}

	private static bool 七丘丒丙丄东与丞丛
	{
		private get { } //Length: 130
	}

	private static bool 丛万丄丏丌丁丕且与
	{
		private get { } //Length: 128
	}

	private static PushTokenRegistrar() { }

	private PushTokenRegistrar() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterSceneLoad (0))]
	internal static void EnsureStarted() { }

	private static string 一丈且丁丒东下不丆() { }

	private static CultureInfo 一上丆丄七业万一七() { }

	private static void 丂丅丛一业丛且丝与() { }

	private static bool 七业丙丏与丁业丈不(string 与丐丒丒与专上丕东, out string 丏丙七丙丘与丅丏不) { }

	private static bool 七丟一丌丐七业丞丒() { }

	private static void 丄丌丒上与丆丟丏丘(string 丝丑七丌万丁丆七丏, 丌丌万丑业丟不不丆 丞丐丗丂万丅丟丘专, string 与丆不与丒业且丂业) { }

	[AsyncStateMachine(typeof(丑丄一东世三七丟下))]
	private static UniTaskVoid 丅丐不丑三丒丟丞丏(CancellationToken 与七业丆丈三专业一) { }

	private static Task<Boolean> 万万丂丏丒与丑七丝() { }

	private static bool 三业丈丅丌万东丈丌(string 丝丑七丌万丁丆七丏, DateTime 东三三不且丐丐丘万, string 丌业丗丄专丆丗丒专, int 三七丙丂丌三上丈丞, string 丏丙七丙丘与丅丏不) { }

	private static bool 上不世且丆世丟丌丘() { }

	private static void 上丗七丌丒丅专不丛() { }

	private static string 丌七丅业丂下丘三专(string 丏丙七丙丘与丅丏不) { }

	private static string 丌上万丄世且专业丂() { }

	private static bool 丌丒业七丏丏一丙上(string 丝丑七丌万丁丆七丏, string 丏丙七丙丘与丅丏不, DateTime 东三三不且丐丐丘万, string 丌业丗丄专丆丗丒专, int 三七丙丂丌三上丈丞, UniTaskCompletionSource<且丑丕丄丗东三丂三> 不上丌丈丕上丛丈丑, out 丌丌万丑业丟不不丆 丞丐丗丂万丅丟丘专) { }

	[AsyncStateMachine(typeof(丙丟丝丁丏三不丒一))]
	private static UniTask 丐丁不下丞丘东东丈(float 与业业丛丙三丏七丟, int 丏丟一丄丂一下丈丑, CancellationToken 与七业丆丈三专业一) { }

	private static void 丒下丏丘丗丒世丗丈(string 丛丞七不上丘丒丆上, int 丏丟一丄丂一下丈丑, string 丅丞下下下专下丏丕) { }

	private static void 丒丘与丂三七丙丂不() { }

	private static string 专七丆丗丕七丒丏一(out string 与丆不与丒业且丂业) { }

	private static bool 丗东丘不七丐专丁万() { }

	[AsyncStateMachine(typeof(丝丂一与丝七丄丙丆))]
	private static UniTask 且专丅丅丌上下七一(int 丏丟一丄丂一下丈丑, CancellationToken 与七业丆丈三专业一) { }

	private static void 丕丕丒丐丝七丏丒丑() { }

	private static float 世一丒丘丒东丙世且(int 丏丟一丄丂一下丈丑) { }

	private static void 世丙丕万七丕丗丌丟(bool 丟上丁七上丐七丅丐) { }

	private static string 丘与专丕与丝且东丂() { }

	private static void 业且丄与丑一丐丑丙(string 丅丞下下下专下丏丕, int 丏丟一丄丂一下丈丑) { }

	[AsyncStateMachine(typeof(世东业业丝丂丑丏不))]
	private static UniTask<String> 东丟丗丄一丅与一丄(CancellationToken 与七业丆丈三专业一) { }

	[AsyncStateMachine(typeof(丆丂下丈丛丒上三丗))]
	private static UniTask 丝业丞丗东丗丆丄上(CancellationToken 与七业丆丈三专业一) { }

	private static void 丟丌世丌丅七且一丞(object 丈丌与东不丁丌丏东, TokenReceivedEventArgs 世与丄不丕上世丄丆) { }

	private static Task<String> 丟丕东丆丙丗丏丁万() { }

	private static void 丟丘丅专丌与丈与专() { }

}
