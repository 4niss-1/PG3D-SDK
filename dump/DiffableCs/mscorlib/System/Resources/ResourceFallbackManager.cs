namespace System.Resources;

internal class ResourceFallbackManager : IEnumerable<CultureInfo>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__5 : IEnumerator<CultureInfo>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private CultureInfo <>2__current; //Field offset: 0x18
		public ResourceFallbackManager <>4__this; //Field offset: 0x20
		private bool <reachedNeutralResourcesCulture>5__2; //Field offset: 0x28
		private CultureInfo <currentCulture>5__3; //Field offset: 0x30

		private CultureInfo System.Collections.Generic.IEnumerator<System.Globalization.CultureInfo>.Current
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
		public <GetEnumerator>d__5(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private CultureInfo System.Collections.Generic.IEnumerator<System.Globalization.CultureInfo>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private CultureInfo m_startingCulture; //Field offset: 0x10
	private CultureInfo m_neutralResourcesCulture; //Field offset: 0x18
	private bool m_useParents; //Field offset: 0x20

	internal ResourceFallbackManager(CultureInfo startingCulture, CultureInfo neutralResourcesCulture, bool useParents) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__5))]
	public IEnumerator<CultureInfo> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
