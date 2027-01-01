namespace Microsoft.Extensions.Logging;

[DefaultMember("Item")]
[IsReadOnly]
internal struct FormattedLogValues : IReadOnlyList<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, IReadOnlyCollection<KeyValuePair<string, object>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, LogValuesFormatter> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal LogValuesFormatter <.ctor>b__9_0(string f) { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__14 : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<string, object> <>2__current; //Field offset: 0x18
		public FormattedLogValues <>4__this; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x40

		private KeyValuePair<string, object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 11
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 69
		}

		[DebuggerHidden]
		public <GetEnumerator>d__14(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private KeyValuePair<string, object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static int _count; //Field offset: 0x0
	private static ConcurrentDictionary<string, LogValuesFormatter> _formatters; //Field offset: 0x8
	private readonly LogValuesFormatter _formatter; //Field offset: 0x0
	private readonly object[] _values; //Field offset: 0x8
	private readonly string _originalMessage; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 82
	}

	public KeyValuePair<string, object> Item
	{
		 get { } //Length: 699
	}

	private static FormattedLogValues() { }

	public FormattedLogValues(string format, object[] values) { }

	public int get_Count() { }

	public KeyValuePair<string, object> get_Item(int index) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__14))]
	public IEnumerator<KeyValuePair<string, object>> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override string ToString() { }

}
