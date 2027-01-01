namespace PGCompany.Messaging;

internal sealed class PushTokenRegistrar
{
	[CompilerGenerated]
	private struct 七丅丈且丏下丅不与 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x18
		private bool <completed>5__2; //Field offset: 0x20
		private bool <available>5__3; //Field offset: 0x21
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<bool, bool>> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丅且上丅上丈丗与丈
	{
		public UniTaskCompletionSource<丈丛丂一七丌下丆丙> completion; //Field offset: 0x10

		public 丅且上丅上丈丗与丈() { }

		internal void 丐丐丅七丗业丗且上(Dictionary<string, object> serverResponse, Dictionary<object, object> request, List<byte[]> attachments) { }

	}

	[CompilerGenerated]
	private struct 丈不业丙东丅丙世丌 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int attempt; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		private string <playerId>5__2; //Field offset: 0x28
		private string <source>5__3; //Field offset: 0x30
		private string <tokenFilePath>5__4; //Field offset: 0x38
		private 丒丈丅丑与专七东丂 <tokenMetadata>5__5; //Field offset: 0x40
		private bool <received>5__6; //Field offset: 0x48
		private 丈丛丂一七丌下丆丙 <response>5__7; //Field offset: 0x50
		private Awaiter <>u__1; //Field offset: 0x58
		private Awaiter<string> <>u__2; //Field offset: 0x68
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<bool, 丈丛丂一七丌下丆丙>> <>u__3; //Field offset: 0x80
		private Awaiter <>u__4; //Field offset: 0xA0

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class 丈丛丂一七丌下丆丙
	{
		internal bool 丑丅丞丘与且丒丅丆; //Field offset: 0x10
		internal string 世不丆丏三与丆丅世; //Field offset: 0x18

		public 丈丛丂一七丌下丆丙() { }

	}

	[CompilerGenerated]
	private struct 三业七丄上丗丘且且 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<string> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		private Task<string> <tokenFuture>5__2; //Field offset: 0x28
		private bool <completed>5__3; //Field offset: 0x30
		private string <token>5__4; //Field offset: 0x38
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hasResultLeft", "result"})]
		private Awaiter<ValueTuple<bool, string>> <>u__1; //Field offset: 0x40
		private Awaiter <>u__2; //Field offset: 0x60

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丌丑丕丟丑三上世丛 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public float seconds; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		public int attempt; //Field offset: 0x28
		private float <startTime>5__2; //Field offset: 0x2C
		private Awaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丘七丒下丕丛专丝万 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x10
		private int <attempt>5__2; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string 七丒丌丟丞丌丝丅世; //Field offset: 0x0
	private static readonly float[] 丘业丕世下专下万三; //Field offset: 0x0
	private const string 万丐丝丕丒丆丗一东; //Field offset: 0x0
	private const string 丝丁业丅丕东丝丕不; //Field offset: 0x0
	private const float 丌上丏东且一与一万; //Field offset: 0x0
	private const float 丆丄丏丄丂丗丗丆丙; //Field offset: 0x0
	private const float 丒东丟专丏丗丐丁专; //Field offset: 0x0
	private const int 丏与上丞丝万专七与; //Field offset: 0x0
	private const string 丕业三丄丝丄丞下世; //Field offset: 0x0
	private const string 不丄且丑不不丂三丟; //Field offset: 0x0
	private const string 丗不专七上万丏丌业; //Field offset: 0x0
	private const string 丄世丄丁世一丒三丏; //Field offset: 0x0
	private const string 丆且业丝丐七丕丕下; //Field offset: 0x0
	private const string 一丕丁一丄丄东业丟; //Field offset: 0x0
	private const float 三丏下丌丂万丝丙不; //Field offset: 0x0
	private static CancellationTokenSource 且丐与丘与业丒丕万; //Field offset: 0x8
	private static bool 丕丆丏丝丛丏丁丈丌; //Field offset: 0x10
	private static bool 丟与上丌丄专丛丈丁; //Field offset: 0x11
	private static bool 丁万丙丌丁丙与丁丑; //Field offset: 0x12
	private static bool 丟且三不业世万丞丄; //Field offset: 0x13
	private static int 世丒与丌丂丄世上且; //Field offset: 0x14
	internal static bool 丘万丘丝世七上丈丌; //Field offset: 0x18

	private static bool 万丆丅与业丌丁丘丛
	{
		 get { } //Length: 130
	}

