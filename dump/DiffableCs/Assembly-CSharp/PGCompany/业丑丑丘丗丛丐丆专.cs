namespace PGCompany;

public static class 业丑丑丘丗丛丐丆专
{
	[CompilerGenerated]
	private struct 丐丄丂世丌七丞丘丆 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string pathToPrefsFile; //Field offset: 0x20
		public string pathToPlayerPrefsCopy; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private FileStream <fs>5__2; //Field offset: 0x38
		private FileStream <destinationStream>5__3; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丗丌专丞丙丁丅丏丏 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public string pathToFile; //Field offset: 0x20
		public string pixelId; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private MultipartFormDataContent <multipartContent>5__2; //Field offset: 0x38
		private Stream <fileStream>5__3; //Field offset: 0x40
		private StreamContent <streamContent>5__4; //Field offset: 0x48
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丕丒丄丘丄丗一与东 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public string pixelId; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<bool> <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丙丗丐丂丄业丆丄丗 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		public Action<bool, Exception> continuation; //Field offset: 0x28
		private Task<bool> <sendTask>5__2; //Field offset: 0x30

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
		public 丙丗丐丂丄业丆丄丗(int <>1__state) { }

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

	private static string 丘丝不七与丝丗丏丒; //Field offset: 0x0
	private static readonly string 且下丗与东三东丝丂; //Field offset: 0x8
	private static Coroutine 丑丆丟三业业丐业丌; //Field offset: 0x10
	private static CancellationTokenSource 丆丛业丁丞丁与上丝; //Field offset: 0x18
	private static HttpClient 东上丅丐丈上丝七下; //Field offset: 0x20

	private static 业丑丑丘丗丛丐丆专() { }

	[IteratorStateMachine(typeof(丙丗丐丂丄业丆丄丗))]
	private static IEnumerator 丈万丞上七万东丈丒(Action<bool, Exception> 丁丛不丗世丁三业丄, CancellationToken 丂丆丅丏丙一且丕丏) { }

	public static void 丈丌丙丝下下丙万与() { }

	[AsyncStateMachine(typeof(丗丌专丞丙丁丅丏丏))]
	private static Task<bool> 三丛丝专丏东丑不丕(string 下丙丘万上不丞业丟, string 丈东世与丕七上丞丁, CancellationToken 丂丆丅丏丙一且丕丏) { }

	public static void 下丒世下不万丞丅世(Action<bool, Exception> 丁丛不丗世丁三业丄) { }

	[AsyncStateMachine(typeof(丕丒丄丘丄丗一与东))]
	private static Task<bool> 专且专丏不丏丙丐丌(string 下丙丘万上不丞业丟, CancellationToken 丂丆丅丏丙一且丕丏) { }

	[AsyncStateMachine(typeof(丐丄丂世丌七丞丘丆))]
	private static Task 且丂丟丗万丐丗七丑(string 七丆丐业丙丌业丙丕, string 丏世下丏七东丑世与, CancellationToken 丂丆丅丏丙一且丕丏) { }

}
