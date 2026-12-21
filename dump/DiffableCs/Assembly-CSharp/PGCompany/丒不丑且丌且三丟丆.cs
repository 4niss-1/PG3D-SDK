namespace PGCompany;

public static class 丒不丑且丌且三丟丆
{
	[CompilerGenerated]
	private struct 丁丁丁专丂丏专下丑 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public string pathToFile; //Field offset: 0x20
		public string pixelId; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private MultipartFormDataContent <multipartContent>5__2; //Field offset: 0x38
		private Stream <fileStream>5__3; //Field offset: 0x40
		private StreamContent <streamContent>5__4; //Field offset: 0x48
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丂丙上上下丝丂丛专 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public string pixelId; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Boolean> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 七丁一三七丂丌丒丗 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string pathToPrefsFile; //Field offset: 0x20
		public string pathToPlayerPrefsCopy; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private FileStream <fs>5__2; //Field offset: 0x38
		private FileStream <destinationStream>5__3; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 东丂丏丒业一丝丆丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		public Action<Boolean, Exception> continuation; //Field offset: 0x28
		private Task<Boolean> <sendTask>5__2; //Field offset: 0x30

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
		public 东丂丏丒业一丝丆丂(int <>1__state) { }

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

	private static string 丑万三万东丂丆丅丅; //Field offset: 0x0
	private static readonly string 丑与丌东一丛且丙丒; //Field offset: 0x8
	private static Coroutine 丒东丐上丆丛一一丄; //Field offset: 0x10
	private static CancellationTokenSource 丟一丄丗丌且丟且丞; //Field offset: 0x18
	private static HttpClient 且上丗丏下且丗丕一; //Field offset: 0x20

	private static 丒不丑且丌且三丟丆() { }

	[AsyncStateMachine(typeof(丂丙上上下丝丂丛专))]
	private static Task<Boolean> 丆丄丈万丕丙丄三丆(string 丅丕丟丒丏丐上丘丑, CancellationToken 与七业丆丈三专业一) { }

	public static void 上丕丑七三丛世丐丅() { }

	[IteratorStateMachine(typeof(东丂丏丒业一丝丆丂))]
	private static IEnumerator 与与丐七丑且不丌丙(Action<Boolean, Exception> 丟不专丅丛丙丝丘丛, CancellationToken 与七业丆丈三专业一) { }

	public static void 丘世不上丞丙丝且丛(Action<Boolean, Exception> 丟不专丅丛丙丝丘丛) { }

	[AsyncStateMachine(typeof(丁丁丁专丂丏专下丑))]
	private static Task<Boolean> 丘世丕上丒丏丕丑丘(string 丅丕丟丒丏丐上丘丑, string 不上丞专丘丝上丙丙, CancellationToken 与七业丆丈三专业一) { }

	[AsyncStateMachine(typeof(七丁一三七丂丌丒丗))]
	private static Task 丛丛七万丗丙丅丘丒(string 丑业丞且一丐丝丐丝, string 丝且东世下丁丄丏丆, CancellationToken 与七业丆丈三专业一) { }

}