	private static CultureInfo 丐丕丕万丑万丝丝一
	{
		 get { } //Length: 64
	}

	private static bool 丑且丗世业丛下丌丂
	{
		 get { } //Length: 128
	}

	private static PushTokenRegistrar() { }

	private PushTokenRegistrar() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterSceneLoad (0))]
	internal static void EnsureStarted() { }

	private static string 一丛不丗不丞丝丈丂() { }

	private static void 丂丂丗与丏丌丑丌专() { }

	private static bool 丄丈丅丈丕三丘丈上() { }

	private static string 丆丄与万丆丘丟丄丗() { }

	private static void 丆世丈丁上丏丛下丈() { }

	private static Task<string> 丈七东七丝一丛丝丞() { }

	private static string 丈丌丟丟上丆与丕丌(out string 三三不上丐下不丘丘) { }

	[AsyncStateMachine(typeof(丈不业丙东丅丙世丌))]
	private static UniTask 丈丞丁丏丘丙丝丟丏(int 丈七专丟七丂丒丌一, CancellationToken 丂丆丅丏丙一且丕丏) { }

	private static bool 上丝三丅丗丄一东东() { }

	private static Task<bool> 下丗丛丗丛丏业与丐() { }

	private static void 下丙丐下上七丝专世() { }

	[AsyncStateMachine(typeof(三业七丄上丗丘且且))]
	private static UniTask<string> 丌一丑三且一下丟下(CancellationToken 丂丆丅丏丙一且丕丏) { }

	private static void 不丙丅世专不丑丝东(object 丄世下七丄丏丟下丗, TokenReceivedEventArgs 上丙丈下丆丞丕世丒) { }

	private static float 与三不世丗上丈丑世(int 丈七专丟七丂丒丌一) { }

	private static void 丏与一丛东七不丒专(string 丌丕丘丁丅七丆业丈, int 丈七专丟七丂丒丌一) { }

	private static void 丑且不丑丕丕丏丘上(string 下丛一世丛不七世丙, int 丈七专丟七丂丒丌一, string 丌丕丘丁丅七丆业丈) { }

	[AsyncStateMachine(typeof(丘七丒下丕丛专丝万))]
	private static UniTaskVoid 丑丝丐丄丅丆丅丄七(CancellationToken 丂丆丅丏丙一且丕丏) { }

	private static bool 且丐专上业丕丙七且(string 专业丙东丑七万且丕, DateTime 丘丙丄丛丟丟丅丕丗, string 不上东专七丐丝丒与, int 丝专丒丘丂一丘丘丟, string 专丒丕三丛丆丛丑丌) { }

	private static string 且丞丈业不丄丕不丏(string 专丒丕三丛丆丛丑丌) { }

	private static void 世上丗丅丒丕不丒丆(string 专业丙东丑七万且丕, 丒丈丅丑与专七东丂 一丛丑丁丘丛不丆丂, string 三三不上丐下不丘丘) { }

	private static void 世丞下丄下丒东丂不() { }

	[AsyncStateMachine(typeof(七丅丈且丏下丅不与))]
	private static UniTask 丘丈且万丞丆丒丁七(CancellationToken 丂丆丅丏丙一且丕丏) { }

	private static void 丘丕七下丂丟丑丗丁(bool 上丙丁三丄丈丘丞丞) { }

	private static bool 丙万东丝丕丅丏下丒() { }

	private static bool 业世丁下三丒丙下丙(string 专业丙东丑七万且丕, string 专丒丕三丛丆丛丑丌, DateTime 丘丙丄丛丟丟丅丕丗, string 不上东专七丐丝丒与, int 丝专丒丘丂一丘丘丟, UniTaskCompletionSource<丈丛丂一七丌下丆丙> 丁丂万丏丛上三丁丘, out 丒丈丅丑与专七东丂 一丛丑丁丘丛不丆丂) { }

	private static string 丛丝与丆丂丟丅丛丂() { }

	[AsyncStateMachine(typeof(丌丑丕丟丑三上世丛))]
	private static UniTask 丝七万业丕丛下丗丂(float 上业与丏业下七丅万, int 丈七专丟七丂丒丌一, CancellationToken 丂丆丅丏丙一且丕丏) { }

	private static void 丝丏丈丂丛一丅不丏() { }

	private static bool 丞丘专丑丒万不丌丙(string 丟丞万且万丁丏不不, out string 专丒丕三丛丆丛丑丌) { }

	private static CultureInfo 丟上丏丘丆丂三丘万() { }

}
