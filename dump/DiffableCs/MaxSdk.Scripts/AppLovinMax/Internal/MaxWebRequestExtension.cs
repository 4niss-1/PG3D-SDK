namespace AppLovinMax.Internal;

[Extension]
public static class MaxWebRequestExtension
{
	[CompilerGenerated]
	private sealed class <SendAndWait>d__0 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UnityWebRequest request; //Field offset: 0x20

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
		public <SendAndWait>d__0(int <>1__state) { }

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


	[Extension]
	[IteratorStateMachine(typeof(<SendAndWait>d__0))]
	internal static IEnumerator SendAndWait(UnityWebRequest request) { }

	[Extension]
	internal static string ToHttpMethodString(WebRequestType type) { }

	[Extension]
	internal static string ToQueryString(Dictionary<string, string> queries) { }

}
