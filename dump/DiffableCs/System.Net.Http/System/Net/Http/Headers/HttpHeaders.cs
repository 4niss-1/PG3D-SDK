namespace System.Net.Http.Headers;

public abstract class HttpHeaders : IEnumerable<KeyValuePair<string, IEnumerable<string>>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__19 : IEnumerator<KeyValuePair<string, IEnumerable<string>>>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<string, IEnumerable<string>> <>2__current; //Field offset: 0x18
		public HttpHeaders <>4__this; //Field offset: 0x28
		private Enumerator<string, HeaderBucket> <>7__wrap1; //Field offset: 0x30

		private KeyValuePair<string, IEnumerable<string>> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Collections.Generic.IEnumerable<System.String>>>.Current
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
		public <GetEnumerator>d__19(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private KeyValuePair<string, IEnumerable<string>> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Collections.Generic.IEnumerable<System.String>>>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private class HeaderBucket
	{
		public object Parsed; //Field offset: 0x10
		private List<string> values; //Field offset: 0x18
		public readonly Func<object, string> CustomToString; //Field offset: 0x20

		public bool HasStringValues
		{
			 get { } //Length: 69
		}

		public List<string> Values
		{
			 get { } //Length: 123
			 set { } //Length: 13
		}

		public HeaderBucket(object parsed, Func<object, string> converter) { }

		public bool get_HasStringValues() { }

		public List<string> get_Values() { }

		public string ParsedToString() { }

		public void set_Values(List<string> value) { }

	}

	private static readonly Dictionary<string, HeaderInfo> known_headers; //Field offset: 0x0
	private readonly Dictionary<string, HeaderBucket> headers; //Field offset: 0x10
	private readonly HttpHeaderKind HeaderKind; //Field offset: 0x18
	internal Nullable<bool> connectionclose; //Field offset: 0x1C
	internal Nullable<bool> transferEncodingChunked; //Field offset: 0x1E

	private static HttpHeaders() { }

	protected HttpHeaders() { }

	internal HttpHeaders(HttpHeaderKind headerKind) { }

	public void Add(string name, string value) { }

	public void Add(string name, IEnumerable<string> values) { }

	private bool AddInternal(string name, IEnumerable<string> values, HeaderInfo headerInfo, bool ignoreInvalid) { }

	internal void AddOrRemove(string name, T value, Func<object, string> converter = null) { }

	private HeaderInfo CheckName(string name) { }

	private List<string> GetAllHeaderValues(HeaderBucket bucket, HeaderInfo headerInfo) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__19))]
	public IEnumerator<KeyValuePair<string, IEnumerable<string>>> GetEnumerator() { }

	internal static HttpHeaderKind GetKnownHeaderKind(string name) { }

	internal static string GetSingleHeaderString(string key, IEnumerable<string> values) { }

	internal T GetValue(string name) { }

	internal HttpHeaderValueCollection<T> GetValues(string name) { }

	public bool Remove(string name) { }

	internal void SetValue(string name, T value, Func<object, string> toStringConverter = null) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override string ToString() { }

	public bool TryAddWithoutValidation(string name, IEnumerable<string> values) { }

	private bool TryCheckName(string name, out HeaderInfo headerInfo) { }

	public bool TryGetValues(string name, out IEnumerable<string> values) { }

}
